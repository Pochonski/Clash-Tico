using System;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Domain.Entities
{
    public class Tower : Card, IDamageable
    {
        public const int MIN_LEVEL = 1;
        public const int MAX_LEVEL = 14;
        public const float LEVEL_SCALING = 0.05f;

        public override CardType Type => CardType.Structure;

        public TowerType TowerKind { get; private set; }
        public int Level { get; private set; }
        public TilePosition Position { get; private set; }
        public PlayerSide OwnerSide { get; private set; }
        public bool IsDestroyed => CurrentHp <= 0;

        private readonly int _baseMaxHp;
        private readonly int _baseDamagePerSecond;
        private readonly int _attackRange;

        public int MaxHp => (int)Math.Round(_baseMaxHp * GetLevelMultiplier(Level));
        public int CurrentHp { get; private set; }
        public int DamagePerSecond => (int)Math.Round(_baseDamagePerSecond * GetLevelMultiplier(Level));
        public int AttackRange => _attackRange;

        public Tower(
            string id,
            string displayName,
            int elixirCost,
            string loreText,
            TowerType towerKind,
            int baseMaxHp,
            int baseDamagePerSecond,
            int attackRange,
            TilePosition position,
            PlayerSide ownerSide,
            int level = 1)
            : base(id, displayName, elixirCost, loreText)
        {
            if (baseMaxHp < 1) throw new ArgumentOutOfRangeException(nameof(baseMaxHp));
            if (attackRange < 0) throw new ArgumentOutOfRangeException(nameof(attackRange));
            TowerKind = towerKind;
            Level = ClampLevel(level);
            _baseMaxHp = baseMaxHp;
            _baseDamagePerSecond = Math.Max(0, baseDamagePerSecond);
            _attackRange = attackRange;
            CurrentHp = MaxHp;
            Position = position;
            OwnerSide = ownerSide;
        }

        public void TakeDamage(Damage damage)
        {
            int actual = damage.Type == DamageType.True ? damage.Amount
                : Math.Max(0, damage.Amount);
            CurrentHp = Math.Max(0, CurrentHp - actual);
        }

        public void SetLevel(int level) => Level = ClampLevel(level);

        public static float GetLevelMultiplier(int level)
        {
            int clamped = ClampLevelStatic(level);
            return 1f + (clamped - 1) * LEVEL_SCALING;
        }

        private static int ClampLevel(int level)
        {
            if (level < MIN_LEVEL) return MIN_LEVEL;
            if (level > MAX_LEVEL) return MAX_LEVEL;
            return level;
        }

        private static int ClampLevelStatic(int level)
        {
            if (level < MIN_LEVEL) return MIN_LEVEL;
            if (level > MAX_LEVEL) return MAX_LEVEL;
            return level;
        }
    }
}