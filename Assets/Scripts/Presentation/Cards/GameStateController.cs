using System;
using UnityEngine;
using UnityEngine.UI;

namespace ClashTico.Presentation.Cards
{
    public class GameStateController : MonoBehaviour
    {
        public enum GameState { Setup, Playing, Result }

        [SerializeField] private float _setupDuration = 3f;
        [SerializeField] private Text _stateLabel;
        [SerializeField] private Button _restartButton;

        public GameState Current { get; private set; } = GameState.Setup;
        public float Countdown { get; private set; }

        public event Action<GameState> OnStateChanged;
        public event Action<float> OnCountdownTick;

        private void Start()
        {
            BuildUI();
            EnterSetup();
        }

        private void BuildUI()
        {
            if (_stateLabel != null) return;

            var canvasGo = new GameObject("StateCanvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;

            var labelGo = new GameObject("StateLabel");
            labelGo.transform.SetParent(canvas.transform, false);
            _stateLabel = labelGo.AddComponent<Text>();
            _stateLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _stateLabel.alignment = TextAnchor.MiddleCenter;
            _stateLabel.color = Color.white;
            _stateLabel.fontStyle = FontStyle.Bold;
            _stateLabel.fontSize = 80;
            var labelRect = _stateLabel.rectTransform;
            labelRect.anchorMin = new Vector2(0f, 0.4f);
            labelRect.anchorMax = new Vector2(1f, 0.6f);
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            var btnGo = new GameObject("RestartButton");
            btnGo.transform.SetParent(canvas.transform, false);
            var btnRect = btnGo.AddComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.5f, 0f);
            btnRect.anchorMax = new Vector2(0.5f, 0f);
            btnRect.pivot = new Vector2(0.5f, 0f);
            btnRect.sizeDelta = new Vector2(360f, 100f);
            btnRect.anchoredPosition = new Vector2(0f, 200f);
            _restartButton = btnGo.AddComponent<Button>();
            var btnImg = btnGo.AddComponent<Image>();
            btnImg.color = new Color(0.2f, 0.6f, 0.3f, 1f);
            var btnLabelGo = new GameObject("Label");
            btnLabelGo.transform.SetParent(btnGo.transform, false);
            var btnLabel = btnLabelGo.AddComponent<Text>();
            btnLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            btnLabel.text = "REINICIAR";
            btnLabel.fontSize = 36;
            btnLabel.fontStyle = FontStyle.Bold;
            btnLabel.alignment = TextAnchor.MiddleCenter;
            btnLabel.color = Color.white;
            var btnLabelRect = btnLabel.rectTransform;
            btnLabelRect.anchorMin = Vector2.zero;
            btnLabelRect.anchorMax = Vector2.one;
            btnLabelRect.offsetMin = Vector2.zero;
            btnLabelRect.offsetMax = Vector2.zero;
            _restartButton.onClick.AddListener(Restart);
            _restartButton.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (Current == GameState.Setup)
            {
                Countdown -= Time.deltaTime;
                int secondsLeft = Mathf.CeilToInt(Countdown);
                _stateLabel.text = secondsLeft > 0 ? secondsLeft.ToString() : "GO!";
                OnCountdownTick?.Invoke(Countdown);
                if (Countdown <= 0f)
                {
                    EnterPlaying();
                }
            }
        }

        public void EnterSetup()
        {
            Current = GameState.Setup;
            Countdown = _setupDuration;
            _stateLabel.gameObject.SetActive(true);
            _restartButton.gameObject.SetActive(false);
            OnStateChanged?.Invoke(Current);
        }

        public void EnterPlaying()
        {
            Current = GameState.Playing;
            _stateLabel.gameObject.SetActive(false);
            OnStateChanged?.Invoke(Current);
        }

        public void EnterResult(string winner)
        {
            Current = GameState.Result;
            _stateLabel.gameObject.SetActive(true);
            _stateLabel.text = $"WINNER: {winner}";
            _stateLabel.fontSize = 60;
            _restartButton.gameObject.SetActive(true);
            OnStateChanged?.Invoke(Current);
        }

        public void Restart()
        {
            _stateLabel.fontSize = 80;
            EnterSetup();
        }
    }
}