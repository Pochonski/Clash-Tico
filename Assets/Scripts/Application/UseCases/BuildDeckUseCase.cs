using ClashTico.Domain.Entities;

namespace ClashTico.Application.UseCases
{
    public class BuildDeckUseCase
    {
        public Deck Build(string name, System.Collections.Generic.IEnumerable<string> cardIds)
        {
            return new Deck(System.Guid.NewGuid(), name, cardIds);
        }
    }
}
