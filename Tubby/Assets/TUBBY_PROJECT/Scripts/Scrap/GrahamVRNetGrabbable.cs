using System;
using System.Runtime.CompilerServices;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR.Scrap
{
	[RequireComponent(typeof(Rigidbody))]
	public class GrahamVRNetGrabbable : MonoBehaviourPun
	{
		private GrahamVRGrabData[] grabs;

		private Rigidbody body;

		public bool HeldByMe { get; private set; }

		public bool EverHeldByMe { get; private set; }

		public bool Networked
		{
			get
			{
				// Rebuilt from native code (token 0x060006A6, RVA 0x2F6B2CC)
				bool flag;
				if (PhotonNetwork.InRoom) {
					if (this.photonView != null) {
						flag = this.photonView.ViewID != 0;
						return flag;
					}
				}
				flag = false;
				return flag;
			}
		}

		public bool InControl
		{
			get
			{
				// Rebuilt from native code (token 0x060006A7, RVA 0x2F6B39C)
				bool flag;
				if (!this.Networked) {
					flag = true;
				} else {
					flag = this.photonView.IsMine;
				}
				return flag;
			}
		}

		public event Action Grabbed;

		public event Action Released;

		private void Awake()
		{
			// Rebuilt from native code (token 0x060006A8, RVA 0x2F6B3DC)
			grabs = GetComponentsInChildren<GrahamVRGrabData>(true);
			body = GetComponent<Rigidbody>();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060006A9, RVA 0x2F6B470)
			var grahamVRGrabDataArray = grabs;
			if (!(grahamVRGrabDataArray.Length < 1)) {
				var local = 0;
				var num = grahamVRGrabDataArray.Length & 0xFFFFFFFF;
				while (true) {
					var grahamVRGrabData = grahamVRGrabDataArray[local];
					if (!(bool)grahamVRGrabData || !grahamVRGrabData.IsHeld) {
						if (local + 1 < (int)grahamVRGrabDataArray.Length) {
							local++;
							num = grahamVRGrabDataArray.Length;
							continue;
						}
						break;
					}
					if (!HeldByMe) {
						EverHeldByMe = true;
						Grabbed?.Invoke();
					}
					HeldByMe = true;
					if (!this.Networked) return;
					if (!this.photonView.IsMine) {
						this.photonView.RequestOwnership();
						return;
					}
					return;
				}
			}
			if (!(!HeldByMe || (object)Released == null)) {
				Released.Invoke();
			}
			HeldByMe = false;
			if (!this.Networked) return;
			body.isKinematic = !this.photonView.IsMine;
		}
	}
}
