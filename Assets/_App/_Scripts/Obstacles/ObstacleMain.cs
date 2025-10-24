using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

public class ObstacleMain : MonoBehaviour
{
    [Inject] private GameManager _gameManager;
    //[Inject] private ObstacleManager _obstacleManager;

    // private void OnEnable()
    // {
    //     _gameManager.OnLoaded.AddListener(OnGameLoadedHandler);
    // }
    //
    // private void OnDisable()
    // {
    //     _gameManager.OnLoaded.RemoveListener(OnGameLoadedHandler);
    // }

    // private void OnGameLoadedHandler()
    // {
    //     DeactivateAll();
    //    // _obstacleManager.AddObstacleMain(this);
    // }

    public void ActivateRandomObstacle()
    {
        DeactivateAll();
        
        int randomIndex = Random.Range(0, transform.childCount);
        transform.GetChild(randomIndex).gameObject.SetActive(true);
    }

    private void DeactivateAll()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }
    }
}
