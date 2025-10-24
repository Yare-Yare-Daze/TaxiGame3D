using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

public class PauseGameMenu : MonoBehaviour
{
    [SerializeField] private Transform pauseMenuPanel;
    [SerializeField] private Text timeSpentText;

    //[Inject] private GameManager _gameManager;
    [Inject] private LevelTimer _levelTimer;
     
    private void OnEnable()
    {
        //_gameManager.OnGamePause.AddListener(PauseActivated);
        //_gameManager.OnGameUnPause.AddListener(GameUnPaused);
    }

    private void OnDisable()
    {
        //_gameManager.OnGamePause.RemoveListener(PauseActivated);
        //_gameManager.OnGameUnPause.RemoveListener(GameUnPaused);
    }

    public void ActivatePause()
    {
        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0.0f;
        timeSpentText.text = _levelTimer.GetTimeString();
    }

    public void OnClickContinue()
    {
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1.0f;
    }

    public void OnClickMenu()
    {
        SceneManager.LoadScene(ProjectData.sceneMenu);
    }
}
