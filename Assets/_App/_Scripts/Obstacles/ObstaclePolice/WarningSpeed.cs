using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarningSpeed : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(ProjectData.tagCar))
        {
            Debug.Log("Warning!!! Started speed max check area!");
            DisplaySpeedMax.Instance.ShowMaxSpeed();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag(ProjectData.tagCar))
        {
            Debug.Log("Warning!!! Ended speed max check area!");
            DisplaySpeedMax.Instance.HideMaxSpeed();
        }
    }

    private void OnDisable()
    {
        DisplaySpeedMax.Instance.HideMaxSpeed();
    }
}
