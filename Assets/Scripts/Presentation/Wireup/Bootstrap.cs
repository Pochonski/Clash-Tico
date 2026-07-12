using UnityEngine;
using ClashTico.Application.Services;
using ClashTico.Domain.Repositories;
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

            var cardRepo = (ICardRepository)_cardCatalog;
            Context = GameCompositionRoot.Build(cardRepository: cardRepo);

            TimeProvider = new UnityTimeProvider();
            InputService = new UnityInputService();
            UINavigation = new SceneUINavigationService();

            Debug.Log("[Bootstrap] GameContext initialized. Cards in catalog: " +
                (_cardCatalog != null ? _cardCatalog.AllCards.Count.ToString() : "0"));
        }
    }
}
