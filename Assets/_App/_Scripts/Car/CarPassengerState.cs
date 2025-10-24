using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CarPassengerState : MonoBehaviour
{
    [SerializeField] private float startPatienceTimeMultiplier = 2;
    [Range(0, 100)][SerializeField] private float decreasePatienceByCollisionInPercent;
    [SerializeField] private float cooldownChangePatience;

    [Inject] private CarTaxiManager _carTaxiManager;
    [Inject] private TargetManager _targetManager;

    private float _passengerPatienceValueDecrease;
    private float _currentPassengerPatience;
    private float _maxPassengerPatience;
    private float _patienceInSeconds;
    private bool _canDecreasePatience;
    private bool _needTimerPatience;
    private float _allLevelPatienceMax;
    private float _allLevelPatienceDelivered;

    public float CurrentPassengerPatience
    {
        get { return _currentPassengerPatience; }
        set
        {
            _currentPassengerPatience = Mathf.Clamp(value, 0, int.MaxValue);
            OnPassengerPatienceChanged?.Invoke(_currentPassengerPatience);

            if (_currentPassengerPatience == 0)
            {
                Debug.Log("Patience is ZEROOOOOOOOO");
                _canDecreasePatience = false;
            }
        }
    }

    public bool NeedTimerPatience => _needTimerPatience;

    public float MaxPassengerPatience
    {
        get { return _maxPassengerPatience; }
        private set
        {
            _maxPassengerPatience = Mathf.Clamp(value, 0, int.MaxValue);
        }
    }

    public float AllLevelPatienceMax => _allLevelPatienceMax;
    public float AllLevelPatienceDelivered => _allLevelPatienceDelivered;

    public event Action<float> OnPassengerPatienceChanged;
    public event Action OnNeedDisplayPassengerState;
    public event Action OnNoNeedDisplayPassengerState;

    private void OnEnable()
    {
        _carTaxiManager.OnPassengerIn += StartTrackingPassengerState;
        _carTaxiManager.OnPassengerOut += StopTrackingPassengerState;
    }

    private void OnDisable()
    {
        _carTaxiManager.OnPassengerIn -= StartTrackingPassengerState;
        _carTaxiManager.OnPassengerOut -= StopTrackingPassengerState;
    }

    private void Start()
    {
        
    }

    private void StartTrackingPassengerState()
    {
        StartCoroutine(WaitFrameStartTrackingPassengerState());
    }

    private IEnumerator WaitFrameStartTrackingPassengerState()
    {
        yield return new WaitForEndOfFrame();
        
        Debug.Log("StartTrackingPassengerState");
        OnNeedDisplayPassengerState?.Invoke();
        var vectorNextTarget = CarGameController.PlayerCar.transform.position - _targetManager.CurrentActivatedTarget.position;
        _patienceInSeconds = startPatienceTimeMultiplier * vectorNextTarget.magnitude / 10;
        _passengerPatienceValueDecrease = _patienceInSeconds * (decreasePatienceByCollisionInPercent / 100);
        MaxPassengerPatience = _patienceInSeconds;
        
        Debug.Log($"MaxPassengerPatience: {MaxPassengerPatience}, _passengerPatienceValueDecrease: {_passengerPatienceValueDecrease}");
        
        _canDecreasePatience = true;
        StartCoroutine(TimerPatience());
        CarGameController.PlayerCar.carCheckCollision.OnCollided += OnCollidedHandler;
    }

    private void StopTrackingPassengerState()
    {
        StartCoroutine(WaitFrameStopTrackingPassengerState());
    }
    
    private IEnumerator WaitFrameStopTrackingPassengerState()
    {
        yield return new WaitForEndOfFrame();
        
        Debug.Log("StopTrackingPassengerState");
        OnNoNeedDisplayPassengerState?.Invoke();
        _needTimerPatience = false;
        _allLevelPatienceMax += MaxPassengerPatience;
        _allLevelPatienceDelivered += CurrentPassengerPatience;
        CarGameController.PlayerCar.carCheckCollision.OnCollided -= OnCollidedHandler;
    }

    private void OnCollidedHandler()
    {
        if(!_canDecreasePatience) return;
        
        CurrentPassengerPatience -= _passengerPatienceValueDecrease;
        _canDecreasePatience = false;
        StartCoroutine(WaitCooldownChangePatience());
    }

    private IEnumerator WaitCooldownChangePatience()
    {
        yield return new WaitForSeconds(cooldownChangePatience);
        _canDecreasePatience = true;
    }

    private IEnumerator TimerPatience()
    {
        Debug.Log("TimerPatience started");
        _needTimerPatience = true;
        CurrentPassengerPatience = _patienceInSeconds;
        while (CurrentPassengerPatience > 0 && _needTimerPatience)
        {
            CurrentPassengerPatience -= Time.deltaTime;

            yield return new WaitForEndOfFrame();
        }
        
        Debug.Log("TimerPatience ended");
    }
}
