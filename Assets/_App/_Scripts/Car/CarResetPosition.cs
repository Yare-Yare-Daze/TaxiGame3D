using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarResetPosition : MonoBehaviour
{
    private Transform _lastCollidedRoadTR;

    public Transform LastCollidedRoadTR => _lastCollidedRoadTR;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Road"))
        {
            _lastCollidedRoadTR = other.transform;
        }
    }
}
