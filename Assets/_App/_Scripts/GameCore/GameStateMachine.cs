using System;
using UnityEngine;

public enum EGameState
{
    Off,
    Loaded,
    GameStarted,
    GameEnded,
    GameResultsStarted,
    GameResultsEnded,
    GamePausing,
    GameUnPausing,
    GameEndedContinue
}

[Serializable]
public class GameStateMachine
{
    private EGameState _currentGameState;

    public event Action<EGameState> OnCurrentStateChanged;
    
    public EGameState CurrentState
    {
        get
        {
            return _currentGameState;
        }
        private set
        {
            _currentGameState = value;
            OnCurrentStateChanged?.Invoke(_currentGameState);
            Debug.Log($"Current state: {_currentGameState}");
        }
    }

    private void SetState(EGameState gameState)
    {
        if (gameState != _currentGameState)
        {
            CurrentState = gameState;
        }
        else
        {
            Debug.LogWarning("Current game state already enable.");
        }
    }

    public void TransitionTo(EGameState nextState)
    {
        SetState(nextState);
    }
}