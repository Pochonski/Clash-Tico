using System.Collections.Generic;
using UnityEngine;
using ClashTico.Domain.Entities;
using ClashTico.Domain.Enums;
using ClashTico.Domain.Repositories;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Infrastructure.Persistence
{
    [CreateAssetMenu(fileName = "CardCatalog", menuName = "ClashTico/Card Catalog", order = 4)]
    public class ScriptableObjectCardRepository : ScriptableObject, ICardRepository
    {
        [SerializeField] private List<CardSO.CardSO> _allCards = new List<CardSO.CardSO>();

        public List<CardSO.CardSO> AllCards => _allCards;

        public Card GetById(string id)
        {
            TryGetById(id, out var card);
            return card;
        }

        public bool TryGetById(string id, out Card card)
        {
            foreach (var asset in _allCards)
            {
                if (asset != null && asset.Id == id)
                {
                    card = CreateDomainCard(asset);
                    return true;
                }
            }
            card = null;
            return false;
        }

        private Card CreateDomainCard(CardSO.CardSO so)
        {
            if (so is CardSO.UnitCardSO unit)
            {
                return new DomainUnitAdapter(so);
            }
            if (so is CardSO.StructureCardSO structure)
            {
                return new DomainStructureAdapter(so);
            }
            if (so is CardSO.SpellCardSO spell)
            {
                return new DomainSpellAdapter(so);
            }
            return new DomainGenericAdapter(so);
        }

        private class DomainGenericAdapter : Card
        {
            public DomainGenericAdapter(CardSO.CardSO source)
                : base(source.Id, source.DisplayName, source.ElixirCost, source.LoreText)
            {
                Source = source;
            }
            public CardSO.CardSO Source { get; }
            public override CardType Type => Source.Type;
        }

        private class DomainUnitAdapter : DomainGenericAdapter
        {
            public DomainUnitAdapter(CardSO.CardSO source) : base(source) { }
            public new CardSO.UnitCardSO Source => base.Source as CardSO.UnitCardSO;
        }

        private class DomainStructureAdapter : DomainGenericAdapter
        {
            public DomainStructureAdapter(CardSO.CardSO source) : base(source) { }
            public new CardSO.StructureCardSO Source => base.Source as CardSO.StructureCardSO;
        }

        private class DomainSpellAdapter : DomainGenericAdapter
        {
            public DomainSpellAdapter(CardSO.CardSO source) : base(source) { }
            public new CardSO.SpellCardSO Source => base.Source as CardSO.SpellCardSO;
        }
    }
}
