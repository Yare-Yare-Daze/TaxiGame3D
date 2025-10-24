using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ActivateMenuTypeButton : MonoBehaviour
{
    [SerializeField] private EMenuType menuTypeToOpen;

    private Button _button;

    private void Start()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(OnClickActiveMenuTypeHandler);
    }

    private void OnClickActiveMenuTypeHandler()
    {
        MenuManager.Instance.ActivateMenu(menuTypeToOpen);
    }
}
