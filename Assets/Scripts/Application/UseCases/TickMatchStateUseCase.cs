using System.Collections.Generic;
using ClashTico.Domain.Entities;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Application.UseCases
{
    public class TickMatchStateUseCase
    {
        public const int ELIXIR_REGEN_AMOUNT = 1;
        public const int MAX_ELIXIR = 10;
        public const float ELIXIR_REGEN_TICK_SECONDS = 2.5f;

        private readonly Dictionary<PlayerSide, float> _timers = new Dictionary<PlayerSide, float>();

        public void Tick(Player player, float deltaTime)
        {
            if (player == null || deltaTime <= 0f) return;

            if (!_timers.TryGetValue(player.Side, out float timer))
                timer = 0f;

            timer += deltaTime;
            while (timer >= ELIXIR_REGEN_TICK_SECONDS)
            {
                timer -= ELIXIR_REGEN_TICK_SECONDS;
                int newAmount = player.Elixir.Value + ELIXIR_REGEN_AMOUNT;
                if (newAmount > MAX_ELIXIR) newAmount = MAX_ELIXIR;
                player.SetElixir(new ElixirAmount(newAmount, MAX_ELIXIR));
            }
            _timers[player.Side] = timer;
        }

        public void Tick(GameState state, float deltaTime)
        {
            state?.AdvanceTime(deltaTime);
        }
    }
}