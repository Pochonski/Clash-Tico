using System;
using ClashTico.Domain.Enums;

namespace ClashTico.Domain.Entities
{
    public abstract class Card
    {
        public string Id { get; protected set; }
        public string DisplayName { get; protected set; }
        public int ElixirCost { get; protected set; }
        public string LoreText { get; protected set; }
        public abstract CardType Type { get; }

        protected Card(string id, string displayName, int elixirCost, string loreText)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Id required");
            if (string.IsNullOrWhiteSpace(displayName)) throw new ArgumentException("DisplayName required");
            if (elixirCost < 0) throw new ArgumentOutOfRangeException(nameof(elixirCost));
            Id = id;
            DisplayName = displayName;
            ElixirCost = elixirCost;
            LoreText = loreText ?? string.Empty;
        }
    }
}
