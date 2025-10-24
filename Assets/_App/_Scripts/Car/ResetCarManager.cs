using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class ResetCarManager : MonoBehaviour
{
    [SerializeField] private Button resetButton;
    [SerializeField] private KeyCode keyForResetPosition = KeyCode.R;
    [SerializeField] private float cooldownTimeToReset = 1f;
    
    private bool _canToResetPosition;
    
    private void Start()
    {
        _canToResetPosition = true;
    }

    private void OnEnable()
    {
        resetButton.onClick.AddListener(ResetPosition);
    }

    private void OnDisable()
    {
        resetButton.onClick.RemoveListener(ResetPosition);
    }

    private void Update()
    {
        if (Input.GetKeyDown(keyForResetPosition))
        {
            ResetPosition();
        }
    }

    private IEnumerator WhileNotInPos()
    {
        var positionToReset = CarGameController.PlayerCar.carResetPosition.LastCollidedRoadTR.position;
        positionToReset.y += 1.5f;
        
        CarGameController.PlayerCar.transform.position = positionToReset;
        
        yield return new WaitForEndOfFrame();
        
        CarGameController.PlayerCar.gameObject.SetActive(true);

        _canToResetPosition = true;
    }

    private void ResetPosition()
    {
        if(!_canToResetPosition) return;
         
        if(!CarGameController.PlayerCar.carResetPosition.LastCollidedRoadTR) return;
        
        CarGameController.PlayerCar.StopCar();
        CarGameController.PlayerCar.gameObject.SetActive(false);
        
        _canToResetPosition = false;
        StartCoroutine(WhileNotInPos());
    }

    private IEnumerator WaitCooldown()
    {
        yield return cooldownTimeToReset;
        _canToResetPosition = true;
    }
}
