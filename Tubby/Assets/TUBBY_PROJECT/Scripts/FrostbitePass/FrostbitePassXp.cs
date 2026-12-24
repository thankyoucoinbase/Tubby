using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GrahamVR.Company
{
	public class FrostbitePassXp : MonoBehaviour
	{
		private const float Interval = 300f;

		private float nextCall;

		private bool calling;

		public static Dictionary<string, object> Latest { get; private set; }

		public static event Action<Dictionary<string, object>> Updated;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Boot()
		{
			// Rebuilt from native code (token 0x06001373, RVA 0x309D814)
			var gameObject = new GameObject("[Frostbite Pass XP]");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			gameObject.AddComponent<FrostbitePassXp>();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06001374, RVA 0x309D8D8)
			if (calling) return;
			if (Time.realtimeSinceStartup < nextCall) return;
			if (!GrahamVR.Networking.GrahamVRPlayFab.LoggedIn) return;
			calling = true;
			GrahamVR.Networking.GrahamVRPlayFab.RunCloud("addPassPlayXp", new Dictionary<string, object>(), (ok, res) => {
				calling = false;
				nextCall = (ok ? 300f : 60f) + Time.realtimeSinceStartup;
				if (res == null) return;
				if (!ok) return;
				var flag = res.Remove("error");
				FrostbitePassXp.Latest = res;
				FrostbitePassXp.Updated?.Invoke(res);
			});
		}

		private void OnApplicationPause(bool paused)
		{
			// Rebuilt from native code (token 0x06001375, RVA 0x309DA24)
			if (paused) return;
			var realtimeSinceStartup = Time.realtimeSinceStartup;
			nextCall = (nextCall < realtimeSinceStartup + 5f ? nextCall : realtimeSinceStartup + 5f);
		}

		public FrostbitePassXp()
		{
			// Rebuilt from native code (token 0x06001376, RVA 0x309DA60)
			nextCall = 5f;
		}
	}
}
