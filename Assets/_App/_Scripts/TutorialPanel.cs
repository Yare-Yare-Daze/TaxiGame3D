using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using YG;

public class TutorialPanel : MonoBehaviour
{
    [SerializeField] private Transform tutorialPanelTR;
    [SerializeField] private Transform mainPagesTR;
    [SerializeField] private Button nextPageButton;
    [SerializeField] private Button endTutorialButton;

    private List<Transform> _allPagesTRs;
    private int _currentPageIndex;
    
    private void Start()
    {
        _allPagesTRs = new List<Transform>();

        for (int i = 0; i < mainPagesTR.childCount; i++)
        {
            _allPagesTRs.Add(mainPagesTR.GetChild(i));
            _allPagesTRs[i].SetActive(false);
        }
        
        if (!PlayerPrefs.HasKey(ProjectData.ppIsFirstTime))
        {
            StartTutorial();
        }
    }

    [ContextMenu("Tutorial start")]
    private void StartTutorial()
    {
        Time.timeScale = 0.0f;
        tutorialPanelTR.SetActive(true);
            
        nextPageButton.onClick.AddListener(OnClickNextPage);
        endTutorialButton.onClick.AddListener(OnClickEndTutorial);
            
        nextPageButton.SetActive(true);
        endTutorialButton.SetActive(false);

        _currentPageIndex = 0;
        _allPagesTRs[_currentPageIndex].SetActive(true);
    }

    private void OnClickNextPage()
    {
        _currentPageIndex++;
        if (_currentPageIndex >= _allPagesTRs.Count - 1)
        {
            endTutorialButton.SetActive(true);
            nextPageButton.SetActive(false);
        }

        _allPagesTRs[_currentPageIndex - 1].SetActive(false);
        _allPagesTRs[_currentPageIndex].SetActive(true);
    }

    private void OnClickEndTutorial()
    {
        PlayerPrefs.SetString(ProjectData.ppIsFirstTime, "no");
        Time.timeScale = 1.0f;
        tutorialPanelTR.SetActive(false);
    }
    
}
