using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CarStartSetter : MonoBehaviour
{
    [Inject] private GameManager _gameManager;

    private void OnEnable()
    {
        _gameManager.OnGameStarted.AddListener(OnGameLoadedHandler);
    }

    private void OnDisable()
    {
        _gameManager.OnGameStarted.RemoveListener(OnGameLoadedHandler);
    }

    private void OnGameLoadedHandler()
    {
        // for (int i = 0; i < transform.childCount; i++)
        // {
        //     transform.GetChild(i).gameObject.SetActive(false);
        // }
        //
        // var playerCarIndex = PlayerPrefs.GetInt(ProjectData.ppCurrentCarIndex, 1);
        // transform.GetChild(playerCarIndex).gameObject.SetActive(true);
        
        //CarGameController.Instance.UpdateCar();
    }
}
