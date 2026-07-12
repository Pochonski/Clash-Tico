using System.Collections.Generic;
using ClashTico.Domain.Entities;

namespace ClashTico.Domain.DomainServices
{
    public class CardLookupService
    {
        private readonly Repositories.ICardRepository _cardRepository;

        public CardLookupService(Repositories.ICardRepository cardRepository)
        {
            _cardRepository = cardRepository;
        }

        public Card Find(string cardId)
        {
            return _cardRepository.TryGetById(cardId, out var card) ? card : null;
        }

        public bool Exists(string cardId) => _cardRepository.TryGetById(cardId, out _);

        public List<Card> GetAll() => _cardRepository.GetAll();
    }
}