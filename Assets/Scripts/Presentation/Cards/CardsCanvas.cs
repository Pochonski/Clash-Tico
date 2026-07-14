using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace ClashTico.Presentation.Cards
{
    public class CardsCanvas : MonoBehaviour
    {
        [SerializeField] private Canvas _canvas;
        [SerializeField] private HandView _handView;
        [SerializeField] private ElixirBarView _elixirBarView;

        private void Awake()
        {
            BuildCanvas();
            BuildEventSystem();
            BuildElixirBar();
            BuildHand();
        }

        private void BuildCanvas()
        {
            if (_canvas != null) return;

            var canvasGo = new GameObject("CardsCanvas");
            canvasGo.transform.SetParent(transform, false);
            _canvas = canvasGo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 100;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
        }

        private void BuildEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;
            var esGo = new GameObject("EventSystem");
            esGo.transform.SetParent(transform, false);
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();
        }

        private void BuildElixirBar()
        {
            if (_elixirBarView != null) return;

            var go = new GameObject("ElixirBar");
            go.transform.SetParent(_canvas.transform, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.sizeDelta = new Vector2(280f, 60f);
            rect.anchoredPosition = new Vector2(20f, -20f);
            _elixirBarView = go.AddComponent<ElixirBarView>();
        }

        private void BuildHand()
        {
            if (_handView != null) return;

            var go = new GameObject("Hand");
            go.transform.SetParent(_canvas.transform, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.sizeDelta = new Vector2(800f, 160f);
            rect.anchoredPosition = new Vector2(0f, 30f);
            _handView = go.AddComponent<HandView>();
        }

        public HandView Hand => _handView;
        public ElixirBarView ElixirBar => _elixirBarView;
    }
}