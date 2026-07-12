using ClashTico.Domain.Entities;

namespace ClashTico.Application.UseCases
{
    public class ResolveAttackUseCase
    {
        public void Resolve(Unit attacker, Unit target)
        {
            if (attacker == null || target == null) return;
            if (target.IsDead || attacker.IsDead) return;
            target.TakeDamage(attacker.AttackDamage);
        }

        public void Resolve(Unit attacker, Tower target)
        {
            if (attacker == null || target == null) return;
            if (target.IsDestroyed || attacker.IsDead) return;
            target.TakeDamage(attacker.AttackDamage);
        }
    }
}
