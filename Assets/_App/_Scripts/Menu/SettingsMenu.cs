using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class SettingsMenu : MonoBehaviour
{
    //[SerializeField] private Slider soundSlider;

    private void Awake()
    {
        //soundSlider.value = YandexGame.savesData.audioValue;
    }

    private void OnEnable()
    {
        //soundSlider.onValueChanged.AddListener(ChangeAudioValue);
    }

    private void OnDisable()
    {
        //soundSlider.onValueChanged.RemoveListener(ChangeAudioValue);
        //YandexGame.SaveProgress();
    }
    

    public void OnClickLanguageButton(string languageStr)
    {
        YandexGame.savesData.languageStr = languageStr;
    }
}
