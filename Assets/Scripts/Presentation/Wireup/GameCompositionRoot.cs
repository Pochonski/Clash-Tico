using ClashTico.Application.UseCases;
using ClashTico.Domain.DomainServices;
using ClashTico.Domain.Repositories;
using ClashTico.Infrastructure.Persistence;

namespace ClashTico.Presentation.Wireup
{
    public static class GameCompositionRoot
    {
        public static GameContext Build(
            ICardRepository cardRepository = null,
            IDeckRepository deckRepository = null)
        {
            deckRepository ??= new JsonFileDeckRepository();

            var cardLookup = new CardLookupService(cardRepository);
            var deckValidator = new DeckValidationService();

            var ctx = new GameContext
            {
                CardRepository = cardRepository,
                DeckRepository = deckRepository,
                CardLookup = cardLookup,
                DeckValidator = deckValidator,
                BuildDeckUseCase = new BuildDeckUseCase(),
                ValidateDeckUseCase = new ValidateDeckUseCase(deckValidator),
                SaveDeckUseCase = new SaveDeckUseCase(deckRepository),
                LoadDecksUseCase = new LoadDecksUseCase(deckRepository),
                DeleteDeckUseCase = new DeleteDeckUseCase(deckRepository),
                DeployCardUseCase = new DeployCardUseCase(cardLookup),
                ResolveAttackUseCase = new ResolveAttackUseCase(),
                TickMatchStateUseCase = new TickMatchStateUseCase()
            };
            return ctx;
        }
    }
}
