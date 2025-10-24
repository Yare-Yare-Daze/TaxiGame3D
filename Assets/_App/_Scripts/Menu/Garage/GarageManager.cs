using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using YG;

public class GarageManager : MonoBehaviour
{
    [SerializeField] private Transform desktopUI;
    [SerializeField] private Transform mobileUI;
    [SerializeField] private Transform characterControllerTR;
    [SerializeField] private Transform carsForDesktop;
    [SerializeField] private Transform carsForMobile;
    
    private void Awake()
    {
        if (YandexGame.EnvironmentData.isDesktop)
        {
            Debug.Log($"Is desktop");
            characterControllerTR.SetActive(true);
            carsForDesktop.SetActive(true);
            carsForMobile.SetActive(false);
            desktopUI.SetActive(true);
        }

        if (YandexGame.EnvironmentData.isMobile)
        {
            Debug.Log($"Is mobile");
            carsForDesktop.SetActive(false);
            carsForMobile.SetActive(true);
            mobileUI.SetActive(true);
        }
    }

    public void OnClickReturn()
    {
        SceneManager.LoadScene(ProjectData.sceneMenu);
    }
}
