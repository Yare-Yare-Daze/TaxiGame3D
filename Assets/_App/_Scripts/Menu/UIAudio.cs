using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(AudioSource))]
public class UIAudio : MonoBehaviour
{
    [SerializeField] private EAudioType audioType;
    
    private AudioSource _audioSource;
    private int _counterEnable;

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        switch (audioType)
        {
            case EAudioType.Sound:
                _audioSource.volume = AudioManager.Instance.SoundVolume;
                
                if (_counterEnable <= 1)
                {
                    AudioManager.Instance.OnSoundsVolumeChanged += OnSoundsVolumeChangedHandler;
                }
                break;
            case EAudioType.Music:
                _audioSource.volume = AudioManager.Instance.MusicVolume;
                
                if (_counterEnable <= 1)
                {
                    AudioManager.Instance.OnMusicVolumeChanged += OnSoundsVolumeChangedHandler;
                }
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private void OnEnable()
    {
        _counterEnable++;
        if(_counterEnable == 1) return;

        switch (audioType)
        {
            case EAudioType.Sound:
                AudioManager.Instance.OnSoundsVolumeChanged += OnSoundsVolumeChangedHandler;
                break;
            case EAudioType.Music:
                AudioManager.Instance.OnMusicVolumeChanged += OnSoundsVolumeChangedHandler;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private void OnDisable()
    {
        switch (audioType)
        {
            case EAudioType.Sound:
                AudioManager.Instance.OnSoundsVolumeChanged -= OnSoundsVolumeChangedHandler;
                break;
            case EAudioType.Music:
                AudioManager.Instance.OnMusicVolumeChanged -= OnSoundsVolumeChangedHandler;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private void OnSoundsVolumeChangedHandler(float newValue)
    {
        _audioSource.volume = newValue;
    }

    public void NeedPlaySound()
    {
        _audioSource.pitch = Random.Range(0.9f, 1.1f);
        _audioSource.Play();
    }
}
