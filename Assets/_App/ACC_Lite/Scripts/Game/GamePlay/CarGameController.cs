using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using YG;
using Zenject;

/// <summary>
/// Base class game controller.
/// </summary>
public class CarGameController : MonoBehaviour
{
	//[SerializeField] KeyCode NextCarKey = KeyCode.N;
	[SerializeField] UnityEngine.UI.Button NextCarButton;
	[SerializeField] private Transform carsMainTR;

	[Inject] private CarTaxiManager _carTaxiManager;
	
	public static CarGameController Instance;
	public static CarController PlayerCar { get { return Instance.m_PlayerCar; } }
	public static bool RaceIsStarted { get { return true; } }
	public static bool RaceIsEnded { get { return false; } }

	public event Action OnCarChanged;

	CarController m_PlayerCar;
	List<CarController> Cars = new List<CarController>();
	int CurrentCarIndex = 0;

	protected virtual void Awake ()
	{
		Instance = this;

		//Find all cars in current game.
		for (int i = 0; i < carsMainTR.childCount; i++)
		{
			Cars.Add(carsMainTR.GetChild(i).GetComponent<CarController>());
			Cars[i].SetActive(false);
		}

		CurrentCarIndex = YandexGame.savesData.currentCarIndex;
		//CurrentCarIndex = PlayerPrefs.GetInt(ProjectData.ppCurrentCarIndex, 1);
		Cars[CurrentCarIndex].SetActive(true);
		//Cars.AddRange (GameObject.FindObjectsOfType<CarController> ());
		//Cars = Cars.OrderBy (c => c.name).ToList();

		foreach (var car in Cars)
		{
			var userControl = car.GetComponent<UserControl>();
			var audioListener = car.GetComponent<AudioListener>();

			if (userControl == null)
			{
				userControl = car.gameObject.AddComponent<UserControl> ();
			}

			if (audioListener == null)
			{
				audioListener = car.gameObject.AddComponent<AudioListener> ();
			}

			userControl.enabled = false;
			audioListener.enabled = false;
		}

		m_PlayerCar = Cars[CurrentCarIndex];
		m_PlayerCar.GetComponent<UserControl> ().enabled = true;
		m_PlayerCar.GetComponent<AudioListener> ().enabled = true;
	}
	
	

	void Update () 
	{ 
		// if (Input.GetKeyDown (NextCarKey))
		// {
		// 	NextCar ();
		// }
	}

	private void NextCar ()
	{
		if(_carTaxiManager.HasPassenger) return;
		
		m_PlayerCar.GetComponent<UserControl> ().enabled = false;
		m_PlayerCar.GetComponent<AudioListener> ().enabled = false;

		Cars[CurrentCarIndex].SetActive(false);
		CurrentCarIndex = MathExtentions.LoopClamp (CurrentCarIndex + 1, 0, Cars.Count);
		Cars[CurrentCarIndex].SetActive(true);

		m_PlayerCar = Cars[CurrentCarIndex];
		m_PlayerCar.GetComponent<UserControl> ().enabled = true;
		m_PlayerCar.GetComponent<AudioListener> ().enabled = true;
		
		OnCarChanged?.Invoke();
	}

	// public void UpdateCar()
	// {
	// 	m_PlayerCar.GetComponent<UserControl> ().enabled = false;
	// 	m_PlayerCar.GetComponent<AudioListener> ().enabled = false;
	// 	
	// 	CurrentCarIndex = MathExtentions.LoopClamp (CurrentCarIndex + 1, 0, Cars.Count);
	//
	// 	m_PlayerCar = Cars[CurrentCarIndex];
	// 	m_PlayerCar.GetComponent<UserControl> ().enabled = true;
	// 	m_PlayerCar.GetComponent<AudioListener> ().enabled = true;
	// }
}
