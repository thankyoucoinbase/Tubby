using System;
using UnityEngine;

namespace GrahamVR
{
	public class GrahamGoreSpineBone : MonoBehaviour
	{
		[NonSerialized]
		public GrahamVRGoreSpine spine;

		private void OnCollisionEnter(Collision c)
		{
			// Rebuilt from native code (token 0x060001C7, RVA 0x30FE06C)
			if (spine == null) return;
			spine.Hit(c);
		}
	}
}
