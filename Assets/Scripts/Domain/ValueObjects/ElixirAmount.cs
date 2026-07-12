using System;

namespace ClashTico.Domain.ValueObjects
{
    public readonly struct ElixirAmount : IEquatable<ElixirAmount>
    {
        public readonly int Value;
        public readonly int Max;

        public ElixirAmount(int value, int max = 10)
        {
            if (max < 1) throw new ArgumentOutOfRangeException(nameof(max));
            if (value < 0) value = 0;
            if (value > max) value = max;
            Value = value;
            Max = max;
        }

        public static ElixirAmount Zero => new ElixirAmount(0);
        public static ElixirAmount Full => new ElixirAmount(10);

        public bool CanAfford(int cost) => Value >= cost;

        public ElixirAmount Add(int amount) => new ElixirAmount(Value + amount, Max);
        public ElixirAmount Spend(int amount)
        {
            if (amount > Value) throw new InvalidOperationException("Not enough elixir");
            return new ElixirAmount(Value - amount, Max);
        }

        public bool Equals(ElixirAmount other) => Value == other.Value && Max == other.Max;
        public override bool Equals(object obj) => obj is ElixirAmount a && Equals(a);
        public override int GetHashCode() => HashCode.Combine(Value, Max);
        public override string ToString() => $"{Value}/{Max}";
    }
}
