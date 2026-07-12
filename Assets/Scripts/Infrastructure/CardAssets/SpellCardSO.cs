using UnityEngine;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Infrastructure.CardAssets
{
    [CreateAssetMenu(fileName = "SpellCard", menuName = "ClashTico/Spell Card", order = 2)]
    public class SpellCardSO : CardSO
    {
        public override CardType Type => CardType.Spell;

        [Header("Hechizo")]
        [SerializeField] private int _radius = 2;
        [SerializeField] private float _duration = 5f;
        [SerializeField] private float _damagePerSecond = 0;
        [SerializeField] private bool _instant = true;

        public int Radius => _radius;
        public float Duration => _duration;
        public float DamagePerSecond => _damagePerSecond;
        public bool Instant => _instant;

        public Damage GetDamage() => new Damage(80, DamageType.Magical);
    }
}
