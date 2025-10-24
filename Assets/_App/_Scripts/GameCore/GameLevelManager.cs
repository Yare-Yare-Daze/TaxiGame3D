using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using YG;

public class GameLevelManager : MonoBehaviour
{
    private void Awake()
    {
        int levelIndex = PlayerPrefs.GetInt(ProjectData.ppCurrentLevelIndex);
        transform.GetChild(levelIndex - 1).SetActive(true);
    }
}
