using System;
using UnityEngine;
using UnityEngine.InputSystem;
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

        private void Awake()
        {
            if (_placementPreview == null)
            {
                var go = new GameObject("PlacementPreview");
                go.transform.SetParent(transform);
                _placementPreview = go.AddComponent<PlacementPreview>();
                _placementPreview.Build();
            }
        }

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

            if (IsLeftClickThisFrame())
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
            if (IsRightClickThisFrame() || IsEscapePressedThisFrame())
            {
                CancelPlacement();
            }
        }

        private static bool IsLeftClickThisFrame() =>
            Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        private static bool IsRightClickThisFrame() =>
            Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;

        private static bool IsEscapePressedThisFrame() =>
            Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;

        private Vector3 GetMouseWorldPosition()
        {
            if (_arenaCamera == null) _arenaCamera = Camera.main;
            if (Mouse.current == null || _arenaCamera == null) return Vector3.zero;
            Vector2 mouse = Mouse.current.position.ReadValue();
            var ray = _arenaCamera.ScreenPointToRay(new Vector3(mouse.x, mouse.y, 0f));
            var plane = new Plane(Vector3.up, Vector3.zero);
            if (plane.Raycast(ray, out float enter))
                return ray.GetPoint(enter);
            return Vector3.zero;
        }

        private TilePosition GetTileFromMouse()
        {
            Vector3 worldPos = GetMouseWorldPosition();
            return new TilePosition(Mathf.RoundToInt(worldPos.x), Mathf.RoundToInt(worldPos.z));
        }

        private bool IsValidTile(TilePosition tile)
        {
            if (tile.X < 0 || tile.X >= _gridWidth) return false;
            if (tile.Y < 0 || tile.Y >= _gridHeight) return false;
            return true;
        }
    }
}