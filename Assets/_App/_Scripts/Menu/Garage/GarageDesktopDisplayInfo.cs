using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class GarageDesktopDisplayInfo : MonoBehaviour
{
    [SerializeField] private GarageCharacterRayShooter garageCharacterRayShooter;
    [SerializeField] private Text displayCarNameText;
    [SerializeField] private Text costValueText;
    [SerializeField] private Transform carInfoTR;
    [SerializeField] private Transform buyChooseButtonsTR;
    [SerializeField] private UIAudio buySound;

    public event Action OnCarBought; 
    
    private GarageCarInfo _currentGarageCarInfo;
    private bool _canBuy;

    private Slider _accelerationSlider;
    private Slider _driftSlider;
    private Slider _controlSlider;
    
    private void Awake()
    {
        carInfoTR.SetActive(false);

        Transform tempCarInfo = carInfoTR.GetChild(1);
        _accelerationSlider = tempCarInfo.GetChild(1).GetChild(1).GetComponent<Slider>();
        _driftSlider = tempCarInfo.GetChild(2).GetChild(1).GetComponent<Slider>();
        _controlSlider = tempCarInfo.GetChild(3).GetChild(1).GetComponent<Slider>();
    }

    private void OnEnable()
    {
        garageCharacterRayShooter.OnNeedShowCarInfo += ShowCarInfo;
        garageCharacterRayShooter.OnNoNeedShowCarInfo += StopShowCarInfo;
    }

    private void OnDisable()
    {
        garageCharacterRayShooter.OnNeedShowCarInfo -= ShowCarInfo;
        garageCharacterRayShooter.OnNoNeedShowCarInfo -= StopShowCarInfo;
    }

    private void ShowCarInfo(GarageCarInfo garageCarInfo)
    {
        //Debug.Log($"ShowCarInfo - garageCarInfo.IsBought: {garageCarInfo.IsBought}");
        carInfoTR.SetActive(true);
        displayCarNameText.text = garageCarInfo.name;
        costValueText.text = garageCarInfo.CostValue.ToString();
        _currentGarageCarInfo = garageCarInfo;
        _canBuy = true;

        _accelerationSlider.value = garageCarInfo.AccelerationPoints;
        _driftSlider.value = garageCarInfo.DriftPoints;
        _controlSlider.value = garageCarInfo.ControlPoints;
        
        UpdateButtons(_currentGarageCarInfo);
    }
    
    public void UpdateButtons(GarageCarInfo garageCarInfo)
    {
        _currentGarageCarInfo = garageCarInfo;
        
        //Debug.Log($"UpdateButtons - garageCarInfo.IsBought: {garageCarInfo.IsBought}");
        if(YandexGame.savesData.boughtCars[garageCarInfo.CarIndex])
        //if(PlayerPrefs.GetString($"Car_{garageCarInfo.CarIndex}") == "yes")
        //if (_currentGarageCarInfo.IsBought)
        {
            buyChooseButtonsTR.GetChild(0).SetActive(false);
            buyChooseButtonsTR.GetChild(1).SetActive(true);
            
            var buttonChosoe = buyChooseButtonsTR.GetChild(1);
            
            //if (_currentGarageCarInfo.CarIndex == PlayerPrefs.GetInt(ProjectData.ppCurrentCarIndex, 0))
            if (_currentGarageCarInfo.CarIndex == YandexGame.savesData.currentCarIndex)
            {
                buttonChosoe.GetChild(0).SetActive(false);
                buttonChosoe.GetChild(1).SetActive(true);
            }
            else
            {
                buttonChosoe.GetChild(0).SetActive(true);
                buttonChosoe.GetChild(1).SetActive(false);
            }
        }
        else
        {
            buyChooseButtonsTR.GetChild(0).SetActive(true);
            buyChooseButtonsTR.GetChild(1).SetActive(false);
        }
    }

    private void StopShowCarInfo()
    {
        carInfoTR.SetActive(false);
        _canBuy = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) && _canBuy)
        {
            //Debug.Log($"Update - _currentGarageCarInfo.IsBought: {_currentGarageCarInfo.IsBought}");
            if(YandexGame.savesData.boughtCars[_currentGarageCarInfo.CarIndex])
            //if(PlayerPrefs.GetString($"Car_{_currentGarageCarInfo.CarIndex}") == "yes")
            //if (_currentGarageCarInfo.IsBought)
            {
                //PlayerPrefs.SetInt(ProjectData.ppCurrentCarIndex, _currentGarageCarInfo.CarIndex);
                //PlayerPrefs.Save();

                YandexGame.savesData.currentCarIndex = _currentGarageCarInfo.CarIndex;
                YandexGame.SaveProgress();
            }
            else
            {
                if (MoneyManager.Instance.Money >= _currentGarageCarInfo.CostValue)
                {
                    
                    buySound.NeedPlaySound();
                    MoneyManager.Instance.Money -= _currentGarageCarInfo.CostValue;
                    YandexGame.savesData.boughtCars[_currentGarageCarInfo.CarIndex] = true;
                    //PlayerPrefs.SetString($"Car_{_currentGarageCarInfo.CarIndex}", "yes");
                    _currentGarageCarInfo.IsBought = true;
                    OnCarBought?.Invoke();
                }
            }
            
            UpdateButtons(_currentGarageCarInfo);
        }
    }

    // public void OnClickBackMenu()
    // {
    //     SceneManager.LoadScene(ProjectData.sceneMenu);
    // }
}
