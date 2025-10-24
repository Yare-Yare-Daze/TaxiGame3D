using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class DisplayPassengerDelivered : MonoBehaviour
{
    [SerializeField] private RectTransform rewardPanel;
    [SerializeField] private Animator rewardPanelAnimator;
    [SerializeField] private string indexAnimationToPlay;
    [SerializeField] private float timeWaitAfterAppear = 2;
    [SerializeField] private Text fixRewardText;
    [SerializeField] private Text tipRewardText;
    [SerializeField] private Text rewardText;
    [SerializeField] private Button buttonContinue;

    [Inject] private GameManager _gameManager;
    [Inject] private CarTaxiManager _carTaxiManager;
    [Inject] private RewardManager _rewardManager;

    private int _currentIndexAnimation;

    private void OnEnable()
    {
        _gameManager.OnGameStarted.AddListener(OnGameStartedHandler);
        _carTaxiManager.OnPassengerOut += AppearPanel;
        _rewardManager.OnRewardMoneyChanged += OnRewardMoneyChangedHandler;
        _rewardManager.OnFixRewardChanged += OnFixRewardChanged;
        _rewardManager.OnExtraRewardForPatienceChanged += OnExtraRewardForPatienceChangedHandler;
    }

    private void OnDisable()
    {
        _gameManager.OnGameStarted.RemoveListener(OnGameStartedHandler);
        _carTaxiManager.OnPassengerOut -= AppearPanel;
        _rewardManager.OnRewardMoneyChanged -= OnRewardMoneyChangedHandler;
        _rewardManager.OnFixRewardChanged -= OnFixRewardChanged;
        _rewardManager.OnExtraRewardForPatienceChanged -= OnExtraRewardForPatienceChangedHandler;
    }

    private void OnGameStartedHandler()
    {
        rewardPanel.SetActive(false);
    }

    private void OnRewardMoneyChangedHandler(int newValue)
    {
        rewardText.text = newValue.ToString();
    }
    
    private void OnFixRewardChanged(int newValue)
    {
        fixRewardText.text = newValue.ToString();
    }
    
    private void OnExtraRewardForPatienceChangedHandler(int newValue)
    {
        tipRewardText.text = newValue.ToString();
    }

    [ContextMenu("Appear")]
    private void AppearPanel()
    {
        rewardPanel.SetActive(true);
        //_currentIndexAnimation = 0;
        rewardPanelAnimator.Play("RewardAppear");
        
        //StartCoroutine(WaitCurrentAnimationEnd());
        StartCoroutine(WaitAfterAppear());
        _gameManager.UpdateCurrentState(EGameState.GameResultsStarted);
    }

    private IEnumerator WaitCurrentAnimationEnd()
    {
        while (AnimatorIsPlaying(rewardPanelAnimator))
        {
            yield return null;
        }

        rewardPanelAnimator.Play("SumReward");

        //OnAnimationEndHandler();
    }
    
    private bool AnimatorIsPlaying(Animator animator){
        return animator.GetCurrentAnimatorStateInfo(0).length >
               animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
    }

    private void OnAnimationEndHandler()
    {
        if (_currentIndexAnimation == 0)
        {
            StartCoroutine(WaitAfterAppear());
        }

        if (_currentIndexAnimation == 2)
        {
            _currentIndexAnimation = 3;
            // rewardPanel.SetActive(false);
        }
    }

    private IEnumerator WaitAfterAppear()
    {
        buttonContinue.interactable = false;
        yield return new WaitForSeconds(timeWaitAfterAppear);
        
        rewardPanelAnimator.Play("SumReward");
        buttonContinue.interactable = true;
        // _currentIndexAnimation = 1;
        // rewardPanelAnimator.SetInteger(indexAnimationToPlay, _currentIndexAnimation);
    }

    public void OnClickContinue()
    {
        rewardPanelAnimator.Play("RewardDisappear");
        _gameManager.UpdateCurrentState(EGameState.GameResultsEnded);
        //_currentIndexAnimation = 2;
        //rewardPanelAnimator.SetInteger(indexAnimationToPlay, _currentIndexAnimation);

        //StartCoroutine(WaitCurrentAnimationEnd());
    }
}
