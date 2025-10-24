using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YG;

[RequireComponent(typeof(Button))]
public class ButtonLanguage : MonoBehaviour
{
    [SerializeField] private string languageString;

    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(OnClickLanguage);
    }

    private void OnClickLanguage()
    {
        Language.SwitchLanguage(languageString);
        PlayerPrefs.SetString(ProjectData.ppLanguageStr, languageString);
        PlayerPrefs.Save();
    }
}
