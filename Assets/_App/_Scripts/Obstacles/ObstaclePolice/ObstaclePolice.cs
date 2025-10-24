using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ObstaclePolice : MonoBehaviour
{
    [SerializeField] private float maxSpeedInHour;
    [SerializeField] private float checkSpeedTimeInterval;

    private bool _needCheckSpeed;

    [Inject] private CarPassengerState _carPassengerState;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(ProjectData.tagCar))
        {
            _needCheckSpeed = true;
            StartCoroutine(CheckingSpeedWithInterval());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag(ProjectData.tagCar))
        {
            _needCheckSpeed = false;
        }
    }

    private IEnumerator CheckingSpeedWithInterval()
    {
        while (_needCheckSpeed)
        {
            CheckSpeed();
            yield return new WaitForSeconds(checkSpeedTimeInterval);
        }
    }

    private void CheckSpeed()
    {
        if (CarGameController.PlayerCar.SpeedInHour > maxSpeedInHour && _carPassengerState.NeedTimerPatience)
        {
            _carPassengerState.CurrentPassengerPatience -= 1.5f;
        }
    }
}
