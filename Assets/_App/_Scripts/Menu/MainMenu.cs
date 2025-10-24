using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using YG;

public class MainMenu : MonoBehaviour
{
    private void Awake()
    {
        if (!PlayerPrefs.HasKey(ProjectData.ppLanguageStr))
        {
            switch (YandexGame.EnvironmentData.domain)
            {
                case "ru":
                    Language.SwitchLanguage("Russian");
                    break;
                case "en":
                    Language.SwitchLanguage("English");
                    break;
                case "tr":
                    Language.SwitchLanguage("Turkish");
                    break;
            }
        }
        else
        {
            Language.SwitchLanguage(PlayerPrefs.GetString(ProjectData.ppLanguageStr));
        }
        
        Debug.Log(YandexGame.EnvironmentData.language);
    }

    private void Start()
    {
        YandexGame.FullscreenShow();
    }

    public void OnClickGarage()
    {
        SceneManager.LoadScene(ProjectData.sceneGarage);
    }
}
