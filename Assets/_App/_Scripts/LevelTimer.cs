using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class LevelTimer : MonoBehaviour
{
    [Header("Countdown settings")]
    [SerializeField] private bool isCountdown;
    [SerializeField] [Range(0, 10)] private int startMinutes;
    [SerializeField] [Range(0, 60)] private int startSeconds;
    
    [Inject] private GameManager _gameManager;
    
    private float _allTime;
    private int _seconds;
    private int _minutes;
    private bool _needTimer;

    public float AllTime
    {
        get { return _allTime; }
    }

    private int Seconds
    {
        get { return _seconds; }
        set
        {
            _seconds = value;

            if (isCountdown)
            {
                if (_seconds <= 0)
                {
                    Minutes--;
                    _seconds = 60;
                }
            }
            else
            {
                if (_seconds >= 60)
                {
                    Minutes++;
                    _seconds = 0;
                }
            }
        }
    }

    private int Minutes
    {
        get { return _minutes; }
        set
        {
            _minutes = value;
        }
    }

    private void OnEnable()
    {
        _gameManager.OnGameStarted.AddListener(OnGameStartedHandler);
        _gameManager.OnGameEnded.AddListener(OnGameEndedHandler);
    }

    private void OnDisable()
    {
        _gameManager.OnGameStarted.RemoveListener(OnGameStartedHandler);
        _gameManager.OnGameEnded.RemoveListener(OnGameEndedHandler);
    }

    private void OnGameEndedHandler()
    {
        _needTimer = false;
    }

    private void OnGameStartedHandler()
    {
        _allTime = 0;
        _needTimer = true;
        if (isCountdown)
        {
            Seconds = startSeconds;
            Minutes = startMinutes;
            StartCoroutine(TimerCountdown());
        }
        else
        {
            Seconds = 0;
            Minutes = 0;
            StartCoroutine(Timer());
        }
    }

    public string GetTimeString()
    {
        string minutesStr;
        string secondsStr;

        if (Minutes >= 10)
        {
            minutesStr = Minutes.ToString();
        }
        else
        {
            minutesStr = $"0{Minutes}";
        }
        
        if (Seconds >= 10)
        {
            secondsStr = Seconds.ToString();
        }
        else
        {
            secondsStr = $"0{Seconds}";
        }

        return $"{minutesStr}:{secondsStr}";
    }

    private IEnumerator TimerCountdown()
    {
        while (_needTimer && Minutes > 0 && Seconds > 0)
        {
            yield return new WaitForSeconds(1);
            Seconds--;
            
            Debug.Log(GetTimeString());
        }
        
        Debug.Log("Timer countdown is over");
    }

    private IEnumerator Timer()
    {
        while (_needTimer)
        {
            yield return new WaitForSeconds(1);
            _allTime++;
            Seconds++;
            
            //Debug.Log(GetTimeString());
        }
        
        Debug.Log("Timer is ended");
    }
}
