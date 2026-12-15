using System;

namespace Blackout.Core
{
    public sealed class GameStateMachine : IGameStateMachine
    {
        private GameState _currentState = GameState.None;

        public GameState CurrentState => _currentState;

        public event Action<GameState, GameState> OnStateChanged;

        public void TransitionTo(GameState newState)
        {
            if (_currentState == newState)
                return;

            var previousState = _currentState;
            _currentState = newState;
            OnStateChanged?.Invoke(previousState, newState);
            UnityEngine.Debug.Log($"[GameStateMachine] Transitioned: {previousState} → {newState}");
        }
    }
}