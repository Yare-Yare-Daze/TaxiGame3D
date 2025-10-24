using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using YG;

public class GarageMobileDisplayInfo : MonoBehaviour
{
    [SerializeField] private Text displayCarNameText;
    [SerializeField] private Text costValueText;
    [SerializeField] private Transform carInfoTR;
    [SerializeField] private Transform buyChooseButtonsTR;
    [SerializeField] private Transform carMainTR;
    [SerializeField] private Transform buttonsNavigationTR;
    [SerializeField] private UIAudio buySound;

    public event Action OnCarBought;
    
    private Slider _accelerationSlider;
    private Slider _driftSlider;
    private Slider _controlSlider;
    
    private int _currentIndexCar;
    private List<Transform> _allCars = new List<Transform>();
    private Transform _currentCarTR;
    private GarageCarInfo _currentGarageCarInfo;
    private Button _buttonBuy;
    private Button _buttonChoose;

    private void Awake()
    {
         for (int i = 0; i < carMainTR.childCount; i++)
         {
             _allCars.Add(carMainTR.GetChild(i));
             _allCars[i].SetActive(false);
         }

         _buttonBuy = buyChooseButtonsTR.GetChild(0).GetComponent<Button>();
         _buttonChoose = buyChooseButtonsTR.GetChild(1).GetComponent<Button>();
         _buttonBuy.onClick.AddListener(OnClickBuy);
         _buttonChoose.onClick.AddListener(OnClickChoose);
         
         Transform tempCarInfo = carInfoTR.GetChild(1);
         _accelerationSlider = tempCarInfo.GetChild(1).GetChild(1).GetComponent<Slider>();
         _driftSlider = tempCarInfo.GetChild(2).GetChild(1).GetComponent<Slider>();
         _controlSlider = tempCarInfo.GetChild(3).GetChild(1).GetComponent<Slider>();
         
         carInfoTR.SetActive(true);
         _currentIndexCar = YandexGame.savesData.currentCarIndex;
        //_currentIndexCar = PlayerPrefs.GetInt(ProjectData.ppCurrentCarIndex);
        _currentCarTR = _allCars[_currentIndexCar];
        ActivateCurrentCar();
    }

    public void OnClickPrevious()
    {
        DeactivateCurrentCar();
        _currentIndexCar--;
    
        if (_currentIndexCar < 0) _currentIndexCar = _allCars.Count - 1;
        _currentCarTR = _allCars[_currentIndexCar];
        
        ActivateCurrentCar();
    }

    public void OnClickNext()
    {
        DeactivateCurrentCar();
        _currentIndexCar++;
        
        if (_currentIndexCar > _allCars.Count - 1) _currentIndexCar = 0;
        _currentCarTR = _allCars[_currentIndexCar];
        
        ActivateCurrentCar();
    }

    private void DeactivateCurrentCar()
    {
        if(_currentCarTR == null) return;
        
        _currentCarTR.SetActive(false);
    }

    private void ActivateCurrentCar()
    {
        if(_currentCarTR == null) return;
    
        _currentCarTR.SetActive(true);
        _currentGarageCarInfo = _currentCarTR.GetComponent<GarageCarInfo>();
        displayCarNameText.text = _currentGarageCarInfo.name;
        costValueText.text = _currentGarageCarInfo.CostValue.ToString();
        
        _accelerationSlider.value = _currentGarageCarInfo.AccelerationPoints;
        _driftSlider.value = _currentGarageCarInfo.DriftPoints;
        _controlSlider.value = _currentGarageCarInfo.ControlPoints;

        UpdateButtons(_currentGarageCarInfo);
    }

    public void UpdateButtons(GarageCarInfo garageCarInfo)
    {
        Debug.Log($"_currentGarageCarInfo.name: {_currentGarageCarInfo.name}");
        Debug.Log($"{garageCarInfo.name} is bought: {garageCarInfo.IsBought}");
        if (garageCarInfo.IsBought)
        {
            Debug.Log($"{garageCarInfo.name} is bought.");
            buyChooseButtonsTR.GetChild(0).SetActive(false);
            buyChooseButtonsTR.GetChild(1).SetActive(true);
            
            var buttonChosoe = buyChooseButtonsTR.GetChild(1);
            
            //if (_currentGarageCarInfo.CarIndex == PlayerPrefs.GetInt(ProjectData.ppCurrentCarIndex, 0))
            if (garageCarInfo.CarIndex == YandexGame.savesData.currentCarIndex)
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

    private void OnClickBuy()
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

        UpdateButtons(_currentGarageCarInfo);
    }

    private void OnClickChoose()
    {
        //PlayerPrefs.SetInt(ProjectData.ppCurrentCarIndex, _currentGarageCarInfo.CarIndex);
        //PlayerPrefs.Save();

        YandexGame.savesData.currentCarIndex = _currentGarageCarInfo.CarIndex;
        YandexGame.SaveProgress();
        
        UpdateButtons(_currentGarageCarInfo);
    }

    public void OnClickBackMenu()
    {
        SceneManager.LoadScene(ProjectData.sceneMenu);
    }
}
