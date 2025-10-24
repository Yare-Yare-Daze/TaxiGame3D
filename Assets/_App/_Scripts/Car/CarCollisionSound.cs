using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarCollisionSound : MonoBehaviour
{
    [SerializeField] private UIAudio collisionSound;
    
    private void Start()
    {
        CarGameController.PlayerCar.carCheckCollision.OnCollided += OnCollidedHandler;
    }

    private void OnDisable()
    {
        CarGameController.PlayerCar.carCheckCollision.OnCollided -= OnCollidedHandler;
    }

    private void OnCollidedHandler()
    {
        collisionSound.NeedPlaySound();
    }
}
