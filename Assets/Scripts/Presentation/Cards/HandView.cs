using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ClashTico.Domain.Entities;

namespace ClashTico.Presentation.Cards
{
    public class HandView : MonoBehaviour
    {
        [SerializeField] private RectTransform _slotContainer;
        [SerializeField] private CardView _slotPrefab;
        [SerializeField] private float _cardWidth = 100f;
        [SerializeField] private float _cardHeight = 140f;
        [SerializeField] private float _cardSpacing = 12f;

        private readonly List<CardView> _slots = new List<CardView>();

        public event Action<string> OnCardClicked;

        public void Build()
        {
            if (_slotContainer != null) return;

            var containerGo = new GameObject("SlotContainer");
            containerGo.transform.SetParent(transform, false);
            _slotContainer = containerGo.AddComponent<RectTransform>();
            _slotContainer.anchorMin = new Vector2(0.5f, 0f);
            _slotContainer.anchorMax = new Vector2(0.5f, 0f);
            _slotContainer.pivot = new Vector2(0.5f, 0f);
            _slotContainer.sizeDelta = new Vector2(_cardWidth * 4 + _cardSpacing * 3, _cardHeight);
            _slotContainer.anchoredPosition = Vector2.zero;

            for (int i = 0; i < Hand.MaxSize; i++)
            {
                var slotGo = new GameObject($"Slot_{i}");
                slotGo.transform.SetParent(_slotContainer, false);
                var rect = slotGo.AddComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.zero;
                rect.pivot = new Vector2(0f, 0f);
                rect.sizeDelta = new Vector2(_cardWidth, _cardHeight);
                float x = i * (_cardWidth + _cardSpacing);
                rect.anchoredPosition = new Vector2(x, 0f);

                var cardView = slotGo.AddComponent<CardView>();
                var btn = slotGo.AddComponent<Button>();
                int index = i;
                btn.onClick.AddListener(() => HandleSlotClicked(index));
                _slots.Add(cardView);
            }
        }

        private void HandleSlotClicked(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= _slots.Count) return;
            string cardId = _slots[slotIndex].CardId;
            if (string.IsNullOrEmpty(cardId)) return;
            OnCardClicked?.Invoke(cardId);
        }

        public void SetHand(IReadOnlyList<string> cardIds, IReadOnlyDictionary<string, CardDisplayData> cardData, int currentElixir, string selectedCardId)
        {
            Build();
            for (int i = 0; i < _slots.Count; i++)
            {
                var slot = _slots[i];
                if (i < cardIds.Count && cardData.TryGetValue(cardIds[i], out var data))
                {
                    int cost = data.ElixirCost;
                    bool affordable = currentElixir >= cost;
                    bool selected = cardIds[i] == selectedCardId;
                    slot.SetCard(cardIds[i], data.Artwork, cost, affordable, selected);
                }
                else
                {
                    slot.SetCard(null, null, 0, false, false);
                }
            }
        }

        public void SetSelected(string cardId)
        {
            for (int i = 0; i < _slots.Count; i++)
            {
                _slots[i].SetSelected(_slots[i].CardId == cardId);
            }
        }
    }

    public class CardDisplayData
    {
        public Sprite Artwork;
        public int ElixirCost;
        public string DisplayName;
    }
}
