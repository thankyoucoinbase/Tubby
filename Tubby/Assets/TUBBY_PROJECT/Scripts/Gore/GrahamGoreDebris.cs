using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR
{
	public class GrahamGoreDebris : MonoBehaviour
	{
		public const float DefaultLife = 20f;

		public const float HalfLife = 25f;

		public const int MaxAlive = 30;

		private static readonly List<GrahamGoreDebris> alive;

		public float life;

		[NonSerialized]
		public readonly List<Mesh> owned;

		private float born;

		private float nextSplat;

		private float sinkStart;

		private GrahamVRGrabData[] grabs;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			// Rebuilt from native code (token 0x0600007F, RVA 0x2F50A18)
			var count = GrahamGoreDebris.alive.Count;
			GrahamGoreDebris.alive.Clear();
			if (count < 1) return;
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x06000080, RVA 0x2F50AB0)
			born = Time.time;
			grabs = GetComponentsInChildren<GrahamVRGrabData>();
			GrahamGoreDebris.alive.Add(this);
			var local = 0;
			var local2 = 0;
			while (!(local >= GrahamGoreDebris.alive.Count)) {
				if (local2 + GrahamGoreDebris.alive.Count <= 30) return;
				if (GrahamGoreDebris.alive[local] != null) {
					if (!(!(GrahamGoreDebris.alive[local].sinkStart < 0))) {
						if (!GrahamGoreDebris.alive[local].Held()) {
							GrahamGoreDebris.alive[local].born = Time.time - GrahamGoreDebris.alive[local].life + -1f;
						}
					}
				}
				local++;
				local2--;
			}
		}

		private bool Held()
		{
			// Rebuilt from native code (token 0x06000081, RVA 0x2F50DB8)
			bool flag;
			var grahamVRGrabDataArray = grabs;
			if (!(grahamVRGrabDataArray == null || grahamVRGrabDataArray.Length < 1)) {
				var local = 0;
				var num = grahamVRGrabDataArray.Length & 0xFFFFFFFF;
				while (true) {
					var grahamVRGrabData = grahamVRGrabDataArray[local];
					if (grahamVRGrabData == null || !grahamVRGrabData.IsHeld) {
						if (local + 1 < (int)grahamVRGrabDataArray.Length) {
							local++;
							num = grahamVRGrabDataArray.Length;
							continue;
						}
						break;
					}
					flag = true;
					return flag;
				}
			}
			flag = false;
			return flag;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000082, RVA 0x2F50E80)
			if (Time.time - born <= life) return;
			if (!(!(sinkStart < 0))) {
				if (!Held()) {
					sinkStart = Time.time;
					var componentsInChildren = GetComponentsInChildren<UnityEngine.Joint>();
					if (!(componentsInChildren.Length < 1)) {
						var local = 0;
						var num = componentsInChildren.Length & 0xFFFFFFFF;
						while (true) {
							UnityEngine.Object.Destroy(componentsInChildren[local]);
							if (local + 1 < (int)componentsInChildren.Length) {
								local = local + 1; num = componentsInChildren.Length;
								continue;
							}
							break;
						}
					}
					var componentsInChildren2 = GetComponentsInChildren<Rigidbody>();
					foreach (var rigidbody in componentsInChildren2) {
						rigidbody.isKinematic = true;
						rigidbody.detectCollisions = false;
					}
					var componentsInChildren3 = GetComponentsInChildren<Collider>();
					for (int local3 = 0; local3 < componentsInChildren3.Length; local3++) {
						componentsInChildren3[local3].enabled = false;
					}
					var componentsInChildren4 = GetComponentsInChildren<GrahamVRGrabData>();
					if (!(componentsInChildren4.Length < 1)) {
						var local4 = 0;
						do {
							componentsInChildren4[(int)local4].canGrab = false;
							local4++;
						} while (System.Math.Max(componentsInChildren4.Length, 0) != local4);
					}
				} else {
					born = Time.time - life + 3f;
					return;
				}
			}
			var transform = this.transform;
			var position = transform.position;
			var deltaTime = Time.deltaTime;
			transform.position = new Vector3(position.x + Vector3.down.x * (deltaTime * 0.32f), position.y + Vector3.down.y * (deltaTime * 0.32f), position.z + Vector3.down.z * (deltaTime * 0.32f));
			if (Time.time - sinkStart >= 2.5f) {
				Destroy(this.gameObject); return;
			}
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000083, RVA 0x2F5120C)
			GrahamGoreDebris.alive.Remove(this);
			foreach (var current in owned) {
				if (current == null) {
					continue;
				}
				UnityEngine.Object.Destroy(current);
			}
		}

		private void OnCollisionEnter(Collision c)
		{
			// Rebuilt from native code (token 0x06000084, RVA 0x2F513E0)
			if (Time.time < nextSplat) return;
			var relativeVelocity = c.relativeVelocity;
			if (Mathf.Sqrt(relativeVelocity.z * relativeVelocity.z + (relativeVelocity.x * relativeVelocity.x + relativeVelocity.y * relativeVelocity.y)) < 1.4f) return;
			nextSplat = Time.time + 0.25f;
			var a = GrahamVRGoreFX.A;
			if (a == null) return;
			GrahamVRGoreFX.Sound(a.splat, this.transform.position, 0.45f, 0.08f, 14f);
			if (!(c.rigidbody == null)) {
				if (!c.rigidbody.isKinematic) return;
			}
			if (c.contactCount < 1) return;
			var contact = c.GetContact(0);
			var point = contact.point;
			contact = c.GetContact(0);
			GrahamVRGoreFX.Decal(point, contact.normal, UnityEngine.Random.Range(0.04f, 0.1f), false, -c.relativeVelocity);
		}

		public GrahamGoreDebris()
		{
			// Rebuilt from native code (token 0x06000085, RVA 0x2F51714)
			life = 20f;
			owned = new List<UnityEngine.Mesh>();
			sinkStart = -1f;
		}

		static GrahamGoreDebris()
		{
			// Rebuilt from native code (token 0x06000086, RVA 0x2F517AC)
			GrahamGoreDebris.alive = new List<GrahamGoreDebris>();
		}
	}
}
