using UnityEngine;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Infrastructure.CardAssets
{
    [CreateAssetMenu(fileName = "StructureCard", menuName = "ClashTico/Structure Card", order = 1)]
    public class StructureCardSO : CardSO
    {
        public override CardType Type => CardType.Structure;

        [Header("Estructura")]
        [SerializeField] private int _maxHp = 800;
        [SerializeField] private float _spawnInterval = 6f;
        [SerializeField] private int _maxSpawnedUnits = 6;
        [SerializeField] private bool _spawnsTowardsStructures = true;

        [Header("Spawns")]
        [SerializeField] private GameObject _spawnedPrefab;
        [SerializeField] private int _spawnCountPerTick = 2;

        public int MaxHp => _maxHp;
        public float SpawnInterval => _spawnInterval;
        public int MaxSpawnedUnits => _maxSpawnedUnits;
        public bool SpawnsTowardsStructures => _spawnsTowardsStructures;
        public GameObject SpawnedPrefab => _spawnedPrefab;
        public int SpawnCountPerTick => _spawnCountPerTick;

        public Damage GetSpawnDamage() => new Damage(40, DamageType.Physical);
    }
}
