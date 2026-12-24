using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.SlotRacer
{
	[ExecuteInEditMode]
	public class SlotRacerSplashScreen : MonoBehaviour
	{
		private string PunCockpit_scene;

		public Text WarningText;

		public GameObject SplashScreen;

		private void Start()
		{
			// Rebuilt from native code (token 0x0600021C, RVA 0x577A078)
			if (!UnityEngine.Application.isPlaying) return;
			Object.Destroy(SplashScreen);
			Destroy(this);
		}

		public void Update()
		{
			// Rebuilt from native code (token 0x0600021D, RVA 0x577A11C)

		}

		public SlotRacerSplashScreen()
		{
			// Rebuilt from native code (token 0x0600021E, RVA 0x577A120)
			PunCockpit_scene = "PunCockpit-Scene";
		}
	}
}
