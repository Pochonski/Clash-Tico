using System;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Domain.Entities
{
    public class Unit : Card, IDamageable
    {
        public override CardType Type => CardType.Unit;

        public Guid InstanceId { get; private set; }
        public int MaxHp { get; private set; }
        public int CurrentHp { get; private set; }
        public Damage AttackDamage { get; private set; }
        public float MovementSpeed { get; private set; }
        public float AttackSpeed { get; private set; }
        public int AttackRange { get; private set; }
        public TilePosition Position { get; private set; }
        public PlayerSide OwnerSide { get; private set; }
        public bool IsDead => CurrentHp <= 0;

        public Unit(
            string id,
            string displayName,
            int elixirCost,
            string loreText,
            int maxHp,
            Damage attackDamage,
            float movementSpeed,
            float attackSpeed,
            int attackRange,
            TilePosition position,
            PlayerSide ownerSide,
            Guid instanceId = default)
            : base(id, displayName, elixirCost, loreText)
        {
            if (maxHp < 1) throw new ArgumentOutOfRangeException(nameof(maxHp));
            InstanceId = instanceId == Guid.Empty ? Guid.NewGuid() : instanceId;
            MaxHp = maxHp;
            CurrentHp = maxHp;
            AttackDamage = attackDamage;
            MovementSpeed = movementSpeed;
            AttackSpeed = attackSpeed;
            AttackRange = attackRange;
            Position = position;
            OwnerSide = ownerSide;
        }

        public void MoveTo(TilePosition newPosition) => Position = newPosition;
        public void TakeDamage(Damage damage)
        {
            int actual = damage.Type == DamageType.True ? damage.Amount
                : Math.Max(0, damage.Amount);
            CurrentHp = Math.Max(0, CurrentHp - actual);
        }
        public void Heal(int amount)
        {
            if (amount < 0) return;
            CurrentHp = Math.Min(MaxHp, CurrentHp + amount);
        }
    }
}
