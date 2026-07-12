using System;
using ClashTico.Domain.DomainEvents;
using ClashTico.Domain.DomainServices;
using ClashTico.Domain.Entities;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Application.UseCases
{
    public class DeployCardUseCase
    {
        private readonly CardLookupService _cardLookup;

        public DeployCardUseCase(CardLookupService cardLookup)
        {
            _cardLookup = cardLookup;
        }

        public bool TryDeploy(
            Player player,
            string cardId,
            TilePosition position,
            out Unit spawnedUnit,
            out UnitSpawnedEvent spawnedEvent)
        {
            spawnedUnit = null;
            spawnedEvent = default;

            if (player == null || string.IsNullOrEmpty(cardId)) return false;
            if (!player.Elixir.CanAfford(GetCostByCardId(cardId))) return false;

            var card = _cardLookup.Find(cardId);
            if (card == null) return false;
            if (card is UnitCardDefinition def)
            {
                spawnedUnit = def.CreateUnit(position, player.Side);
                spawnedEvent = new UnitSpawnedEvent(spawnedUnit.InstanceId, cardId, position, player.Side);
                return true;
            }
            return false;
        }

        private int GetCostByCardId(string cardId)
        {
            var card = _cardLookup.Find(cardId);
            return card?.ElixirCost ?? 0;
        }

        private class UnitCardDefinition : Card
        {
            public override CardType Type => CardType.Unit;
            public int MaxHp { get; }
            public Damage Damage { get; }
            public float MoveSpeed { get; }
            public float AttackSpeed { get; }
            public int Range { get; }

            public UnitCardDefinition(string id, string name, int cost, string lore,
                int maxHp, Damage damage, float moveSpeed, float attackSpeed, int range)
                : base(id, name, cost, lore)
            {
                MaxHp = maxHp;
                Damage = damage;
                MoveSpeed = moveSpeed;
                AttackSpeed = attackSpeed;
                Range = range;
            }

            public Unit CreateUnit(TilePosition pos, PlayerSide side)
            {
                return new Unit(Id, DisplayName, ElixirCost, LoreText,
                    MaxHp, Damage, MoveSpeed, AttackSpeed, Range, pos, side);
            }
        }
    }
}
