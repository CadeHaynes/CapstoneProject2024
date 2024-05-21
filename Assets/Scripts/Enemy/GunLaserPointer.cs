using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Environment
{
	public class GunLaserPointer : Laser
	{
		public new void Awake()
		{
			_setParameters("LaserTurret", new Vector2(0.0f, 0.0f), LayerMask.GetMask("Player", "Hookable", "Interactable"));
			base.Awake();
		}

		public void Update()
		{
			if (_on)
			{
				_updateLaserLine();
			}
		}

		public void TurnOn()
		{
			_startLaser();
		}

		public void TurnOff()
		{
			_stopLaser();
		}
	}
}