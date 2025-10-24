using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using YG;

[RequireComponent(typeof(Button))]
public class LevelSelectButton : MonoBehaviour
{
    [SerializeField] [Range(1, 3)] private int levelIndex;
    [SerializeField] [Range(1, 3)] private int townIndex;

    private Button _button;
    private Text _levelIndexText;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _levelIndexText = transform.GetChild(1).GetComponent<Text>();
        _button.onClick.AddListener(OnClickOpenLevel);
        _levelIndexText.text = levelIndex.ToString();
        
        if (levelIndex > 1 || townIndex > 1)
        {
            if (YandexGame.savesData.openedTownLevel[townIndex - 1, levelIndex - 1])
            //if (PlayerPrefs.GetString($"Opened_Town_{townIndex}_Level_{levelIndex}") == "yes")
            {
                _button.interactable = true;
            }
            else
            {
                _button.interactable = false;
            }
        }
        else
        {
            _button.interactable = true;
        }
    }

    private void OnClickOpenLevel()
    {
        PlayerPrefs.SetInt(ProjectData.ppCurrentTownIndex, townIndex);
        PlayerPrefs.SetInt(ProjectData.ppCurrentLevelIndex, levelIndex);
        PlayerPrefs.Save();
        
        LevelOpenAsync.Instance.StartLoadingScene($"Town_{townIndex}");
    }
}
