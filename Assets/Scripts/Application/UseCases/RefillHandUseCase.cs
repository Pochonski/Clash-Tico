using ClashTico.Domain.Entities;
using ClashTico.Domain.Services;

namespace ClashTico.Application.UseCases
{
    public class RefillHandUseCase
    {
        public int Execute(Hand hand, MatchDeck deck)
        {
            int drawnBefore = hand.Count;
            DeckService.RefillHand(hand, deck);
            return hand.Count - drawnBefore;
        }
    }
}