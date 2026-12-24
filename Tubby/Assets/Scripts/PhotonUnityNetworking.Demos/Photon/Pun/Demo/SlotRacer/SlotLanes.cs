using Photon.Pun.Demo.SlotRacer.Utils;
using UnityEngine;

namespace Photon.Pun.Demo.SlotRacer
{
	public class SlotLanes : MonoBehaviour
	{
		public static SlotLanes Instance;

		public SplinePosition[] GridPositions;

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600021A, RVA 0x577A018)
			SlotLanes.Instance = this;
		}
	}
}
