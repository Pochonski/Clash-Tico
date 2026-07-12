using System;

namespace ClashTico.Domain.DomainEvents
{
    public readonly struct UnitDiedEvent : IDomainEvent
    {
        public readonly Guid UnitId;
        public readonly string CardId;
        public readonly Guid? KillerUnitId;
        public readonly Guid? KillerTowerId;

        public UnitDiedEvent(Guid unitId, string cardId, Guid? killerUnitId = null, Guid? killerTowerId = null)
        {
            UnitId = unitId;
            CardId = cardId;
            KillerUnitId = killerUnitId;
            KillerTowerId = killerTowerId;
        }
    }
}
