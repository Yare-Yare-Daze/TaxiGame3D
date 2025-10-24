using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YG;
using Random = UnityEngine.Random;

public class MusicManager : MonoBehaviour
{
    private List<AudioSource> _allMusicSources;
    private List<AudioSource> _noPlayedMusicSources;
    private bool _needPlayMusic;
    private bool _musicIsPaused;
    private int _currentMusicIndex;
    private AudioSource _currentAudioSource;
    
    public static MusicManager Instance { get; private set; }

    public event Action OnPausedMusic;
    public event Action OnResumeMusic;
    public event Action OnMusicStarted;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        _allMusicSources = new List<AudioSource>();
        _noPlayedMusicSources = new List<AudioSource>();
        
        // Application.focusChanged += b =>
        // {
        //     if (b)
        //     {
        //         Debug.Log("MM Focus is true");
        //         if(!_musicIsPaused) ResumeMusic();
        //     }
        //     else
        //     {
        //         Debug.Log("MM Focus is false");
        //         PauseMusic();
        //     }
        // };

        for (int i = 0; i < transform.childCount; i++)
        {
            _allMusicSources.Add(transform.GetChild(i).GetComponent<AudioSource>());
            transform.GetChild(i).SetActive(false);
        }
        
        UpdateNoPlayedList();
        
        PlayRandomMusic();
    }

    private void UpdateNoPlayedList()
    {
        Debug.Log("UpdateNoPlayedList invoked");
        for (int i = 0; i < _allMusicSources.Count; i++)
        {
            _noPlayedMusicSources.Add(_allMusicSources[i]);
        }
    }

    private void PlayRandomMusic()
    {
        Debug.Log("PlayRandomMusic invoked");
        if (_noPlayedMusicSources.Count == 0)
        {
            Debug.Log("_noPlayedMusicSources.Count == 0");
            UpdateNoPlayedList();
        }

        if (_currentAudioSource != null)
        {
            //Debug.Log("_currentAudioSource is not null");
            _currentAudioSource.Stop();
            //_currentAudioSource.UnPause();
            _currentAudioSource.gameObject.SetActive(false);
        }
        
        _currentMusicIndex = Random.Range(0, _noPlayedMusicSources.Count);
        //Debug.Log($"_currentMusicIndex: {_currentMusicIndex}");
        //Debug.Log($"_noPlayedMusicSources.Count: {_noPlayedMusicSources.Count}");
        _noPlayedMusicSources[_currentMusicIndex].gameObject.SetActive(true);
        StartCoroutine(StartPlayMusic(_noPlayedMusicSources[_currentMusicIndex]));
        //Debug.Log($"_currentMusicIndex after corutine: {_currentMusicIndex}");
        //Debug.Log($"_noPlayedMusicSources.Count after corutine: {_noPlayedMusicSources.Count}");
        _noPlayedMusicSources.RemoveAt(_currentMusicIndex);
    }

    private IEnumerator StartPlayMusic(AudioSource audioSource)
    {
        Debug.Log("StartPlayMusic invoked");
        
        _needPlayMusic = true;
        _currentAudioSource = audioSource;

        if (PlayerPrefs.GetString(ProjectData.ppMusicPaused) == "yes")
        {
            _needPlayMusic = false;
            yield break;
        }
        
        if (_musicIsPaused)
        {
            _currentAudioSource.UnPause();
            _musicIsPaused = false;
        }
        else
        {
            _currentAudioSource.Play();
        }
        
        //Debug.Log($"_currentAudioSource.isPlaying: {_currentAudioSource.isPlaying}");
        //Debug.Log($"_needPlayMusic: {_needPlayMusic}");
        while (_currentAudioSource.isPlaying && _needPlayMusic)
        {
            yield return null;
        }

        if (_needPlayMusic)
        {
            PlayRandomMusic();
        }
    }

    public void NextMusic()
    {
        Debug.Log("NextMusic invoked");
        PlayerPrefs.SetString(ProjectData.ppMusicPaused, "no");
        PlayerPrefs.Save();
        OnResumeMusic?.Invoke();
        PlayRandomMusic();
    }

    public void ReturnMusic()
    {
        OnResumeMusic?.Invoke();
        PlayerPrefs.SetString(ProjectData.ppMusicPaused, "no");
        PlayerPrefs.Save();
        StartCoroutine(StartPlayMusic(_currentAudioSource));
    }

    public void PauseMusic()
    {
        OnPausedMusic?.Invoke();
        PlayerPrefs.SetString(ProjectData.ppMusicPaused, "yes");
        PlayerPrefs.Save();
        _needPlayMusic = false;
        _musicIsPaused = true;
        _currentAudioSource.Pause();
    }

    public void ResumeMusic()
    {
        if(Instance == null) return;
        
        PlayerPrefs.SetString(ProjectData.ppMusicPaused, "no");
        PlayerPrefs.Save();
        
        OnResumeMusic?.Invoke();
        StartCoroutine(StartPlayMusic(_currentAudioSource));
    }

    public bool IsPlayingNow()
    {
        //if (_currentAudioSource.isPlaying) OnMusicStarted?.Invoke();
        
        return _currentAudioSource.isPlaying;
    }
}
