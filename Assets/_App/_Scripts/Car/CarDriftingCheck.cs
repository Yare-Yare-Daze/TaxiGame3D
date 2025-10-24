using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class CarDriftingCheck : MonoBehaviour
{
    [SerializeField] private Transform driftPanel;
    [SerializeField] private Text driftValueText;
    
    private float _driftPoints;
    private int _driftingWheelsCount;
    private float _multiplierBySpeed;
    private bool _isDrifting;
    private float _bestPointsInLevel;

    public float DriftPoints
    {
        get { return _driftPoints; }
        private set
        {
            _driftPoints = value;
            driftValueText.text = _driftPoints.ToString("f0");
        }
    }

    public float BestPointsInLevel
    {
        get { return _bestPointsInLevel; }
    }
    
    private void OnEnable()
    {
        CarGameController.PlayerCar.Wheels[2].OnStartDrift += OnWheelStartDrift;
        CarGameController.PlayerCar.Wheels[3].OnStartDrift += OnWheelStartDrift;
        CarGameController.PlayerCar.Wheels[2].OnEndDrift += OnWheelEndDrift;
        CarGameController.PlayerCar.Wheels[3].OnEndDrift += OnWheelEndDrift;
        CarGameController.PlayerCar.carCheckCollision.OnCollided += OnCollidedHandler;
    }

    private void OnDisable()
    {
        CarGameController.PlayerCar.Wheels[2].OnStartDrift -= OnWheelStartDrift;
        CarGameController.PlayerCar.Wheels[3].OnStartDrift -= OnWheelStartDrift;
        CarGameController.PlayerCar.Wheels[2].OnEndDrift -= OnWheelEndDrift;
        CarGameController.PlayerCar.Wheels[3].OnEndDrift -= OnWheelEndDrift;
        CarGameController.PlayerCar.carCheckCollision.OnCollided -= OnCollidedHandler;
    }

    private void OnCollidedHandler()
    {
        _isDrifting = false;
    }

    private void OnWheelStartDrift()
    {
        _driftingWheelsCount++;
    }

    private void OnWheelEndDrift()
    {
        _driftingWheelsCount--;
    }

    private void Awake()
    {
        driftPanel.SetActive(false);
    }

    private void Update()
    {
        if (!_isDrifting && 
            _driftingWheelsCount >= 2 && 
            CarGameController.PlayerCar.SpeedInHour > 50 && 
            Mathf.Abs(CarGameController.PlayerCar.VelocityAngle) > 20)
        {
            _isDrifting = true;
            StartCoroutine(DisplayDrift());
            StartCoroutine(CheckEndDrift());
        }
    }

    private IEnumerator CheckEndDrift()
    {
        driftValueText.transform.localScale = Vector3.one;
        
        while (_isDrifting && CarGameController.PlayerCar.SpeedInHour > 50 && _driftingWheelsCount >= 2)
        {
            driftValueText.transform.DOShakeScale(1, new Vector3(0.5f, 0.5f, 0f));
            yield return new WaitForSeconds(1);
        }
        
        _isDrifting = false;

        if (_bestPointsInLevel < DriftPoints)
        {
            _bestPointsInLevel = DriftPoints;
        }

        var tempMaxDriftPoints = YandexGame.savesData.maxDriftPoints;
        if (tempMaxDriftPoints < DriftPoints)
        {
            YandexGame.savesData.maxDriftPoints = DriftPoints;
            YandexGame.NewLeaderboardScores("drift", (int)DriftPoints);
        }
        
        DriftPoints = 0;
    }

    private IEnumerator DisplayDrift()
    {
        driftPanel.SetActive(true);
        
        while (_isDrifting)
        {
            _multiplierBySpeed = CarGameController.PlayerCar.SpeedInHour;
            DriftPoints += Time.deltaTime * _multiplierBySpeed;
            

            yield return new WaitForEndOfFrame();
        }
        
        driftPanel.SetActive(false);
    }
}
