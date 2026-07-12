using System;
using System.Collections.Generic;
using ClashTico.Domain.Entities;

namespace ClashTico.Domain.Services
{
    public static class DeckService
    {
        public static void Shuffle<T>(List<T> list, int seed)
        {
            if (list == null || list.Count <= 1) return;
            var rng = new System.Random(seed);
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }

        public static MatchDeck BuildMatchDeck(IEnumerable<string> cardIds, int seed)
        {
            var deck = new MatchDeck(cardIds);
            deck.Shuffle(seed);
            return deck;
        }

        public static void RefillHand(Hand hand, MatchDeck deck)
        {
            if (hand == null || deck == null) return;
            while (!hand.IsFull && !deck.IsEmpty)
            {
                string drawn = deck.Draw();
                if (string.IsNullOrEmpty(drawn)) break;
                hand.Add(drawn);
            }
        }

        public static void SeedInitialHand(Hand hand, MatchDeck deck, int handSize = Hand.MaxSize)
        {
            if (hand == null || deck == null) return;
            int toDraw = Math.Min(handSize, Hand.MaxSize);
            for (int i = 0; i < toDraw && !deck.IsEmpty; i++)
            {
                string drawn = deck.Draw();
                if (string.IsNullOrEmpty(drawn)) break;
                hand.Add(drawn);
            }
        }
    }
}