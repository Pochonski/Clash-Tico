using ClashTico.Domain.Entities;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Domain.Cards
{
    public class UnitCardDefinition : Card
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