using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MusicPanelDisplay : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button resetButton;
    
    private void OnEnable()
    {
        StartCoroutine(WaitFrame());
    }

    private IEnumerator WaitFrame()
    {
        yield return new WaitForEndOfFrame();

        MusicManager.Instance.OnPausedMusic += OnPausedHandler;
        MusicManager.Instance.OnResumeMusic += OnResumeHandler;
        //MusicManager.Instance.OnMusicStarted += OnResumeHandler;
        
        playButton.onClick.AddListener(MusicManager.Instance.ResumeMusic);
        pauseButton.onClick.AddListener(MusicManager.Instance.PauseMusic);
        nextButton.onClick.AddListener(MusicManager.Instance.NextMusic);
        resetButton.onClick.AddListener(MusicManager.Instance.ReturnMusic);
        
        if (PlayerPrefs.GetString(ProjectData.ppMusicPaused) == "yes")
        {
            OnPausedHandler();
        }
        else
        {
            OnResumeHandler();
        }
    }

    private void OnDisable()
    {
        MusicManager.Instance.OnPausedMusic -= OnPausedHandler;
        MusicManager.Instance.OnResumeMusic -= OnResumeHandler;
        //MusicManager.Instance.OnMusicStarted -= OnResumeHandler;
        
        playButton.onClick.RemoveListener(MusicManager.Instance.ResumeMusic);
        pauseButton.onClick.RemoveListener(MusicManager.Instance.PauseMusic);
        nextButton.onClick.RemoveListener(MusicManager.Instance.NextMusic);
        resetButton.onClick.RemoveListener(MusicManager.Instance.ReturnMusic);
    }

    private void OnPausedHandler()
    {
        playButton.SetActive(true);
        pauseButton.SetActive(false);
    }

    private void OnResumeHandler()
    {
        playButton.SetActive(false);
        pauseButton.SetActive(true);
    }
}
