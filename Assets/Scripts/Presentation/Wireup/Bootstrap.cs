using UnityEngine;
using ClashTico.Application.Services;
using ClashTico.Infrastructure.Persistence;

namespace ClashTico.Presentation.Wireup
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private ScriptableObjectCardRepository _cardCatalog;

        public GameContext Context { get; private set; }
        public ITimeProvider TimeProvider { get; private set; }
        public IInputService InputService { get; private set; }
        public IUINavigationService UINavigation { get; private set; }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);

            ICardRepository cardRepo = _cardCatalog;
            Context = GameCompositionRoot.Build(cardRepository: cardRepo);

            TimeProvider = new UnityTimeProvider();
            InputService = new UnityInputService();
            UINavigation = new SceneUINavigationService();

            Debug.Log("[Bootstrap] GameContext initialized. Cards: " +
                (_cardCatalog != null ? _cardCatalog.AllCards.Count.ToString() : "0"));
        }

        private void Update()
        {
            if (Context?.TickMatchStateUseCase == null || TimeProvider == null) return;
            var dummy = new Domain.Entities.Player(
                System.Guid.NewGuid(),
                "Local",
                Domain.Enums.PlayerSide.Left,
                Domain.ValueObjects.ElixirAmount.Zero,
                new System.Collections.Generic.List<string>(),
                isLocal: true);
            Context.TickMatchStateUseCase.Tick(dummy, TimeProvider.DeltaTime);
        }
    }
}
