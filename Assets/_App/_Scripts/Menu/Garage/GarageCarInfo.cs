using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using YG;

public class GarageCarInfo : MonoBehaviour
{
    [SerializeField] private int carIndex;
    [SerializeField] private int costValue;
    [SerializeField] [Range(0, 10)] private int accelerationPoints;
    [SerializeField] [Range(0, 10)] private int driftPoints;
    [SerializeField] [Range(0, 10)] private int controlPoints;
    [SerializeField] private Sprite spriteImageCar;
    
    private bool _isBought;

    public int CarIndex => carIndex;
    public int AccelerationPoints => accelerationPoints;
    public int DriftPoints => driftPoints;
    public int ControlPoints => controlPoints;
    public Sprite SpriteImageCar => spriteImageCar;

    public bool IsBought
    {
        get
        {
            Debug.Log($"Return {gameObject.name} _isBought: {_isBought}");
            return _isBought;
        }
        set
        {
            _isBought = value;
            Debug.Log($"Set {gameObject.name} _isBought: {_isBought}");
        }
    }
    public int CostValue => costValue;

    private void Awake()
    {
        if (carIndex == 0 && !YandexGame.savesData.boughtCars[carIndex])
        {
            YandexGame.savesData.boughtCars[carIndex] = true;
        }
        
        // if (carIndex == 0 && !PlayerPrefs.HasKey($"Car_{carIndex}"))
        // {
        //     PlayerPrefs.SetString($"Car_{carIndex}", "yes");
        //     PlayerPrefs.Save();
        // }

        if (YandexGame.savesData.boughtCars[carIndex])
        {
            _isBought = true;
        }
        else
        {
            _isBought = false;
        }
        
        // if (PlayerPrefs.GetString($"Car_{carIndex}") == "yes")
        // {
        //     _isBought = true;
        // }
        // else
        // {
        //     _isBought = false;
        // }
    }
}
