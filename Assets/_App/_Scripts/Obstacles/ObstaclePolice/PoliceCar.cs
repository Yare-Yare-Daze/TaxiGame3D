using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoliceCar : MonoBehaviour
{
    [SerializeField] private GameObject triggerSpeedGO;
    [SerializeField] private GameObject triggerWarningGO;
    [SerializeField] private GameObject smokeBrokenGO;

    private bool _alreadyTurnedOff;
    
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag(ProjectData.tagCar) && !_alreadyTurnedOff)
        {
            _alreadyTurnedOff = true;
            smokeBrokenGO.SetActive(true);
            triggerWarningGO.SetActive(false);
            triggerSpeedGO.SetActive(false);
        }
    }
}
