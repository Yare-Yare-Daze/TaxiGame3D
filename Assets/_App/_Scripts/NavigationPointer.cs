using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class NavigationPointer : MonoBehaviour
{
    [SerializeField] private float deltaYPosition;

    [Inject] private TargetManager _targetManager;
    [Inject] private GameManager _gameManager;
    
    private void OnEnable()
    {
        CarGameController.Instance.OnCarChanged += PlacePointerNewCarPosition;
        _targetManager.OnTargetsEmpty += DisablePointer;
    }
    
    private void OnDisable()
    {
        CarGameController.Instance.OnCarChanged -= PlacePointerNewCarPosition;
        _targetManager.OnTargetsEmpty -= DisablePointer;
    }

    private void Start()
    {
        PlacePointerNewCarPosition();
    }

    private void DisablePointer()
    {
        gameObject.SetActive(false);
    }

    private void PlacePointerNewCarPosition()
    {
        //Debug.Log("PlacePointerNewCarPosition invoked");
        //transform.parent = null;
        //transform.position = CarGameController.PlayerCar.transform.position;
        //transform.position += new Vector3(0f, deltaYPosition, 0f);
        //transform.parent = CarGameController.PlayerCar.transform;
        //Debug.Log($"transform.parent.name: {transform.parent.name}");
    }

    private void Update()
    {
        transform.position = CarGameController.PlayerCar.transform.position;
        transform.position += new Vector3(0f, deltaYPosition, 0f);
        if (_targetManager.CurrentActivatedTarget != null)
        {
            transform.LookAt(_targetManager.CurrentActivatedTarget, Vector3.up);
        }
    }
}
