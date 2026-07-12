using System.Collections.Generic;
using ClashTico.Domain.Entities;
using ClashTico.Domain.Services;

namespace ClashTico.Application.UseCases
{
    public class BuildMatchDeckUseCase
    {
        public MatchDeck Execute(IEnumerable<string> cardIds, int seed)
        {
            return DeckService.BuildMatchDeck(cardIds, seed);
        }
    }
}