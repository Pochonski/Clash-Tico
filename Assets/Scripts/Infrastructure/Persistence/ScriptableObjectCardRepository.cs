using System.Collections.Generic;
using UnityEngine;
using ClashTico.Domain.Entities;
using ClashTico.Domain.Enums;
using ClashTico.Domain.Repositories;
using ClashTico.Domain.ValueObjects;
using CardSO = ClashTico.Infrastructure.CardAssets.CardSO;
using UnitCardSO = ClashTico.Infrastructure.CardAssets.UnitCardSO;
using StructureCardSO = ClashTico.Infrastructure.CardAssets.StructureCardSO;
using SpellCardSO = ClashTico.Infrastructure.CardAssets.SpellCardSO;

namespace ClashTico.Infrastructure.Persistence
{
    [CreateAssetMenu(fileName = "CardCatalog", menuName = "ClashTico/Card Catalog", order = 4)]
    public class ScriptableObjectCardRepository : ScriptableObject, ICardRepository
    {
        [SerializeField] private List<CardSO> _allCards = new List<CardSO>();

        public List<CardSO> AllCards => _allCards;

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

        private Card CreateDomainCard(CardSO so)
        {
            if (so is UnitCardSO unit)
            {
                return new DomainUnitAdapter(so);
            }
            if (so is StructureCardSO structure)
            {
                return new DomainStructureAdapter(so);
            }
            if (so is SpellCardSO spell)
            {
                return new DomainSpellAdapter(so);
            }
            return new DomainGenericAdapter(so);
        }

        private class DomainGenericAdapter : Card
        {
            public DomainGenericAdapter(CardSO source)
                : base(source.Id, source.DisplayName, source.ElixirCost, source.LoreText)
            {
                Source = source;
            }
            public CardSO Source { get; }
            public override CardType Type => Source.Type;
        }

        private class DomainUnitAdapter : DomainGenericAdapter
        {
            public DomainUnitAdapter(CardSO source) : base(source) { }
            public new UnitCardSO Source => base.Source as UnitCardSO;
        }

        private class DomainStructureAdapter : DomainGenericAdapter
        {
            public DomainStructureAdapter(CardSO source) : base(source) { }
            public new StructureCardSO Source => base.Source as StructureCardSO;
        }

        private class DomainSpellAdapter : DomainGenericAdapter
        {
            public DomainSpellAdapter(CardSO source) : base(source) { }
            public new SpellCardSO Source => base.Source as SpellCardSO;
        }
    }
}
