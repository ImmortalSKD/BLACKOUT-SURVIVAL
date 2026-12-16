using System;

namespace Blackout.Core
{
    public interface IGameStateMachine
    {
        GameState CurrentState { get; }
        void TransitionTo(GameState newState);
        event Action<GameState, GameState> OnStateChanged;
    }
}