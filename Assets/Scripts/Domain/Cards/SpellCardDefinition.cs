using ClashTico.Domain.Entities;
using ClashTico.Domain.Enums;

namespace ClashTico.Domain.Cards
{
    public class SpellCardDefinition : Card
    {
        public override CardType Type => CardType.Spell;
        public int Radius { get; }
        public float Duration { get; }
        public float DamagePerSecond { get; }
        public bool Instant { get; }

        public SpellCardDefinition(string id, string name, int cost, string lore,
            int radius, float duration, float damagePerSecond, bool instant)
            : base(id, name, cost, lore)
        {
            Radius = radius;
            Duration = duration;
            DamagePerSecond = damagePerSecond;
            Instant = instant;
        }
    }
}