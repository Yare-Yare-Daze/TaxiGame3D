using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using YG;

public enum EAudioType
{
    Sound,
    Music
}

public class AudioManager : MonoBehaviour
{
    private float _musicVolume;
    private float _soundsVolume;
    
    public static AudioManager Instance { get; private set; }

    public event Action<float> OnMusicVolumeChanged;
    public event Action<float> OnSoundsVolumeChanged; 

    public float MusicVolume
    {
        get { return _musicVolume; }
        set
        {
            _musicVolume = Mathf.Clamp(value, 0f, 1f);
            OnMusicVolumeChanged?.Invoke(_musicVolume);
            YandexGame.savesData.musicValue = _musicVolume;
        }
    }

    public float SoundVolume
    {
        get { return _soundsVolume; }
        set
        {
            _soundsVolume = Mathf.Clamp(value, 0f, 1f);
            OnSoundsVolumeChanged?.Invoke(_soundsVolume);
            YandexGame.savesData.soundValue = _soundsVolume;
        }
    }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);

        MusicVolume = YandexGame.savesData.musicValue;
        SoundVolume = YandexGame.savesData.soundValue;
    }

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        YandexGame.SaveProgress();
    }
}
