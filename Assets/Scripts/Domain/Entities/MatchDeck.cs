using System;
using System.Collections.Generic;
using ClashTico.Domain.Services;

namespace ClashTico.Domain.Entities
{
    public class MatchDeck
    {
        public List<string> CardIds { get; private set; }
        public int Count => CardIds.Count;
        public bool IsEmpty => CardIds.Count == 0;

        public MatchDeck()
        {
            CardIds = new List<string>();
        }

        public MatchDeck(IEnumerable<string> cardIds)
        {
            CardIds = new List<string>(cardIds ?? Array.Empty<string>());
        }

        public void Reset(IEnumerable<string> cardIds)
        {
            CardIds = new List<string>(cardIds ?? Array.Empty<string>());
        }

        public void Shuffle(int seed)
        {
            DeckService.Shuffle(CardIds, seed);
        }

        public string Draw()
        {
            if (IsEmpty) return null;
            string cardId = CardIds[0];
            CardIds.RemoveAt(0);
            return cardId;
        }

        public List<string> Peek(int count)
        {
            int take = Math.Min(count, CardIds.Count);
            return CardIds.GetRange(0, take);
        }
    }
}