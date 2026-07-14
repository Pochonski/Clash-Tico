namespace ClashTico.Domain.Entities
{
    public interface IDamageable
    {
        int CurrentHp { get; }
        int MaxHp { get; }
    }
}
