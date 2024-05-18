using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace PlayerHealth
{
	[CustomEditor(typeof(LaserTurret))]
	public class LaserTurretEditor : Editor
	{
		LaserTurret _laserTurret;

		public void OnEnable()
		{
			_laserTurret = (LaserTurret)target;
			_laserTurret.Awake();
		}

		public void OnSceneGUI()
		{
			_laserTurret.Update();
		}
	}
}