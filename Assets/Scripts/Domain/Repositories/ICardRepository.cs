using System.Collections.Generic;
using ClashTico.Domain.Entities;

namespace ClashTico.Domain.Repositories
{
    public interface ICardRepository
    {
        Card GetById(string id);
        bool TryGetById(string id, out Card card);
        List<Card> GetAll();
    }
}