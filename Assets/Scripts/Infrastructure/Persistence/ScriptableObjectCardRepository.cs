using System;
using System.Collections.Generic;
using UnityEngine;
using ClashTico.Domain.Cards;
using ClashTico.Domain.Entities;
using ClashTico.Domain.Repositories;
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

        public List<Card> GetAll()
        {
            var list = new List<Card>(_allCards.Count);
            foreach (var asset in _allCards)
            {
                if (asset != null) list.Add(CreateDomainCard(asset));
            }
            return list;
        }

        private static Card CreateDomainCard(CardSO so)
        {
            return so switch
            {
                UnitCardSO unit => new UnitCardDefinition(
                    unit.Id, unit.DisplayName, unit.ElixirCost, unit.LoreText,
                    unit.MaxHp, unit.GetDamage(), unit.MovementSpeed, unit.AttackSpeed, unit.AttackRange),
                StructureCardSO structure => new StructureCardDefinition(
                    structure.Id, structure.DisplayName, structure.ElixirCost, structure.LoreText,
                    structure.MaxHp, structure.SpawnInterval, structure.MaxSpawnedUnits),
                SpellCardSO spell => new SpellCardDefinition(
                    spell.Id, spell.DisplayName, spell.ElixirCost, spell.LoreText,
                    spell.Radius, spell.Duration, spell.DamagePerSecond, spell.Instant),
                _ => throw new InvalidOperationException(
                    $"Unknown CardSO type '{so.GetType().Name}' for id '{so.Id}'")
            };
        }
    }
}