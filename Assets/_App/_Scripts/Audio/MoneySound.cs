using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MoneySound : MonoBehaviour
{
    public static MoneySound Instance { get; private set; }
    
    private UIAudio moneySound;

    private void Awake()
    {
        if(Instance != null) return;
        
        Instance = this;
        moneySound = GetComponent<UIAudio>();
    }

    public void PlayMoneySound()
    {
        moneySound.NeedPlaySound();
    }
}
