using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using YG;
using Zenject;

public class EndGame : MonoBehaviour
{
    [SerializeField] private CarDriftingCheck carDriftingCheck;
    [SerializeField] private Transform gameEndPanel;
    [SerializeField] private Text timeText;
    [SerializeField] private Text averagePatienceText;
    //[SerializeField] private Text collidedCountText;
    [SerializeField] private Text driftPointsInLevelText;
    [SerializeField] private Text driftPointsMaxText;
    [SerializeField] private Button nextLevelButton;
    
    [Inject] private GameManager _gameManager;
    [Inject] private TargetManager _targetManager;
    [Inject] private LevelTimer _levelTimer;
    [Inject] private CarPassengerState _carPassengerState;

    private bool _targetsEmpty;
    private int _tempTownIndex;
    private int _tempLevelIndex;

    private void OnEnable()
    {
        _gameManager.OnGameResultsEnded.AddListener(OnGameResultsEndedHandler);
        _targetManager.OnTargetsEmpty += OnTargetsEmptyHandler;
    }

    private void OnDisable()
    {
        _gameManager.OnGameResultsEnded.RemoveListener(OnGameResultsEndedHandler);
        _targetManager.OnTargetsEmpty -= OnTargetsEmptyHandler;
        YandexGame.SaveProgress();
    }

    private void Awake()
    {
        gameEndPanel.SetActive(false);
        gameEndPanel.localScale = new Vector3(1f, 0f, 1f);
    }

    private void OnGameResultsEndedHandler()
    {
        if (_targetsEmpty)
        {
            _gameManager.UpdateCurrentState(EGameState.GameEnded);
            
            gameEndPanel.SetActive(true);
            gameEndPanel.DOScaleY(1f, 0.5f);
            timeText.text = _levelTimer.GetTimeString();
            var patiencePersent = (_carPassengerState.AllLevelPatienceDelivered / _carPassengerState.AllLevelPatienceMax) * 100;
            averagePatienceText.text = $"{(patiencePersent.ToString("f0"))}%";

            driftPointsInLevelText.text = carDriftingCheck.BestPointsInLevel.ToString("f0");
            driftPointsMaxText.text = YandexGame.savesData.maxDriftPoints.ToString("f0");

            _tempTownIndex = PlayerPrefs.GetInt(ProjectData.ppCurrentTownIndex);
            _tempLevelIndex = PlayerPrefs.GetInt(ProjectData.ppCurrentLevelIndex);

            int indexForArrayLevelsInfo = (_tempLevelIndex) * _tempTownIndex;
            if (_tempTownIndex == 1)
            {
                indexForArrayLevelsInfo = _tempLevelIndex - 1;
            }
            else if (_tempTownIndex == 2)
            {
                indexForArrayLevelsInfo = _tempLevelIndex + 2;
            }
            else if (_tempTownIndex == 3)
            {
                indexForArrayLevelsInfo = _tempLevelIndex + 5;
            }

            var driftPoints = YandexGame.savesData.levelsDriftPoints;
            if (driftPoints[indexForArrayLevelsInfo] < carDriftingCheck.BestPointsInLevel)
            {
                driftPoints[indexForArrayLevelsInfo] = carDriftingCheck.BestPointsInLevel;
                YandexGame.savesData.levelsDriftPoints = driftPoints;
            }

            var timeSpent = YandexGame.savesData.levelsTimeSpent;
            var timeSpentStr = YandexGame.savesData.levelsTimeSpentStr;
            if (timeSpent[indexForArrayLevelsInfo] > _levelTimer.AllTime)
            {
                timeSpent[indexForArrayLevelsInfo] = _levelTimer.AllTime;
                timeSpentStr[indexForArrayLevelsInfo] = _levelTimer.GetTimeString();
                YandexGame.savesData.levelsTimeSpent = timeSpent;
                YandexGame.savesData.levelsTimeSpentStr = timeSpentStr;
            }

            var averagePatience = YandexGame.savesData.levelsAveragePatience;
            if (averagePatience[indexForArrayLevelsInfo] < patiencePersent)
            {
                averagePatience[indexForArrayLevelsInfo] = patiencePersent;
                YandexGame.savesData.levelsAveragePatience = averagePatience;
            }
            
            _tempLevelIndex++;

            if (_tempLevelIndex > 3)
            {
                _tempLevelIndex = 1;
                _tempTownIndex++;
            }

            if (_tempTownIndex > 3) nextLevelButton.interactable = false;
            
            Debug.Log($"levelIndex: {_tempLevelIndex}");
            Debug.Log($"townIndex: {_tempTownIndex}");

            YandexGame.savesData.openedTownLevel[_tempTownIndex - 1, _tempLevelIndex - 1] = true;
            //PlayerPrefs.SetString($"Opened_Town_{_tempTownIndex.ToString()}_Level_{_tempLevelIndex.ToString()}", "yes");
            //PlayerPrefs.Save();
            
            
        }
    }

    private void OnTargetsEmptyHandler()
    {
        _targetsEmpty = true;
    }

    public void OnClickMenu()
    {
        SceneManager.LoadScene(ProjectData.sceneMenu);
    }

    public void OnClickContinue()
    {
        gameEndPanel.DOScaleY(0f, 0.5f).onComplete += () => gameEndPanel.SetActive(false);
        _gameManager.UpdateCurrentState(EGameState.GameEndedContinue);
    }

    public void OnClickNextLevel()
    {
        PlayerPrefs.SetInt(ProjectData.ppCurrentLevelIndex, _tempLevelIndex);
        PlayerPrefs.SetInt(ProjectData.ppCurrentTownIndex, _tempTownIndex);
        PlayerPrefs.Save();

        LevelOpenAsync.Instance.StartLoadingScene($"Town_{_tempTownIndex}");
        //SceneManager.LoadScene($"Town_{_tempTownIndex}");
    }
}
