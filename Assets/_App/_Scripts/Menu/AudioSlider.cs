using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YG;

[RequireComponent(typeof(Slider))]
public class AudioSlider : MonoBehaviour
{
    [SerializeField] private EAudioType audioType;
    
    private Slider _audioSlider;

    private void Awake()
    {
        _audioSlider = GetComponent<Slider>();
        switch (audioType)
        {
            case EAudioType.Sound:
                _audioSlider.value = YandexGame.savesData.soundValue;
                AudioManager.Instance.SoundVolume = _audioSlider.value;
                break;
            case EAudioType.Music:
                _audioSlider.value = YandexGame.savesData.musicValue;
                AudioManager.Instance.MusicVolume = _audioSlider.value;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
        
    }

    private void OnEnable()
    {
        _audioSlider.onValueChanged.AddListener(ChangeAudioValue);
    }

    private void OnDisable()
    {
        _audioSlider.onValueChanged.RemoveListener(ChangeAudioValue);
        YandexGame.SaveProgress();
    }

    private void ChangeAudioValue(float newValue)
    {
        switch (audioType)
        {
            case EAudioType.Sound:
                AudioManager.Instance.SoundVolume = newValue;
                YandexGame.savesData.soundValue = AudioManager.Instance.SoundVolume;
                break;
            case EAudioType.Music:
                AudioManager.Instance.MusicVolume = newValue;
                YandexGame.savesData.musicValue = AudioManager.Instance.MusicVolume;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}
