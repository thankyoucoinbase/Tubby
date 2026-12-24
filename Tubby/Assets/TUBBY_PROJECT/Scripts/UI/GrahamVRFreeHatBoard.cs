using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRFreeHatBoard : MonoBehaviour
	{
		private class Relay : MonoBehaviour
		{
			public GrahamVRFreeHatBoard board;

			private void OnTriggerEnter(Collider other)
			{
				// Rebuilt from native code (token 0x06000578, RVA 0x317460C)
				if (!(bool)board) return;
				if (!other.CompareTag("HandTag")) return;
				board.PressFree();
			}
		}

		public Collider freeButton;

		public Transform hatModel;

		public float spinSpeed;

		[Header("Review")]
		public string storeUrl;

		public string itemId;

		public float cooldownTime;

		public float returnDelay;

		public TMP_Text statusText;

		private const string OpenedKey = "GrahamVRFreeHatStoreOpened";

		private const string Mark = "<color=#5dff8a>[!]</color> ";

		private float nextPress;

		private Vector3 buttonRest;

		private bool waitingForReturn;

		private bool claiming;

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600056B, RVA 0x31739E4)
			if (!((bool)statusText)) {
				var transform = this.transform.Find("Board UI/Status");
				if ((bool)transform) {
					statusText = transform.GetComponent<TMP_Text>();
				}
			}
			if (!(bool)freeButton) return;
			freeButton.isTrigger = true;
			buttonRest = freeButton.transform.localPosition;
			freeButton.gameObject.AddComponent<Relay>().board = this;
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600056C, RVA 0x3173B8C)
			GrahamVR.Networking.GrahamVRPlayFab.InventoryUpdated += ShowIdle;
			ShowIdle();
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x0600056D, RVA 0x3173CEC)
			GrahamVR.Networking.GrahamVRPlayFab.InventoryUpdated -= ShowIdle;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600056E, RVA 0x3173D90)
			if (!(bool)hatModel) return;
			hatModel.Rotate(Vector3.up, spinSpeed * Time.deltaTime, UnityEngine.Space.World);
		}

		private void Status(string s)
		{
			// Rebuilt from native code (token 0x0600056F, RVA 0x3173E84)
			if (!(bool)statusText) return;
			statusText.text = "<color=#5dff8a>[!]</color> " + s;
		}

		private void ShowIdle()
		{
			// Rebuilt from native code (token 0x06000570, RVA 0x3173C38)
			if (waitingForReturn) return;
			if (!claiming) {
				Status((GrahamVR.Networking.GrahamVRPlayFab.Owns(itemId) ? "CLAIMED" : "PRESS TO CLAIM"));
			}
		}

		private void PressFree()
		{
			// Rebuilt from native code (token 0x06000571, RVA 0x3173F48)
			if (Time.unscaledTime < nextPress) return;
			nextPress = Time.unscaledTime + cooldownTime;
			GrahamVRUISound.Play(freeButton.transform.position);
			StartCoroutine(Push());
			string text;
			if (!claiming) {
				if (!GrahamVR.Networking.GrahamVRPlayFab.LoggedIn) {
					text = "NOT SIGNED IN YET";
					Status(text);
					return;
				}
				waitingForReturn = false;
				if (PlayerPrefs.GetInt("GrahamVRFreeHatStoreOpened", 0) != 1) {
					UnityEngine.Application.OpenURL(storeUrl);
					PlayerPrefs.SetInt("GrahamVRFreeHatStoreOpened", 1);
					PlayerPrefs.Save();
					waitingForReturn = true;
					text = "LEAVE A REVIEW, THEN COME BACK";
					Status(text);
					return;
				}
				Claim();
			}
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			// Rebuilt from native code (token 0x06000572, RVA 0x3174248)
			if (!hasFocus) return;
			if (!waitingForReturn) return;
			waitingForReturn = false;
			StartCoroutine(ClaimAfterDelay());
		}

		private IEnumerator ClaimAfterDelay()
		{
			// Rebuilt from native code (token 0x06000573, RVA 0x3174284)
			// Iterator rebuilt from _ClaimAfterDelay_d__22.MoveNext.
			this.claiming = true;
			this.Status("CLAIMING...");
			yield return new WaitForSecondsRealtime(this.returnDelay);
			this.Claim();
		}

		private void Claim()
		{
			// Rebuilt from native code (token 0x06000574, RVA 0x3174158)
			claiming = true;
			Status("CLAIMING...");
			GrahamVR.Networking.GrahamVRPlayFab.RunCloud("claimFreeHat", null, (ok, res) => {
				bool got = ok && res != null && res.TryGetValue("granted", out object granted) && Equals(granted, true);
				bool owned = ok && res != null && res.TryGetValue("owned", out object had) && Equals(had, true);
				if (got || owned) {
					GrahamVR.Networking.GrahamVRPlayFab.RefreshInventory(() => {
						claiming = false;
						Status("CLAIMED");
						GrahamVRPurchaseNotice.Show("FREE TUBBY HAT", got ? "You got the Tubby Hat! Thanks for the review." : "You already have the Tubby Hat. Put it on in the Wardrobe.", GrahamVRPurchaseNotice.Kind.Success);
					});
					return;
				}
				claiming = false;
				Status("FAILED, PRESS TO TRY AGAIN");
			});
		}

		private IEnumerator Push()
		{
			// Rebuilt from native code (token 0x06000575, RVA 0x31740EC)
			// Iterator rebuilt from _Push_d__24.MoveNext.
			var t = this.freeButton.transform;
			var k = 0f;
			while (true) {
				var num = Mathf.Sin(k * 3.1415927f);
				t.localPosition = new Vector3(this.buttonRest.x + Vector3.forward.x * num * 0.015f, this.buttonRest.y + Vector3.forward.y * num * 0.015f, this.buttonRest.z + Vector3.forward.z * num * 0.015f);
				yield return null;
				var deltaTime = Time.deltaTime;
				var local = k + deltaTime / 0.18f;
				k = k + deltaTime / 0.18f;
				if (!(local < 1f)) {
					t.localPosition = this.buttonRest;
					yield break;
				}
			}
		}

		public GrahamVRFreeHatBoard()
		{
			// Rebuilt from native code (token 0x06000576, RVA 0x3174340)
			spinSpeed = 35f;
			storeUrl = ""; // TODO(recon): developer id blanked
			itemId = "TubbyHat";
			cooldownTime = 3f; returnDelay = 2f;
		}
	}
}
