using System;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Domain.Entities
{
    public class Tower : Card
    {
        public override CardType Type => CardType.Structure;

        public TowerType TowerKind { get; private set; }
        public int MaxHp { get; private set; }
        public int CurrentHp { get; private set; }
        public int DamagePerSecond { get; private set; }
        public int AttackRange { get; private set; }
        public TilePosition Position { get; private set; }
        public PlayerSide OwnerSide { get; private set; }
        public bool IsDestroyed => CurrentHp <= 0;

        public Tower(
            string id,
            string displayName,
            int elixirCost,
            string loreText,
            TowerType towerKind,
            int maxHp,
            int damagePerSecond,
            int attackRange,
            TilePosition position,
            PlayerSide ownerSide)
            : base(id, displayName, elixirCost, loreText)
        {
            if (maxHp < 1) throw new ArgumentOutOfRangeException(nameof(maxHp));
            TowerKind = towerKind;
            MaxHp = maxHp;
            CurrentHp = maxHp;
            DamagePerSecond = damagePerSecond;
            AttackRange = attackRange;
            Position = position;
            OwnerSide = ownerSide;
        }

        public void TakeDamage(Damage damage)
        {
            int actual = damage.Type == DamageType.True ? damage.Amount
                : Math.Max(0, damage.Amount);
            CurrentHp = Math.Max(0, CurrentHp - actual);
        }
    }
}
