using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoneyTrigger : MonoBehaviour
{
    [SerializeField] private int countMoney = 100;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(ProjectData.tagCar))
        {
            MoneyManager.Instance.Money += countMoney;
            gameObject.SetActive(false);
            MoneySound.Instance.PlayMoneySound();
        }
    }
}
