using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CarTaxiManager : MonoBehaviour
{
    //[SerializeField] private CarCheckCollision carCheckCollision;

    [Inject] private GameManager _gameManager;

    private bool _boardingPassenger;
    private bool _hasPassenger;
    private CarCheckCollision _currentCarCheckCollision;

    public event Action OnPassengerIn = () => Debug.Log("OnPassengerIn invoked");
    public event Action OnPassengerOut = () => Debug.Log("OnPassengerOut invoked");

    public bool HasPassenger
    {
        get { return _hasPassenger; }
    }
    
    private void OnEnable()
    {
        //carCheckCollision.OnEnterTriggerTarget += PassengerInOrOutChecking;
        _gameManager.OnGameStarted.AddListener(OnGameStartedHandler);
        CarGameController.Instance.OnCarChanged += OnCarChangedHandler;
    }

    private void OnDisable()
    {
        //carCheckCollision.OnEnterTriggerTarget += PassengerInOrOutChecking;
        _gameManager.OnGameStarted.RemoveListener(OnGameStartedHandler);
        CarGameController.Instance.OnCarChanged -= OnCarChangedHandler;
    }

    private void OnGameStartedHandler()
    {
        _currentCarCheckCollision = CarGameController.PlayerCar.carCheckCollision;
        //Debug.Log($"_currentCarCheckCollision: {_currentCarCheckCollision}");
        _currentCarCheckCollision.OnEnterTriggerTarget += PassengerInOrOutChecking;
        _currentCarCheckCollision.OnExitTriggerTarget += OnExitTriggerTargetHandler;
    }

    private void OnCarChangedHandler()
    {
        Debug.Log("OnCarChangedHandler invoked");
        if (!_currentCarCheckCollision)
        {
            _currentCarCheckCollision.OnEnterTriggerTarget -= PassengerInOrOutChecking;
            _currentCarCheckCollision.OnExitTriggerTarget -= OnExitTriggerTargetHandler;
        }
            
        _currentCarCheckCollision = CarGameController.PlayerCar.carCheckCollision;
        _currentCarCheckCollision.OnEnterTriggerTarget += PassengerInOrOutChecking;
        _currentCarCheckCollision.OnExitTriggerTarget += OnExitTriggerTargetHandler;
    }

    private void PassengerInOrOutChecking()
    {
        Debug.Log("PassengerInOrOutChecking invoked");
        if(_boardingPassenger) return;
        
        _boardingPassenger = true;
        StartCoroutine(WaitStopCar());
    }

    private void OnExitTriggerTargetHandler()
    {
        _boardingPassenger = false;
    }

    private IEnumerator WaitStopCar()
    {
        while (CarGameController.PlayerCar.SpeedInHour > 1 && _boardingPassenger)
        {
            yield return new WaitForEndOfFrame();
        }

        if (_boardingPassenger)
        {
            if (_hasPassenger)
            {
                _hasPassenger = false;
                OnPassengerOut?.Invoke();
            }
            else
            {
                _hasPassenger = true;
                OnPassengerIn?.Invoke();
            }
            
            _boardingPassenger = false;
        }
    }
}
