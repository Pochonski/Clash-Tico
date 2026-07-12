using ClashTico.Domain.Entities;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Application.UseCases
{
    public class TickMatchStateUseCase
    {
        public const int ELIXIR_REGEN_INTERVAL_SECONDS = 3;
        public const int ELIXIR_REGEN_AMOUNT = 1;
        public const int MAX_ELIXIR = 10;
        public const float ELIXIR_REGEN_TICK = 2.5f;

        private float _elixirTimer;

        public void Tick(Player player, float deltaTime)
        {
            if (player == null) return;
            _elixirTimer += deltaTime;
            if (_elixirTimer >= ELIXIR_REGEN_TICK)
            {
                _elixirTimer -= ELIXIR_REGEN_TICK;
                var current = player.Elixir;
                var newAmount = current.Value + ELIXIR_REGEN_AMOUNT;
                if (newAmount > MAX_ELIXIR) newAmount = MAX_ELIXIR;
                player.SetElixir(new ElixirAmount(newAmount, MAX_ELIXIR));
            }
        }

        public void Tick(GameState state, float deltaTime)
        {
            state?.AdvanceTime(deltaTime);
        }
    }
}
