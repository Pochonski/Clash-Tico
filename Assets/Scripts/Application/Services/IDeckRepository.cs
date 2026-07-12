using System.Collections.Generic;
using ClashTico.Domain.Entities;

namespace ClashTico.Application.Services
{
    public interface IDeckRepository
    {
        List<Deck> LoadAll();
        void Save(Deck deck);
        void Delete(System.Guid deckId);
    }
}
