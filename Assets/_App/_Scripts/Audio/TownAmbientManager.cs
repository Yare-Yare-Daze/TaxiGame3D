using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class TownAmbientManager : MonoBehaviour
{
    private List<AudioSource> _allAmbients;
    private int _currentAudioIndex;

    private void Awake()
    {
        _allAmbients = new List<AudioSource>();

        for (int i = 0; i < transform.childCount; i++)
        {
            _allAmbients.Add(transform.GetChild(i).GetComponent<AudioSource>());
        }

        _currentAudioIndex = Random.Range(0, _allAmbients.Count);
        StartCoroutine(StartPlayAudio(_allAmbients[_currentAudioIndex]));
    }

    private IEnumerator StartPlayAudio(AudioSource audioSource)
    {
        Debug.Log("StartPlayAudio in ambient");
        audioSource.Play();
        while (audioSource.isPlaying)
        {
            yield return null;
        }

        _currentAudioIndex++;
        if (_currentAudioIndex > _allAmbients.Count - 1)
        {
            _currentAudioIndex = 0;
        }

        //StartCoroutine(StartPlayAudio(_allAmbients[_currentAudioIndex]));
    }
}
