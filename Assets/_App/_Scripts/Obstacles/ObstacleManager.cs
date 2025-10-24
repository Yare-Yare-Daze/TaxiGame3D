using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ObstacleManager : MonoBehaviour
{
    [Inject] private GameManager _gameManager;
    
    private List<ObstacleMain> _allObstaclesMain;

    private void Awake()
    {
        _allObstaclesMain = new List<ObstacleMain>();
        OnGameStartedHandler();
    }

    // private void OnEnable()
    // {
    //     _gameManager.OnLoaded.AddListener(OnGameLoadedHandler);
    //     _gameManager.OnGameStarted.AddListener(OnGameStartedHandler);
    // }
    //
    // private void OnDisable()
    // {
    //     _gameManager.OnLoaded.RemoveListener(OnGameLoadedHandler);
    //     _gameManager.OnGameStarted.RemoveListener(OnGameStartedHandler);
    // }
    //
    // private void OnGameLoadedHandler()
    // {
    //     
    // }

    private void OnGameStartedHandler()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            _allObstaclesMain.Add(transform.GetChild(i).GetComponent<ObstacleMain>());
        }
        Debug.Log($"_allObstaclesMain.Count: {_allObstaclesMain.Count}");
        foreach (var obstacleMain in _allObstaclesMain)
        {
            obstacleMain.ActivateRandomObstacle();
        }
    }

    // public void AddObstacleMain(ObstacleMain obstacleMain)
    // {
    //     _allObstaclesMain.Add(obstacleMain);
    // }
}
