using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarCheckCollision : MonoBehaviour
{
    public event Action OnCollided;
    public event Action OnEnterTriggerTarget = () => Debug.Log("OnEnterTriggerTarget invoked");
    public event Action OnExitTriggerTarget = () => Debug.Log("OnExitTriggerTarget invoked");

    private bool _isAlreadyTriggered;
    private int _collidedCount;

    public int CollidedCount => _collidedCount;
    
    private void OnCollisionEnter(Collision other)
    {
        OnCollided?.Invoke();
        _collidedCount++;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(ProjectData.tagTarget))
        {
            OnEnterTriggerTarget?.Invoke();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        // if (other.gameObject.CompareTag(ProjectData.tagTarget))
        // {
        //     if (CarGameController.PlayerCar.SpeedInHour < 5 && !_isAlreadyTriggered)
        //     {
        //         _isAlreadyTriggered = true;
        //         OnEnterTriggerTarget?.Invoke();
        //     }
        // }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag(ProjectData.tagTarget))
        {
            OnExitTriggerTarget?.Invoke();
            //if (_isAlreadyTriggered) _isAlreadyTriggered = false;
        }
    }
}
