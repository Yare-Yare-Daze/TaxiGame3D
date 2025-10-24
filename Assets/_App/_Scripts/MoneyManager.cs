using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using YG;
using Zenject;

public class MoneyManager : MonoBehaviour
{
    //[Inject] private GameManager _gameManager;
    
    private int _money;

    public static MoneyManager Instance { get; private set; }

    public event Action<int> OnMoneyChanged; 

    public int Money
    {
        get { return _money; }
        set
        {
            _money = Mathf.Clamp(value, 0, int.MaxValue);
            OnMoneyChanged?.Invoke(_money);
            //PlayerPrefs.SetInt(ProjectData.ppMoney, _money);
            YandexGame.savesData.moneyValue = _money;
        }
    }

    private void Awake()
    {
        if(Instance == null) Instance = this;
    }

    private void Start()
    {
        StartCoroutine(WaitAndInitMoney());
    }

    private IEnumerator WaitAndInitMoney()
    {
        yield return new WaitForEndOfFrame();
        OnGameStartedHandler();
    }

    // private void OnEnable()
    // {
    //     _gameManager.OnGameStarted.AddListener(OnGameStartedHandler);
    // }
    //
    // private void OnDisable()
    // {
    //     _gameManager.OnGameStarted.RemoveListener(OnGameStartedHandler);
    // }

    private void OnGameStartedHandler()
    {
        //Money = PlayerPrefs.GetInt(ProjectData.ppMoney, 0);
        Money = YandexGame.savesData.moneyValue;
    }

    // public void IncreaseMoney(int increaseValue)
    // {
    //     Money += increaseValue;
    // }
    //
    // public void DecreaseMoney(int deacreaseValue)
    // {
    //     
    // }
}
