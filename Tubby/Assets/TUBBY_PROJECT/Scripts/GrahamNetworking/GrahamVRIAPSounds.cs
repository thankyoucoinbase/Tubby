using System;
using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRIAPSounds : MonoBehaviour
	{
		public AudioSource Press;

		public AudioSource Denied;

		public AudioSource Purchased;

		public AudioSource Failed;

		public AudioSource RollTick;

		public AudioSource Prize;

		public static GrahamVRIAPSounds Instance { get; private set; }

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600091C, RVA 0x2FA3C50)
			GrahamVRIAPSounds.Instance = this;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x0600091D, RVA 0x2FA3CA8)
			if (GrahamVRIAPSounds.Instance != this) return;
			GrahamVRIAPSounds.Instance = null;
		}

		public static void Play(Func<GrahamVRIAPSounds, AudioSource> which, Vector3 at)
		{
			// Rebuilt from native code (token 0x0600091E, RVA 0x2F98AD0)
			var instance = GrahamVRIAPSounds.Instance;
			if (instance == null) return;
			var invokeResult = which.Invoke(instance);
			if (invokeResult == null) return;
			if (invokeResult.clip != null) {
				instance.transform.position = at;
				invokeResult.PlayOneShot(invokeResult.clip);
			}
		}
	}
}
