using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Scrap
{
	[RequireComponent(typeof(Rigidbody))]
	public class GrahamVRScrap : MonoBehaviour
	{
		public enum Kind
		{
			Screw = 0,
			Bolt = 1,
			Gear = 2,
			GoldBar = 3
		}

		public Kind kind;

		public int value;

		public float respawnAfter;

		private Rigidbody body;

		private GrahamVRGrabData grab;

		private Vector3 startPos;

		private Quaternion startRot;

		private bool startKinematic;

		public bool Consumed { get; private set; }

		public bool TouchedByMe { get; private set; }

		private void Awake()
		{
			// Rebuilt from native code (token 0x060006AF, RVA 0x2F6B644)
			body = GetComponent<Rigidbody>();
			grab = GetComponent<GrahamVRGrabData>();
			startPos = this.transform.position;
			startRot = this.transform.rotation;
			startKinematic = body.isKinematic;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060006B0, RVA 0x2F6B734)
			if (Consumed) return;
			if (!(!((bool)grab) || !grab.IsHeld)) {
				TouchedByMe = true;
			}
			if (!(this.transform.position.y < -100f)) return;
			ResetToStart();
		}

		public void Recycle(GrahamVRScrapRecycler recycler)
		{
			// Rebuilt from native code (token 0x060006B1, RVA 0x2F6B944)
			if (!Consumed) {
				var flag = TouchedByMe;
				Show(false);
				if (flag) {
					GrahamVRScrapWallet.Recycle(kind, default(int), null);
				}
				recycler.PlayRecycle(this, flag);
				if (!(respawnAfter > 0)) {
					Destroy(this.gameObject, 0.2f);
					return;
				}
				StartCoroutine(Respawn());
			}
		}

		private IEnumerator Respawn()
		{
			// Rebuilt from native code (token 0x060006B2, RVA 0x2F6BF30)
			// Iterator rebuilt from _Respawn_d__20.MoveNext.
			yield return new WaitForSeconds(this.respawnAfter);
			this.ResetToStart();
			this.Show(true);
		}

		private void ResetToStart()
		{
			// Rebuilt from native code (token 0x060006B3, RVA 0x2F6B7F4)
			body.isKinematic = true;
			this.transform.SetPositionAndRotation(startPos, startRot);
			body.position = startPos;
			body.rotation = startRot;
			body.isKinematic = startKinematic;
			if (!body.isKinematic) {
				body.linearVelocity = Vector3.zero;
				body.angularVelocity = Vector3.zero;
			}
		}

		private void Show(bool on)
		{
			// Rebuilt from native code (token 0x060006B4, RVA 0x2F6BA70)
			bool num = default;
			TouchedByMe = false;
			Consumed = !on;
			if ((bool)grab) {
				grab.canGrab = on;
			}
			var componentsInChildren = GetComponentsInChildren<Collider>(true);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				componentsInChildren[local].enabled = on;
			}
			var componentsInChildren2 = GetComponentsInChildren<Renderer>(true);
			for (int local2 = 0; local2 < componentsInChildren2.Length; local2++) {
				componentsInChildren2[local2].enabled = on;
			}
			if (!on) {
				num = true;
			} else {
				num = startKinematic;
			}
			body.isKinematic = num;
		}

		public GrahamVRScrap()
		{
			// Rebuilt from native code (token 0x060006B5, RVA 0x2F6BFC4)
			value = 2; respawnAfter = 120f;
		}
	}
}
