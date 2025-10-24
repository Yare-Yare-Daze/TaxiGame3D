using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class AchievementsMenu : MonoBehaviour
{
    [SerializeField] private Text maxDriftText;

    private void OnEnable()
    {
        maxDriftText.text = YandexGame.savesData.maxDriftPoints.ToString("f0");
    }
}
