using ClashTico.Domain.Entities;
using ClashTico.Domain.Enums;

namespace ClashTico.Domain.Cards
{
    public class StructureCardDefinition : Card
    {
        public override CardType Type => CardType.Structure;
        public int MaxHp { get; }
        public float SpawnInterval { get; }
        public int MaxSpawnedUnits { get; }

        public StructureCardDefinition(string id, string name, int cost, string lore,
            int maxHp, float spawnInterval, int maxSpawnedUnits)
            : base(id, name, cost, lore)
        {
            MaxHp = maxHp;
            SpawnInterval = spawnInterval;
            MaxSpawnedUnits = maxSpawnedUnits;
        }
    }
}