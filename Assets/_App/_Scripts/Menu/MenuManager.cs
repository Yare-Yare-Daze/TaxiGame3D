using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EMenuType
{
    MainMenu = 0,
    Settings,
    LevelSelect,
    Achievements,
    Leaderboards
}

public class MenuManager : MonoBehaviour
{
    private GameObject _currentMenu;
    private List<GameObject> _allMenus = new List<GameObject>();

    public static MenuManager Instance { get; private set; }
    
    private void Awake()
    {
        if (Instance == null) Instance = this;
        
        for (int i = 1; i < transform.childCount; i++)
        {
            _allMenus.Add(transform.GetChild(i).gameObject);
        }

        ActivateMenu(EMenuType.MainMenu);
    }

    public void ActivateMenu(EMenuType menuType)
    {
        DeactivateCurrentMenu();
        
        var indexMenuType = (int)menuType;

        _currentMenu = _allMenus[indexMenuType];
        _currentMenu.SetActive(true);
    }

    private void DeactivateCurrentMenu()
    {
        if(_currentMenu == null) return;
        
        _currentMenu.SetActive(false);
    }
}
