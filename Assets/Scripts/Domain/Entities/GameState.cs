using System;
using ClashTico.Domain.Enums;

namespace ClashTico.Domain.Entities
{
    public class GameState
    {
        public Guid MatchId { get; private set; }
        public GamePhase CurrentPhase { get; private set; }
        public float ElapsedTime { get; private set; }
        public int LeftPlayerTowersDestroyed { get; private set; }
        public int RightPlayerTowersDestroyed { get; private set; }
        public PlayerSide? Winner { get; private set; }

        public GameState(Guid matchId)
        {
            MatchId = matchId;
            CurrentPhase = GamePhase.Loading;
        }

        public void EnterPhase(GamePhase phase) => CurrentPhase = phase;
        public void AdvanceTime(float seconds) => ElapsedTime += Math.Max(0, seconds);
        public void RegisterTowerDestroyed(PlayerSide side)
        {
            if (side == PlayerSide.Left) LeftPlayerTowersDestroyed++;
            else if (side == PlayerSide.Right) RightPlayerTowersDestroyed++;
        }
        public void SetWinner(PlayerSide side) => Winner = side;
    }
}
