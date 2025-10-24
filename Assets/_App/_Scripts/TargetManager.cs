using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

public class TargetManager : MonoBehaviour
{
    [Inject] private GameManager _gameManager;
    [Inject] private CarTaxiManager _carTaxiManager;
    
    private GameObject _NPC;
    private Transform _currentActivatedTarget;
    private List<Transform> _allTargets;
    private int _allTargetsCount;
    private int _currentTargetIndex;
    private int _countCompletedTargets;

    public event Action<int> OnCurrentCompletedTargetChanged;
    public event Action OnTargetsEmpty;

    public Transform CurrentActivatedTarget => _currentActivatedTarget;

    public int AllTargetsCount => _allTargetsCount;

    public int CurrentCompletedTarget
    {
        get { return _countCompletedTargets; }
        private set
        {
            _countCompletedTargets = Mathf.Clamp(value, 0, _allTargetsCount);
            OnCurrentCompletedTargetChanged?.Invoke(_countCompletedTargets);
        }
    }
    
    private void OnEnable()
    {
        _gameManager.OnGameStarted.AddListener(OnGameStartedHandler);
        _carTaxiManager.OnPassengerIn += ActivateRandomTargetWithoutPassenger;
        _carTaxiManager.OnPassengerOut += ActivateRandomTargetWithPassenger;
    }

    private void OnDisable()
    {
        _gameManager.OnGameStarted.RemoveListener(OnGameStartedHandler);
        _carTaxiManager.OnPassengerIn -= ActivateRandomTargetWithoutPassenger;
        _carTaxiManager.OnPassengerOut -= ActivateRandomTargetWithPassenger;
    }

    private void OnGameStartedHandler()
    {
        _allTargets = new List<Transform>();
        int indexLevel = PlayerPrefs.GetInt(ProjectData.ppCurrentLevelIndex);
        Transform currentLevelTR = transform.GetChild(indexLevel - 1);
        Transform targetsMainTR = currentLevelTR.GetChild(1);
        
        for (int i = 0; i < targetsMainTR.childCount; i++)
        {
            _allTargets.Add(targetsMainTR.GetChild(i));
            targetsMainTR.GetChild(i).gameObject.SetActive(false);
        }

        _allTargetsCount = _allTargets.Count;
        CurrentCompletedTarget = 0;
        ActivateRandomTargetWithPassenger();
    }

    private void ActivateRandomTargetWithPassenger()
    {
        ActivateRandomTarget();
        _NPC = _currentActivatedTarget.GetChild(_currentActivatedTarget.childCount - 1).gameObject;
        _NPC.SetActive(true);
        
    }

    private void ActivateRandomTargetWithoutPassenger()
    {
        ActivateRandomTarget();
        CurrentCompletedTarget++;
        if(_NPC) _NPC.SetActive(false);
    }
    
    private void ActivateRandomTarget()
    {
        DeactivateCurrentTarget();

        if (_allTargets.Count <= 0)
        {
            Debug.Log("Targets empty");
            OnTargetsEmpty?.Invoke();
            return;
        }
        
        _currentTargetIndex = Random.Range(0, _allTargets.Count);
        
        _currentActivatedTarget = _allTargets[_currentTargetIndex];
        _currentActivatedTarget.gameObject.SetActive(true);
        
        _allTargets.RemoveAt(_currentTargetIndex);
    }

    private void DeactivateCurrentTarget()
    {
        if(_currentActivatedTarget == null) return;
        
        _currentActivatedTarget.gameObject.SetActive(false);
    }
}
