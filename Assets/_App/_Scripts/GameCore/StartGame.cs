using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class StartGame : MonoBehaviour
{
    [SerializeField] private float countdownTime;
    
    [Inject] private GameManager _gameManager;

    private void OnEnable()
    {
        _gameManager.OnLoaded.AddListener(OnLoadedHandler);
    }

    private void OnDisable()
    {
        _gameManager.OnLoaded.RemoveListener(OnLoadedHandler);
    }

    private void OnLoadedHandler()
    {
        _gameManager.UpdateCurrentState(EGameState.GameStarted);
    }
}
