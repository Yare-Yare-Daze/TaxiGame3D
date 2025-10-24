using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using YG;

public class GarageWatchAdRewrd : MonoBehaviour
{
    [SerializeField] private int moneyCountForWatchAd;
    
    // Подписываемся на событие открытия рекламы в OnEnable
    private void OnEnable() => YandexGame.RewardVideoEvent += Rewarded;

    // Отписываемся от события открытия рекламы в OnDisable
    private void OnDisable() => YandexGame.RewardVideoEvent -= Rewarded;

    // Подписанный метод получения награды
    private void Rewarded(int id)
    {
        if (id == 1)
        {
            AddMoney();
        }
    }

    private void AddMoney()
    {
        MoneyManager.Instance.Money += moneyCountForWatchAd;
    }
    
    public void OpenRewardAd(int id)
    {
        YandexGame.RewVideoShow(id);
    }
}
