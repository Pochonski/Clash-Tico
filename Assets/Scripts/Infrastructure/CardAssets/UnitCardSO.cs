using UnityEngine;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Infrastructure.CardAssets
{
    [CreateAssetMenu(fileName = "UnitCard", menuName = "ClashTico/Unit Card", order = 0)]
    public class UnitCardSO : CardSO
    {
        public override CardType Type => CardType.Unit;

        [Header("Combate")]
        [SerializeField] private int _maxHp = 500;
        [SerializeField] private int _damage = 50;
        [SerializeField] private DamageType _damageType = DamageType.Physical;
        [SerializeField] private float _movementSpeed = 2f;
        [SerializeField] private float _attackSpeed = 1.0f;
        [SerializeField] private int _attackRange = 1;

        [Header("Spawn")]
        [SerializeField] private float _spawnTime = 0.5f;
        [SerializeField] private int _maxLiveUnits = 1;

        public int MaxHp => _maxHp;
        public int Damage => _damage;
        public DamageType DamageType => _damageType;
        public float MovementSpeed => _movementSpeed;
        public float AttackSpeed => _attackSpeed;
        public int AttackRange => _attackRange;
        public float SpawnTime => _spawnTime;
        public int MaxLiveUnits => _maxLiveUnits;

        public Damage GetDamage() => new Damage(_damage, _damageType);
    }
}
