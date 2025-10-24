using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mobile input arrows.
/// </summary>
public class MobileControlUI : MonoBehaviour
{
	[SerializeField] CustomButton TurnLeftButton;
	[SerializeField] CustomButton TurnRigthButton;
	[SerializeField] CustomButton AccelerationButton;
	[SerializeField] CustomButton DecelerationButton;

	bool LeftPressed { get { return TurnLeftButton.ButtonIsPressed; } }
	bool RightPressed { get { return TurnRigthButton.ButtonIsPressed; } }
	bool AccelerationPressed { get { return AccelerationButton.ButtonIsPressed; } }
	bool DecelerationPressed { get { return DecelerationButton.ButtonIsPressed; } }
	public bool ControlInUse { get { return LeftPressed || RightPressed || AccelerationPressed || DecelerationPressed; } }

	public float GetHorizontalAxis
	{
		get
		{
			if (LeftPressed)
			{
				Debug.Log("LeftPressed");
				return -1;
			}
			else if (RightPressed)
			{
				Debug.Log("RightPressed");
				return 1;
			}
			return 0;
		}
	}

	public float GetVerticalAxis
	{
		get
		{
			if (AccelerationPressed)
			{
				Debug.Log("AccelerationPressed");
				return 1;
			}
			else if (DecelerationPressed)
			{
				Debug.Log("DecelerationPressed");
				return -1;
			}
			return 0;
		}
	}
}
