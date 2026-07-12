using ClashTico.Domain.Cards;
using ClashTico.Domain.DomainEvents;
using ClashTico.Domain.DomainServices;
using ClashTico.Domain.Entities;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Application.UseCases
{
    public class DeployCardUseCase
    {
        private readonly CardLookupService _cardLookup;

        public DeployCardUseCase(CardLookupService cardLookup)
        {
            _cardLookup = cardLookup;
        }

        public bool TryDeploy(
            Player player,
            string cardId,
            TilePosition position,
            out Unit spawnedUnit,
            out UnitSpawnedEvent spawnedEvent)
        {
            spawnedUnit = null;
            spawnedEvent = default;

            if (player == null || string.IsNullOrEmpty(cardId)) return false;

            var card = _cardLookup.Find(cardId);
            if (card == null) return false;
            if (!player.Elixir.CanAfford(card.ElixirCost)) return false;

            if (card is UnitCardDefinition def)
            {
                spawnedUnit = def.CreateUnit(position, player.Side);
                spawnedEvent = new UnitSpawnedEvent(spawnedUnit.InstanceId, cardId, position, player.Side);
                player.SetElixir(player.Elixir.Spend(card.ElixirCost));
                return true;
            }
            return false;
        }
    }
}