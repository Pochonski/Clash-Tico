using System;
using ClashTico.Domain.Enums;

namespace ClashTico.Domain.DomainEvents
{
    public readonly struct TowerDestroyedEvent : IDomainEvent
    {
        public readonly Guid TowerId;
        public readonly PlayerSide OwnerSide;

        public TowerDestroyedEvent(Guid towerId, PlayerSide ownerSide)
        {
            TowerId = towerId;
            OwnerSide = ownerSide;
        }
    }
}
