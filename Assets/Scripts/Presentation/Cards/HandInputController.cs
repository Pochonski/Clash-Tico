using System;
using UnityEngine;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Presentation.Cards
{
    public class HandInputController : MonoBehaviour
    {
        public enum InputState { Idle, Placing }

        [SerializeField] private Camera _arenaCamera;
        [SerializeField] private PlacementPreview _placementPreview;
        [SerializeField] private int _gridWidth = 18;
        [SerializeField] private int _gridHeight = 24;

        private InputState _state = InputState.Idle;
        private string _selectedCardId;
        private CardDisplayData _selectedCardData;
        private Sprite _selectedCardSprite;

        public event Action<string, TilePosition> OnDeploymentRequested;
        public event Action OnPlacementCancelled;

        public bool IsPlacing => _state == InputState.Placing;
        public string SelectedCardId => _selectedCardId;

        private void Update()
        {
            if (_state == InputState.Placing)
            {
                UpdatePlacement();
                HandleCancelInput();
            }
        }

        public void SelectCard(string cardId, CardDisplayData data, Sprite sprite)
        {
            if (_state == InputState.Placing) CancelPlacement();
            _selectedCardId = cardId;
            _selectedCardData = data;
            _selectedCardSprite = sprite;
            _state = InputState.Placing;
            Vector3 startPos = GetMouseWorldPosition();
            _placementPreview.Show(sprite, startPos);
            _placementPreview.SetValid(IsValidTile(GetTileFromMouse()));
        }

        public void CancelPlacement()
        {
            if (_state == InputState.Idle) return;
            _state = InputState.Idle;
            _selectedCardId = null;
            _selectedCardData = null;
            _selectedCardSprite = null;
            _placementPreview.Hide();
            OnPlacementCancelled?.Invoke();
        }

        private void UpdatePlacement()
        {
            Vector3 worldPos = GetMouseWorldPosition();
            _placementPreview.MoveTo(worldPos);
            TilePosition tile = GetTileFromMouse();
            _placementPreview.SetValid(IsValidTile(tile));

            if (Input.GetMouseButtonDown(0))
            {
                if (IsValidTile(tile))
                {
                    var selectedCard = _selectedCardId;
                    CancelPlacement();
                    OnDeploymentRequested?.Invoke(selectedCard, tile);
                }
            }
        }

        private void HandleCancelInput()
        {
            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            {
                CancelPlacement();
            }
        }

        private Vector3 GetMouseWorldPosition()
        {
            if (_arenaCamera == null) _arenaCamera = Camera.main;
            Vector3 mouse = Input.mousePosition;
            mouse.z = -(_arenaCamera != null ? _arenaCamera.transform.position.z : 10f);
            return _arenaCamera != null
                ? _arenaCamera.ScreenToWorldPoint(mouse)
                : new Vector3(mouse.x, mouse.y, 0f);
        }

        private TilePosition GetTileFromMouse()
        {
            Vector3 worldPos = GetMouseWorldPosition();
            return new TilePosition(Mathf.RoundToInt(worldPos.x), Mathf.RoundToInt(worldPos.y));
        }

        private bool IsValidTile(TilePosition tile)
        {
            if (tile.X < 0 || tile.X >= _gridWidth) return false;
            if (tile.Y < 0 || tile.Y >= _gridHeight) return false;
            return true;
        }
    }
}