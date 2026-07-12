using UnityEngine;
using ClashTico.Domain.Enums;

namespace ClashTico.Infrastructure.CardAssets
{
    public abstract class CardSO : ScriptableObject
    {
        [Header("Identidad")]
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [SerializeField] private int _elixirCost;
        [SerializeField, TextArea(2, 5)] private string _loreText;

        [Header("Visual")]
        [SerializeField] private Sprite _artwork;
        [SerializeField] private GameObject _prefab;

        public string Id => _id;
        public string DisplayName => _displayName;
        public int ElixirCost => _elixirCost;
        public string LoreText => _loreText;
        public Sprite Artwork => _artwork;
        public GameObject Prefab => _prefab;

        public abstract CardType Type { get; }

        public bool IsValid =>
            !string.IsNullOrEmpty(Id) &&
            !string.IsNullOrEmpty(DisplayName) &&
            ElixirCost >= 0;
    }
}
