using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class LevelInfoPanel : MonoBehaviour
{
    [SerializeField] [Range(0, 9)] private int indexLevelInfo;
    [SerializeField] private Text timeSpentText;
    [SerializeField] private Text averagePatience;
    [SerializeField] private Text driftPoints;

    private void OnEnable()
    {
        //var levelInfo = YandexGame.savesData.levelsInfo[indexLevelInfo];
        var levelInfoTimeStr = YandexGame.savesData.levelsTimeSpentStr;
        var levelInfoAveragePatience = YandexGame.savesData.levelsAveragePatience;
        var levelInfoDriftPoints = YandexGame.savesData.levelsDriftPoints;
        
        timeSpentText.text = levelInfoTimeStr[indexLevelInfo];
        averagePatience.text = levelInfoAveragePatience[indexLevelInfo].ToString("f0");
        driftPoints.text = levelInfoDriftPoints[indexLevelInfo].ToString("f0");
    }
}
