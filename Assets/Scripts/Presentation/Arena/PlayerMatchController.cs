using System;
using System.Collections.Generic;
using UnityEngine;
using ClashTico.Application.UseCases;
using ClashTico.Domain.Entities;
using ClashTico.Domain.Enums;
using ClashTico.Domain.Repositories;
using ClashTico.Domain.ValueObjects;
using ClashTico.Domain.Services;
using ClashTico.Infrastructure.CardAssets;
using ClashTico.Presentation.Cards;

namespace ClashTico.Presentation.Arena
{
    public class PlayerMatchController : MonoBehaviour
    {
        [SerializeField] private int _level = 1;
        [SerializeField] private string[] _deckCardIds = new[]
        {
            "la_llorona", "la_llorona", "la_llorona",
            "la_llorona", "la_llorona", "la_llorona",
            "la_llorona", "la_llorona"
        };
        [SerializeField] private int _startingElixir = 5;
        [SerializeField] private int _maxElixir = 10;
        [SerializeField] private int _seed = 42;

        public Player Player { get; private set; }
        public Hand Hand { get; private set; }
        public MatchDeck Deck { get; private set; }
        public int ElixirAmount => Player != null ? Player.Elixir.Value : 0;
        public int MaxElixir => _maxElixir;
        public int Level => _level;

        public event Action OnStateChanged;
        public event Action<string> OnCardDeployed;
        public event Action<string> OnCardDiscarded;

        private readonly Dictionary<string, CardDisplayData> _cardData = new Dictionary<string, CardDisplayData>();

        private void Awake()
        {
            Player = new Player(
                Guid.NewGuid(),
                "Player Left",
                PlayerSide.Left,
                new ElixirAmount(_startingElixir, _maxElixir),
                _deckCardIds,
                _level,
                isLocal: true);
        }

        public void BuildDeck(BuildMatchDeckUseCase buildUseCase, ICardRepository cardRepo)
        {
            Deck = buildUseCase.Execute(_deckCardIds, _seed);
            Hand = new Hand();
            DeckService.SeedInitialHand(Hand, Deck);
            CacheCardData(cardRepo);
            RaiseStateChanged();
        }

        public void CacheCardData(ICardRepository cardRepo)
        {
            foreach (var cardId in _deckCardIds)
            {
                if (_cardData.ContainsKey(cardId)) continue;
                CardSO card = null;
                if (cardRepo != null) cardRepo.TryGetById(cardId, out card);
                _cardData[cardId] = new CardDisplayData
                {
                    Artwork = card != null && card.Artwork != null ? card.Artwork : null,
                    ElixirCost = card != null ? card.ElixirCost : 0,
                    DisplayName = card != null ? card.DisplayName : cardId
                };
            }
        }

        public CardDisplayData GetCardData(string cardId)
        {
            return _cardData.TryGetValue(cardId, out var data) ? data : null;
        }

        public bool CanAfford(int cost) => Player != null && Player.Elixir.CanAfford(cost);

        public bool TryDeploy(string cardId, TilePosition tile, DeployCardUseCase deployUseCase)
        {
            if (Player == null || Hand == null || Deck == null) return false;
            if (!Hand.Contains(cardId)) return false;

            bool deployed = deployUseCase.TryDeploy(Player, cardId, tile, out _, out _);
            if (deployed)
            {
                Hand.Remove(cardId);
                OnCardDeployed?.Invoke(cardId);
                RaiseStateChanged();
            }
            return deployed;
        }

        public void RefillHand(RefillHandUseCase refillUseCase)
        {
            if (Hand == null || Deck == null) return;
            refillUseCase.Execute(Hand, Deck);
            RaiseStateChanged();
        }

        public void TickElixir(float deltaTime)
        {
            if (Player == null) return;
            int newValue = Mathf.Min(Player.Elixir.Value + Mathf.FloorToInt(deltaTime / 2.5f), _maxElixir);
            if (newValue != Player.Elixir.Value)
            {
                Player.SetElixir(new ElixirAmount(newValue, _maxElixir));
                RaiseStateChanged();
            }
        }

        public void Reset()
        {
            Player.SetElixir(new ElixirAmount(_startingElixir, _maxElixir));
            Deck = new MatchDeck(_deckCardIds);
            Deck.Shuffle(_seed);
            Hand = new Hand();
            DeckService.SeedInitialHand(Hand, Deck);
            RaiseStateChanged();
        }

        private void RaiseStateChanged() => OnStateChanged?.Invoke();
    }
}