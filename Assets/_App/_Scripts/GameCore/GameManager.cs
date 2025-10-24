using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    [Header("Game Events")]
    public UnityEvent OnLoaded;
    public UnityEvent OnGameStarted;
    public UnityEvent OnGameEnded;
    public UnityEvent OnGameResultsStarted;
    public UnityEvent OnGameResultsEnded;
    public UnityEvent OnGamePause;
    public UnityEvent OnGameUnPause;
    public UnityEvent OnGameEndedContinue;
    
    private Queue<EGameState> _queueStatesToChange;
    private bool _isBusy;

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            _isBusy = value;
        }
    }

    private void Loaded()
    {
        Debug.Log("Loaded");
        OnLoaded?.Invoke();
    }

    private void GameStarted()
    {
        Debug.Log("GameStarted");
        OnGameStarted?.Invoke();
    }
    private void GameEnded() { OnGameEnded?.Invoke(); }
    private void GameResultsStarted() { OnGameResultsStarted?.Invoke(); }
    private void GameResultsEnded() { OnGameResultsEnded?.Invoke(); }
    private void GamePause() { OnGamePause?.Invoke(); }
    private void GameUnPause() { OnGameUnPause?.Invoke(); }
    private void GameEndedContinue() { OnGameEndedContinue?.Invoke(); }

    private bool _isPaused;
    private GameStateMachine _gameStateMachine;

    private void Start()
    {
        Time.timeScale = 1.0f;
        Initialize();
    }
    
    private void Initialize()
    {
        _gameStateMachine = new GameStateMachine();
        _queueStatesToChange = new Queue<EGameState>();
        
        _gameStateMachine.OnCurrentStateChanged += state =>
        {
            IsBusy = false;

            if (_queueStatesToChange.Count > 0)
            {
                Debug.Log("Queue of states is not empty, dequeueding...");
                var dequeuedState = _queueStatesToChange.Dequeue();
                UpdateCurrentState(dequeuedState);
            }
        };
        UpdateCurrentState(EGameState.Loaded);
    }

    public void UpdateCurrentState(EGameState nextGameState)
    {
        if (IsBusy)
        {
            _queueStatesToChange.Enqueue(nextGameState);
            Debug.Log($"Enqueued state: {nextGameState}");
            return;
        }

        IsBusy = true;
        Debug.Log($"UpdateCurrentState invoked with nextGameState: {nextGameState}");
        
        switch (nextGameState)
        {
            case EGameState.Off:
                break;
            case EGameState.Loaded:
                if (_gameStateMachine.CurrentState != EGameState.Off)
                {
                    Debug.LogWarning($"State Loaded can set only from {EGameState.Off}");
                    return;
                }
                
                Loaded();
                break;
            case EGameState.GameStarted:
                if (_gameStateMachine.CurrentState != EGameState.Loaded || _gameStateMachine.CurrentState == EGameState.GameStarted)
                {
                    Debug.LogWarning($"State GameStarted can set only from {EGameState.Loaded}");
                    return;
                }
                
                GameStarted();
                break;
            case EGameState.GameEnded:
                GameEnded();
                break;
            
            case EGameState.GameResultsStarted:
                GameResultsStarted();
                break;
            
            case EGameState.GameResultsEnded:
                GameResultsEnded();
                break;
            
            case EGameState.GamePausing:
                GamePause();
                break;
            
            case EGameState.GameUnPausing:
                GameUnPause();
                break;
            
            case EGameState.GameEndedContinue:
                GameEndedContinue();
                break;
            
            default:
                throw new ArgumentOutOfRangeException(nameof(nextGameState), nextGameState, null);
        }

        _gameStateMachine.TransitionTo(nextGameState);
    }
}
