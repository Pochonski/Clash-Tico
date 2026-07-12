using System;
using System.Collections.Generic;
using System.Linq;

namespace ClashTico.Domain.Entities
{
    public class Hand
    {
        public const int MaxSize = 4;

        public List<string> CardIds { get; private set; }
        public int Count => CardIds.Count;
        public bool IsFull => CardIds.Count >= MaxSize;

        public Hand()
        {
            CardIds = new List<string>();
        }

        public Hand(IEnumerable<string> cardIds)
        {
            CardIds = new List<string>(cardIds ?? Array.Empty<string>());
        }

        public bool Contains(string cardId)
        {
            return CardIds.Contains(cardId);
        }

        public bool Add(string cardId)
        {
            if (string.IsNullOrEmpty(cardId)) return false;
            if (IsFull) return false;
            CardIds.Add(cardId);
            return true;
        }

        public bool Remove(string cardId)
        {
            return CardIds.Remove(cardId);
        }

        public string RemoveAt(int index)
        {
            if (index < 0 || index >= CardIds.Count) return null;
            string cardId = CardIds[index];
            CardIds.RemoveAt(index);
            return cardId;
        }

        public void Clear()
        {
            CardIds.Clear();
        }

        public List<string> GetAll()
        {
            return new List<string>(CardIds);
        }
    }
}