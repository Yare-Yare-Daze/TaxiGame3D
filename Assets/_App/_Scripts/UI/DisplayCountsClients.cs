using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(Text))]
public class DisplayCountsClients : MonoBehaviour
{
    [Inject] private GameManager _gameManager;
    [Inject] private TargetManager _targetManager;

    private Text _displayCountClientsText;

    private void OnEnable()
    {
        _gameManager.OnLoaded.AddListener(OnGameLoadedHandler);
        _gameManager.OnGameStarted.AddListener(OnGameStartedHandler);
        _targetManager.OnCurrentCompletedTargetChanged += UpdateCountClientsText;
    }

    private void OnDisable()
    {
        _gameManager.OnLoaded.RemoveListener(OnGameLoadedHandler);
        _gameManager.OnGameStarted.RemoveListener(OnGameStartedHandler);
        _targetManager.OnCurrentCompletedTargetChanged -= UpdateCountClientsText;
    }

    private void OnGameLoadedHandler()
    {
        _displayCountClientsText = GetComponent<Text>();
    }

    private void OnGameStartedHandler()
    {
        
    }

    private void UpdateCountClientsText(int newValue)
    {
        _displayCountClientsText.text = $"{newValue}/{_targetManager.AllTargetsCount / 2}";
    }
}
