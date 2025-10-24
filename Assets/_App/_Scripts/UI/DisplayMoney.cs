using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(Text))]
public class DisplayMoney : MonoBehaviour
{
    //[Inject] private MoneyManager _moneyManager;
    
    private Text _displayText;

    private void Awake()
    {
        _displayText = GetComponent<Text>();
    }

    private void Start()
    {
        MoneyManager.Instance.OnMoneyChanged += OnMoneyChangedHandler;
    }

    // private void OnEnable()
    // {
    //     _moneyManager.OnMoneyChanged += OnMoneyChangedHandler;
    // }
    //
    // private void OnDisable()
    // {
    //     _moneyManager.OnMoneyChanged -= OnMoneyChangedHandler;
    // }

    private void OnMoneyChangedHandler(int newValue)
    {
        _displayText.text = newValue.ToString();
    }
}
