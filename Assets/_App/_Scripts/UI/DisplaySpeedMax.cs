using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class DisplaySpeedMax : MonoBehaviour
{
    [SerializeField] private Image maxSpeedImage;

    public static DisplaySpeedMax Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        maxSpeedImage.gameObject.SetActive(false);
        maxSpeedImage.transform.localScale = Vector3.zero;
    }

    public void ShowMaxSpeed()
    {
        maxSpeedImage.gameObject.SetActive(true);
        maxSpeedImage.transform.DOScale(Vector3.one, 0.5f);
    }

    public void HideMaxSpeed()
    {
        maxSpeedImage.transform.DOScale(Vector3.zero, 0.5f).onComplete += () => maxSpeedImage.gameObject.SetActive(false);
    }
}
