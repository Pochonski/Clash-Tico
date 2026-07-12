using System;

namespace ClashTico.Domain.ValueObjects
{
    public readonly struct Damage : IEquatable<Damage>
    {
        public readonly int Amount;
        public readonly DamageType Type;

        public Damage(int amount, DamageType type = DamageType.Physical)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Amount = amount;
            Type = type;
        }

        public static Damage Zero => new Damage(0);
        public static Damage operator +(Damage a, Damage b) =>
            new Damage(a.Amount + b.Amount, a.Type);

        public bool Equals(Damage other) => Amount == other.Amount && Type == other.Type;
        public override bool Equals(object obj) => obj is Damage d && Equals(d);
        public override int GetHashCode() => HashCode.Combine(Amount, (int)Type);
        public override string ToString() => $"{Amount} {Type}";
    }

    public enum DamageType
    {
        Physical = 0,
        Magical = 1,
        True = 2
    }
}
