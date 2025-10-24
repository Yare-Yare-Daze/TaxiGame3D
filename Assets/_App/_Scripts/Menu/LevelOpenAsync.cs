using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelOpenAsync : MonoBehaviour
{
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Slider loadingSlider;
    
    public static LevelOpenAsync Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        loadingPanel.SetActive(false);
    }

    public void StartLoadingScene(string sceneTownStr)
    {
        loadingPanel.SetActive(true);
        StartCoroutine(LoadSceneAsync(sceneTownStr));
    }
    
    private IEnumerator LoadSceneAsync(string sceneName)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress);
            loadingSlider.value = progress;
            yield return null;
        }
    }
}
