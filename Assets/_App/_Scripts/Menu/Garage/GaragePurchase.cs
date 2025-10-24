using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using YG;
using Random = UnityEngine.Random;

public class GaragePurchase : MonoBehaviour
{
    [SerializeField] private Transform successPurchasedPanel;
    [SerializeField] private Transform failedPurchasedPanel;
    [SerializeField] private Transform mainCarsTR;
    [SerializeField] private Image imageDisplayCar;
    [SerializeField] private Transform purchasedCarInfo;
    [SerializeField] private UIAudio purchasedCarSound;
    [SerializeField] private UIAudio buyCarSound;
    [SerializeField] private PaymentsCatalogYG catalogYg;
    [SerializeField] private GarageDesktopDisplayInfo garageDesktopDisplayInfo;
    [SerializeField] private GarageMobileDisplayInfo garageMobileDisplayInfo;

    private List<GarageCarInfo> _allNotPurchasedCarInfos = new List<GarageCarInfo>();
    private int _currentCarIndex;
    private Text _carNameText;
    private Slider _carInfoAccelerationSlider;
    private Slider _carInfoDriftSlider;
    private Slider _carInfoControlSlider;

    private void Awake()
    {
        successPurchasedPanel.SetActive(false);
        failedPurchasedPanel.SetActive(false);

        _carNameText = purchasedCarInfo.GetChild(0).GetChild(0).GetComponent<Text>();
        var carInfoCharacteristicTR = purchasedCarInfo.GetChild(1);
        _carInfoAccelerationSlider = carInfoCharacteristicTR.GetChild(1).GetChild(1).GetComponent<Slider>();
        _carInfoDriftSlider = carInfoCharacteristicTR.GetChild(2).GetChild(1).GetComponent<Slider>();
        _carInfoControlSlider = carInfoCharacteristicTR.GetChild(3).GetChild(1).GetComponent<Slider>();

        UpdateAllNotPurchasedCars();
        
        CheckIsAllPurchased();
    }

    private void CheckIsAllPurchased()
    {
        if (_allNotPurchasedCarInfos.Count == 0)
        {
            Debug.Log($"_allNotPurchasedCarInfos.Count: {_allNotPurchasedCarInfos.Count}");
            
            for (int i = 0; i < catalogYg.purchases.Length; i++)
            {
                if (catalogYg.purchases[i].data.id == "car")
                {
                    Destroy(catalogYg.purchases[i].gameObject);
                }
            }
        }
    }

    private void UpdateAllNotPurchasedCars()
    {
        Debug.Log($"UpdateAllNotPurchasedCars invoked");
        Debug.Log($"Before clear _allNotPurchasedCarInfos.Count: {_allNotPurchasedCarInfos.Count}");
        _allNotPurchasedCarInfos.Clear();
        
        for (int i = 0; i < mainCarsTR.childCount; i++)
        {
            if (!YandexGame.savesData.boughtCars[i])
            {
                _allNotPurchasedCarInfos.Add(mainCarsTR.GetChild(i).GetComponent<GarageCarInfo>());
            }
            // if (PlayerPrefs.GetString($"Car_{i}") != "yes")
            // {
            //     _allNotPurchasedCarInfos.Add(mainCarsTR.GetChild(i).GetComponent<GarageCarInfo>());
            // }
        }
        
        Debug.Log($"After clear _allNotPurchasedCarInfos.Count: {_allNotPurchasedCarInfos.Count}");
    }

    private void OnEnable()
    {
        garageDesktopDisplayInfo.OnCarBought += UpdateAllNotPurchasedCars;
        garageMobileDisplayInfo.OnCarBought += UpdateAllNotPurchasedCars;
        YandexGame.PurchaseSuccessEvent += OnPurchasedSuccess;
        YandexGame.PurchaseFailedEvent += OnPurchaseFailed;
    }

    private void OnDisable()
    {
        garageDesktopDisplayInfo.OnCarBought -= UpdateAllNotPurchasedCars;
        garageMobileDisplayInfo.OnCarBought -= UpdateAllNotPurchasedCars;
        YandexGame.PurchaseSuccessEvent -= OnPurchasedSuccess;
        YandexGame.PurchaseFailedEvent -= OnPurchaseFailed;
    }

    private void OnPurchasedSuccess(string id)
    {
        if (id == "car")
        {
            purchasedCarSound.NeedPlaySound();
            buyCarSound.NeedPlaySound();
            
            successPurchasedPanel.SetActive(true);
            
            _currentCarIndex = Random.Range(0, _allNotPurchasedCarInfos.Count);
            GarageCarInfo currentCarInfo = _allNotPurchasedCarInfos[_currentCarIndex];
            
            imageDisplayCar.sprite = currentCarInfo.SpriteImageCar;
            _carNameText.text = currentCarInfo.name;
            _carInfoAccelerationSlider.value = currentCarInfo.AccelerationPoints;
            _carInfoDriftSlider.value = currentCarInfo.DriftPoints;
            _carInfoControlSlider.value = currentCarInfo.ControlPoints;
            currentCarInfo.IsBought = true;

            YandexGame.savesData.boughtCars[currentCarInfo.CarIndex] = true;
            YandexGame.SaveProgress();
            
            //PlayerPrefs.SetString($"Car_{currentCarInfo.CarIndex}", "yes");
            //PlayerPrefs.Save();

            _allNotPurchasedCarInfos.RemoveAt(_currentCarIndex);
            if(YandexGame.EnvironmentData.isDesktop) garageDesktopDisplayInfo.UpdateButtons(currentCarInfo);
            else garageMobileDisplayInfo.UpdateButtons(currentCarInfo);
            
            CheckIsAllPurchased();
        }
    }
    
    private void OnPurchaseFailed(string id)
    {
        failedPurchasedPanel.SetActive(true);
    }

    public void OnClickExitFromPurchasedPanel()
    {
        successPurchasedPanel.SetActive(false);
        failedPurchasedPanel.SetActive(false);
    }
}
