using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

/// <summary>
/// For user multiplatform control.
/// </summary>
[RequireComponent (typeof (CarController))]
public class UserControl :MonoBehaviour
{
	[Inject] private GameManager _gameManager;
	
	private bool _needInput = true;
	private bool _gameEndedContinue = false;
	private CarController _controlledCar;

	public float Horizontal { get; private set; }
	public float Vertical { get; private set; }
	public bool Brake { get; private set; }

	public static MobileControlUI CurrentUIControl { get; set; }

	private void OnEnable()
	{
		_gameManager.OnGameStarted.AddListener(NeedInput);
		_gameManager.OnGameResultsStarted.AddListener(NoNeedInput);
		_gameManager.OnGameResultsEnded.AddListener(NeedInput);
		_gameManager.OnGameEnded.AddListener(NoNeedInput);
		_gameManager.OnGameEndedContinue.AddListener(GameEndedContinue);
	}

	private void OnDisable()
	{
		_gameManager.OnGameStarted.RemoveListener(NeedInput);
		_gameManager.OnGameResultsStarted.RemoveListener(NoNeedInput);
		_gameManager.OnGameResultsEnded.RemoveListener(NeedInput);
		_gameManager.OnGameEnded.RemoveListener(NoNeedInput);
		_gameManager.OnGameEndedContinue.RemoveListener(GameEndedContinue);
	}

	private void GameEndedContinue()
	{
		_gameEndedContinue = true;
	}

	private void NoNeedInput()
	{
		_needInput = false;
	}

	private void NeedInput()
	{
		Debug.Log("NEED INPUT");
		_needInput = true;
	}

	private void Awake ()
	{
		_controlledCar = GetComponent<CarController> ();
		CurrentUIControl = FindObjectOfType<MobileControlUI> ();
	}

	void Update ()
	{
		if(!_needInput && !_gameEndedContinue) return;
		
		if (CurrentUIControl != null && CurrentUIControl.ControlInUse)
		{
			//Mobile control.
			Horizontal = CurrentUIControl.GetHorizontalAxis;
			Vertical = CurrentUIControl.GetVerticalAxis;
		}
		else
		{
			//Standart input control (Keyboard or gamepad).
			Horizontal = Input.GetAxis ("Horizontal");
			Vertical = Input.GetAxis ("Vertical");
			Brake = Input.GetButton ("Jump");
		}

		//Apply control for controlled car.
		_controlledCar.UpdateControls (Horizontal, Vertical, Brake);
	}
}
