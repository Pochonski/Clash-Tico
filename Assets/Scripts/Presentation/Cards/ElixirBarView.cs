using UnityEngine;
using UnityEngine.UI;

namespace ClashTico.Presentation.Cards
{
    public class ElixirBarView : MonoBehaviour
    {
        [SerializeField] private Image _fillBar;
        [SerializeField] private Image _background;
        [SerializeField] private Text _valueLabel;

        public void Build()
        {
            if (_fillBar != null) return;

            _background = gameObject.AddComponent<Image>();
            _background.color = new Color(0.1f, 0.05f, 0.20f, 0.85f);

            var fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(transform, false);
            _fillBar = fillGo.AddComponent<Image>();
            _fillBar.color = new Color(0.6f, 0.2f, 0.8f, 1f);
            _fillBar.type = Image.Type.Filled;
            _fillBar.fillMethod = Image.FillMethod.Horizontal;
            _fillBar.fillOrigin = (int)Image.OriginHorizontal.Left;
            _fillBar.fillAmount = 1f;
            _fillBar.preserveAspect = false;
            var fillRect = _fillBar.rectTransform;
            fillRect.anchorMin = new Vector2(0.02f, 0.15f);
            fillRect.anchorMax = new Vector2(0.98f, 0.85f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;

            var valueGo = new GameObject("ValueLabel");
            valueGo.transform.SetParent(transform, false);
            _valueLabel = valueGo.AddComponent<Text>();
            _valueLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _valueLabel.fontSize = 18;
            _valueLabel.alignment = TextAnchor.MiddleCenter;
            _valueLabel.color = Color.white;
            _valueLabel.fontStyle = FontStyle.Bold;
            var valueRect = _valueLabel.rectTransform;
            valueRect.anchorMin = Vector2.zero;
            valueRect.anchorMax = Vector2.one;
            valueRect.offsetMin = Vector2.zero;
            valueRect.offsetMax = Vector2.zero;
        }

        public void SetElixir(int current, int max)
        {
            Build();
            if (max <= 0) max = 1;
            float ratio = Mathf.Clamp01((float)current / max);
            if (_fillBar != null) _fillBar.fillAmount = ratio;
            if (_valueLabel != null) _valueLabel.text = $"{current}/{max}";
        }
    }
}