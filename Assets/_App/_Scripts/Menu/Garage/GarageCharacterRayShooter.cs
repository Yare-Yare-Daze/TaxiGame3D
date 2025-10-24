using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GarageCharacterRayShooter : MonoBehaviour
{
    private GarageCarInfo _lastGarageCarInfo;
    private bool _needShowCarInfo;

    public event Action<GarageCarInfo> OnNeedShowCarInfo = (garageCarInfo) => Debug.Log($"OnNeedShowCarInfo invoked with: {garageCarInfo.name}");
    public event Action OnNoNeedShowCarInfo = () => Debug.Log("OnNoNeedShowCarInfo invoked");

    public bool NeedShowCarInfo
    {
        get { return _needShowCarInfo; }
        private set
        {
            _needShowCarInfo = value;
        }
    }
    
    private void Update()
    {
        RaycastHit raycastHit;
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        
        if (Physics.Raycast(ray, out raycastHit)) {
            Transform objectHit = raycastHit.transform;

            if (objectHit.CompareTag(ProjectData.tagCar))
            {
                if (_lastGarageCarInfo == null) _lastGarageCarInfo = objectHit.GetComponent<GarageCarInfo>();
                
                Debug.Log($"Find new car from raycast: {objectHit.name}");
                _lastGarageCarInfo = objectHit.GetComponent<GarageCarInfo>();
                NeedShowCarInfo = true;
                OnNeedShowCarInfo?.Invoke(_lastGarageCarInfo);
                
                // if (_lastGarageCarInfo.name != objectHit.name)
                // {
                //     Debug.Log($"Find new car from raycast: {objectHit.name}");
                //     _lastGarageCarInfo = objectHit.GetComponent<GarageCarInfo>();
                //     NeedShowCarInfo = true;
                //     OnNeedShowCarInfo?.Invoke(_lastGarageCarInfo);
                // }
            }
            else
            {
                if (NeedShowCarInfo)
                {
                    NeedShowCarInfo = false;
                    OnNoNeedShowCarInfo?.Invoke();
                }
            }
        }
    }
}
