using UnityEngine;
using UnityEngine.UI;

namespace ClashTico.Presentation.Cards
{
    public class CardView : MonoBehaviour
    {
        [SerializeField] private Image _background;
        [SerializeField] private Image _artwork;
        [SerializeField] private Text _costLabel;
        [SerializeField] private CanvasGroup _canvasGroup;

        public string CardId { get; private set; }

        public void Build()
        {
            if (_background != null) return;

            _background = gameObject.AddComponent<Image>();
            _background.color = new Color(0.15f, 0.15f, 0.20f, 0.95f);

            var artworkGo = new GameObject("Artwork");
            artworkGo.transform.SetParent(transform, false);
            _artwork = artworkGo.AddComponent<Image>();
            _artwork.color = Color.white;
            _artwork.preserveAspect = true;
            var artworkRect = _artwork.rectTransform;
            artworkRect.anchorMin = new Vector2(0.05f, 0.20f);
            artworkRect.anchorMax = new Vector2(0.95f, 0.95f);
            artworkRect.offsetMin = Vector2.zero;
            artworkRect.offsetMax = Vector2.zero;

            var costGo = new GameObject("CostLabel");
            costGo.transform.SetParent(transform, false);
            _costLabel = costGo.AddComponent<Text>();
            _costLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _costLabel.fontSize = 18;
            _costLabel.alignment = TextAnchor.MiddleCenter;
            _costLabel.color = Color.white;
            _costLabel.fontStyle = FontStyle.Bold;
            var costRect = _costLabel.rectTransform;
            costRect.anchorMin = new Vector2(0f, 0f);
            costRect.anchorMax = new Vector2(1f, 0.22f);
            costRect.offsetMin = Vector2.zero;
            costRect.offsetMax = Vector2.zero;

            var labelBg = new GameObject("CostLabelBg");
            labelBg.transform.SetParent(transform, false);
            labelBg.transform.SetSiblingIndex(0);
            var labelBgImg = labelBg.AddComponent<Image>();
            labelBgImg.color = new Color(0.6f, 0.2f, 0.8f, 1f);
            var labelBgRect = labelBgImg.rectTransform;
            labelBgRect.anchorMin = new Vector2(0f, 0f);
            labelBgRect.anchorMax = new Vector2(1f, 0.22f);
            labelBgRect.offsetMin = Vector2.zero;
            labelBgRect.offsetMax = Vector2.zero;

            _canvasGroup = gameObject.AddComponent<CanvasGroup>();
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;
        }

        public void SetCard(string cardId, Sprite artwork, int cost, bool affordable, bool selected)
        {
            Build();
            CardId = cardId;
            if (_artwork != null) _artwork.sprite = artwork;
            if (_costLabel != null) _costLabel.text = cost.ToString();
            SetAffordable(affordable);
            SetSelected(selected);
        }

        public void SetAffordable(bool affordable)
        {
            if (_canvasGroup == null) return;
            _canvasGroup.alpha = affordable ? 1f : 0.45f;
        }

        public void SetSelected(bool selected)
        {
            if (_background == null) return;
            _background.color = selected
                ? new Color(0.95f, 0.85f, 0.20f, 1f)
                : new Color(0.15f, 0.15f, 0.20f, 0.95f);
            transform.localScale = selected ? Vector3.one * 1.15f : Vector3.one;
        }
    }
}