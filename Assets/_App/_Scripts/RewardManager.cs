using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class RewardManager : MonoBehaviour
{
    [Inject] private CarTaxiManager _carTaxiManager;
    [Inject] private CarPassengerState _carPassengerState;
    [Inject] private MoneyManager _moneyManager;
    
    private int _rewardMoneyValue;
    private int _fixReward;
    private int _extraRewardForPatience;

    public event Action<int> OnRewardMoneyChanged;
    public event Action<int> OnFixRewardChanged;
    public event Action<int> OnExtraRewardForPatienceChanged; 

    public int FixReward
    {
        get
        {
            return _fixReward;
        }
        private set
        {
            _fixReward = Mathf.Clamp(value, 0, int.MaxValue);
            OnFixRewardChanged?.Invoke(_fixReward);
        }
    }

    public int ExtraRewardForPatience
    {
        get
        {
            return _extraRewardForPatience;
        }
        private set
        {
            _extraRewardForPatience = Mathf.Clamp(value, 0, int.MaxValue);
            OnExtraRewardForPatienceChanged?.Invoke(_extraRewardForPatience);
        }
    }

    public int RewardMoneyValue
    {
        get { return _rewardMoneyValue; }
        private set
        {
            _rewardMoneyValue = Mathf.Clamp(value, 0, int.MaxValue);
            OnRewardMoneyChanged?.Invoke(_rewardMoneyValue);
        }
    }

    private void OnEnable()
    {
        //_carTaxiManager.OnPassengerIn += CalculateReward;
        _carTaxiManager.OnPassengerOut += CalculateReward;
    }

    private void OnDisable()
    {
        //_carTaxiManager.OnPassengerIn -= CalculateReward;
        _carTaxiManager.OnPassengerOut -= CalculateReward;
    }

    private void CalculateReward()
    {
        FixReward = 100 + (int)_carPassengerState.MaxPassengerPatience;
        ExtraRewardForPatience = (int)_carPassengerState.CurrentPassengerPatience;
        RewardMoneyValue = FixReward + ExtraRewardForPatience;

        _moneyManager.Money += RewardMoneyValue;
    }
}
