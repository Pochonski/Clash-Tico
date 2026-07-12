using System;
using System.Collections.Generic;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Domain.Entities
{
    public class Player
    {
        public const int MIN_KING_LEVEL = 1;
        public const int MAX_KING_LEVEL = 14;

        public Guid Id { get; private set; }
        public string DisplayName { get; private set; }
        public PlayerSide Side { get; private set; }
        public ElixirAmount Elixir { get; private set; }
        public List<string> DeckCardIds { get; private set; }
        public bool IsLocal { get; private set; }
        public int KingLevel { get; private set; }

        public Player(Guid id, string displayName, PlayerSide side,
            ElixirAmount elixir, IEnumerable<string> deckCardIds,
            int kingLevel = 1, bool isLocal = true)
        {
            Id = id;
            DisplayName = displayName ?? "Player";
            Side = side;
            Elixir = elixir;
            DeckCardIds = new List<string>(deckCardIds ?? Array.Empty<string>());
            IsLocal = isLocal;
            KingLevel = ClampLevel(kingLevel);
        }

        public void SetElixir(ElixirAmount newElixir) => Elixir = newElixir;

        public void SetKingLevel(int level) => KingLevel = ClampLevel(level);

        private static int ClampLevel(int level)
        {
            if (level < MIN_KING_LEVEL) return MIN_KING_LEVEL;
            if (level > MAX_KING_LEVEL) return MAX_KING_LEVEL;
            return level;
        }
    }
}