using System;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Domain.DomainEvents
{
    public readonly struct UnitSpawnedEvent : IDomainEvent
    {
        public readonly Guid UnitId;
        public readonly string CardId;
        public readonly TilePosition Position;
        public readonly PlayerSide OwnerSide;

        public UnitSpawnedEvent(Guid unitId, string cardId, TilePosition position, PlayerSide ownerSide)
        {
            UnitId = unitId;
            CardId = cardId;
            Position = position;
            OwnerSide = ownerSide;
        }
    }
}
