using System;
using System.Collections.Generic;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Domain.Entities
{
    public class Player
    {
        public Guid Id { get; private set; }
        public string DisplayName { get; private set; }
        public PlayerSide Side { get; private set; }
        public ElixirAmount Elixir { get; private set; }
        public List<string> DeckCardIds { get; private set; }
        public bool IsLocal { get; private set; }

        public Player(Guid id, string displayName, PlayerSide side,
            ElixirAmount elixir, IEnumerable<string> deckCardIds, bool isLocal = true)
        {
            Id = id;
            DisplayName = displayName ?? "Player";
            Side = side;
            Elixir = elixir;
            DeckCardIds = new List<string>(deckCardIds ?? Array.Empty<string>());
            IsLocal = isLocal;
        }

        public void SetElixir(ElixirAmount newElixir) => Elixir = newElixir;
    }
}
