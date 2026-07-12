using System;
using System.Collections.Generic;
using ClashTico.Domain.Entities;

namespace ClashTico.Domain.Repositories
{
    public interface IDeckRepository
    {
        List<Deck> LoadAll();
        void Save(Deck deck);
        void SaveAll(IEnumerable<Deck> decks);
        void Delete(string deckId);
    }
}
