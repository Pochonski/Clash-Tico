using UnityEngine;

namespace ClashTico.Presentation.Cards
{
    public class PlacementPreview : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _renderer;

        public bool IsVisible { get; private set; }

        public void Build()
        {
            if (_renderer != null) return;
            _renderer = gameObject.AddComponent<SpriteRenderer>();
            _renderer.sortingOrder = 50;
            _renderer.color = new Color(1f, 1f, 1f, 0.6f);
            IsVisible = false;
            gameObject.SetActive(false);
        }

        public void Show(Sprite sprite, Vector3 worldPosition)
        {
            Build();
            if (_renderer != null) _renderer.sprite = sprite;
            transform.position = worldPosition;
            if (!IsVisible)
            {
                gameObject.SetActive(true);
                IsVisible = true;
            }
        }

        public void MoveTo(Vector3 worldPosition)
        {
            if (!IsVisible) return;
            transform.position = worldPosition;
        }

        public void SetValid(bool isValid)
        {
            if (_renderer == null) return;
            Color c = _renderer.color;
            c.a = isValid ? 0.6f : 0.3f;
            _renderer.color = new Color(isValid ? 1f : 1f, isValid ? 1f : 0.5f, isValid ? 1f : 0.5f, c.a);
        }

        public void Hide()
        {
            if (!IsVisible) return;
            gameObject.SetActive(false);
            IsVisible = false;
        }
    }
}