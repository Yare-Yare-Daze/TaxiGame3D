using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class DisplayPassengerState : MonoBehaviour
{
    [SerializeField] private float timeAnimationDisplay;
    [SerializeField] private GameObject displayGO;
    [SerializeField] private Slider displaySlider;
    //[SerializeField] private CarPassengerState carPassengerState;

    [Inject] private CarPassengerState _carPassengerState;

    private RectTransform _displayRectTR;
    private Vector2 _showPosition;
    private Vector2 _hidePosition;
    
    private void Awake()
    {
        displayGO.SetActive(false);
        _displayRectTR = displayGO.GetComponent<RectTransform>();
        _showPosition = _displayRectTR.anchoredPosition;
        _displayRectTR.anchoredPosition = new Vector2(_displayRectTR.anchoredPosition.x, -_displayRectTR.anchoredPosition.y);
        _hidePosition = _displayRectTR.anchoredPosition;
        
    }

    private void OnEnable()
    {
        _carPassengerState.OnPassengerPatienceChanged += OnChangedValueHandler;
        _carPassengerState.OnNeedDisplayPassengerState += ActivateDisplay;
        _carPassengerState.OnNoNeedDisplayPassengerState += DeactivateDisplay;
    }

    private void OnDisable()
    {
        _carPassengerState.OnPassengerPatienceChanged -= OnChangedValueHandler;
        _carPassengerState.OnNeedDisplayPassengerState -= ActivateDisplay;
        _carPassengerState.OnNoNeedDisplayPassengerState -= DeactivateDisplay;
    }

    private void ActivateDisplay()
    {
        displayGO.SetActive(true);
        displayGO.GetComponent<RectTransform>().DOAnchorPosY(_showPosition.y, timeAnimationDisplay);
    }

    private void DeactivateDisplay()
    {
        displayGO.GetComponent<RectTransform>().DOAnchorPosY(_hidePosition.y, timeAnimationDisplay)
            .OnComplete(() => displayGO.SetActive(false));
    }

    private void OnChangedValueHandler(float newValue)
    {
        displaySlider.value = newValue / _carPassengerState.MaxPassengerPatience;
    }
}
