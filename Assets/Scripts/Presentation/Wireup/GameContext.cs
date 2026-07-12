using ClashTico.Application.UseCases;
using ClashTico.Domain.DomainServices;
using ClashTico.Domain.Repositories;

namespace ClashTico.Presentation.Wireup
{
    public class GameContext
    {
        public ICardRepository CardRepository { get; set; }
        public IDeckRepository DeckRepository { get; set; }
        public CardLookupService CardLookup { get; set; }
        public DeckValidationService DeckValidator { get; set; }
        public BuildDeckUseCase BuildDeckUseCase { get; set; }
        public ValidateDeckUseCase ValidateDeckUseCase { get; set; }
        public SaveDeckUseCase SaveDeckUseCase { get; set; }
        public LoadDecksUseCase LoadDecksUseCase { get; set; }
        public DeleteDeckUseCase DeleteDeckUseCase { get; set; }
        public DeployCardUseCase DeployCardUseCase { get; set; }
        public ResolveAttackUseCase ResolveAttackUseCase { get; set; }
        public TickMatchStateUseCase TickMatchStateUseCase { get; set; }
    }
}
