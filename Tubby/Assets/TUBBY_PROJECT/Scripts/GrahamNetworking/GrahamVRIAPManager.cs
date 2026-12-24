using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRIAPManager : MonoBehaviour
	{
		[Serializable]
		public class RestorableItem
		{
			public string metaSku;

			public string playFabItemId;
		}

		[Header("Restore On Login (checked on PlayFab's server)")]
		public List<RestorableItem> restorableItems;

		private bool isRestoring;

		public void RestoreEntitlements()
		{
			// Rebuilt from native code (token 0x06000916, RVA 0x2FA399C)
			if (!isRestoring) {
				isRestoring = true;
				GrahamVRPlayFab.SyncMetaPurchases(ok => {
					isRestoring = false;
					var text = "[Graham IAP] Restore " + (ok ? "done" : "couldn't reach Meta/PlayFab, will retry next login");
					Debug.Log(text);
				});
			}
		}

		public GrahamVRIAPManager()
		{
			// Rebuilt from native code (token 0x06000917, RVA 0x2FA3A54)
			restorableItems = new List<RestorableItem>();
		}
	}
}
