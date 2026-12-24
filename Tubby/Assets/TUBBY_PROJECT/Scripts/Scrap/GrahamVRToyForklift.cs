using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR.Scrap
{
	[RequireComponent(typeof(GrahamVRNetGrabbable))]
	public class GrahamVRToyForklift : MonoBehaviourPun
	{
		public string vehiclePrefab;

		public Vector3 vehicleSize;

		public float settleTime;

		public AudioSource audioSource;

		public AudioClip popClip;

		public AudioClip blockedClip;

		private GrahamVRNetGrabbable grab;

		private Rigidbody body;

		private Collider[] own;

		private bool armed;

		private bool done;

		private float restSince;

		private float shake;

		private Transform model;

		private Quaternion baseRot;

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600070F, RVA 0x2F710B8)
			grab = GetComponent<GrahamVRNetGrabbable>();
			body = GetComponent<Rigidbody>();
			own = GetComponentsInChildren<Collider>();
			Transform child;
			if (this.transform.childCount < 1) {
				child = null;
			} else {
				child = this.transform.GetChild(0);
			}
			model = child;
			var grahamVRNetGrabbable = grab;
			grahamVRNetGrabbable.Released += () => {
				armed = true;
				restSince = -1f;
			};
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000710, RVA 0x2F71228)
			if ((bool)model)
			{
				shake = Mathf.MoveTowards(shake, 0f, Time.deltaTime * 2f);
				model.localRotation = baseRot * Quaternion.Euler(0f, shake * (Mathf.Sin(Time.time * 50f) * 12f), 0f);
			}
			if (done || !armed || grab.HeldByMe || !grab.InControl)
			{
				return;
			}
			if (body.linearVelocity.sqrMagnitude >= 0.06f || !Grounded(out RaycastHit ground))
			{
				restSince = -1f;
				return;
			}
			if (restSince < 0f)
			{
				restSince = Time.time;
			}
			if (Time.time - restSince > settleTime)
			{
				Deploy(ground);
			}
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x06000711, RVA 0x2F71F2C)
			if (!(bool)model) return;
			baseRot = model.localRotation;
		}

		private bool Grounded(out RaycastHit ground)
		{
			// Rebuilt from native code (token 0x06000712, RVA 0x2F71488)
			ground = default;
			RaycastHit[] hits = Physics.RaycastAll(transform.position + Vector3.up * 0.2f, Vector3.down, 0.6f, -1, QueryTriggerInteraction.Ignore);
			float best = float.MaxValue;
			foreach (RaycastHit hit in hits)
			{
				if (Array.IndexOf(own, hit.collider) < 0 && hit.normal.y >= 0.7f && hit.distance < best)
				{
					best = hit.distance;
					ground = hit;
				}
			}
			return best < float.MaxValue;
		}

		private void Deploy(RaycastHit ground)
		{
			// Rebuilt from native code (token 0x06000713, RVA 0x2F716FC)
			float z;
			float x;
			float y;
			var forward = this.transform.forward;
			var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
			if (local < Mathf.Epsilon) {
				z = forward.z;
				x = forward.x;
				y = forward.y;
			} else {
				z = forward.z - Vector3.up.z * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
				x = forward.x - Vector3.up.x * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
				y = forward.y - Vector3.up.y * (forward.z * Vector3.up.z + (forward.x * Vector3.up.x + forward.y * Vector3.up.y)) / local;
			}
			float num;
			float num2;
			float num3;
			if (!(x * x + y * y + z * z < 0.01f)) {
				num = z;
				num2 = x;
				num3 = y;
			} else {
				var up = this.transform.up;
				var local2 = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
				if (local2 < Mathf.Epsilon) {
					num = up.z;
					num2 = up.x;
					num3 = up.y;
				} else {
					num = up.z - Vector3.up.z * (up.z * Vector3.up.z + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / local2;
					num2 = up.x - Vector3.up.x * (up.z * Vector3.up.z + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / local2;
					num3 = up.y - Vector3.up.y * (up.z * Vector3.up.z + (up.x * Vector3.up.x + up.y * Vector3.up.y)) / local2;
				}
			}
			float num4;
			float num5;
			float num6;
			if (!(num2 * num2 + num3 * num3 + num * num < 0.01f)) {
				num4 = num;
				num5 = num2;
				num6 = num3;
			} else {
				num4 = Vector3.forward.z;
				num5 = Vector3.forward.x;
				num6 = Vector3.forward.y;
			}
			float z_2;
			float x_2;
			float y_2;
			if (!(Mathf.Sqrt(num4 * num4 + (num5 * num5 + num6 * num6)) > 1e-05f)) {
				z_2 = Vector3.zero.z;
				x_2 = Vector3.zero.x;
				y_2 = Vector3.zero.y;
			} else {
				z_2 = num4 / Mathf.Sqrt(num4 * num4 + (num5 * num5 + num6 * num6));
				x_2 = num5 / Mathf.Sqrt(num4 * num4 + (num5 * num5 + num6 * num6));
				y_2 = num6 / Mathf.Sqrt(num4 * num4 + (num5 * num5 + num6 * num6));
			}
			var quaternion = Quaternion.LookRotation(new Vector3(x_2, y_2, z_2), Vector3.up);
			var point = ground.point;
			var local3 = point.x + Vector3.up.x * 0.05f;
			var local4 = point.y + Vector3.up.y * 0.05f;
			var local5 = point.z + Vector3.up.z * 0.05f;
			var colliderArray = Physics.OverlapBox(new Vector3(local3 + Vector3.up.x * (0.5f * vehicleSize.y + 0.2f), local4 + Vector3.up.y * (0.5f * vehicleSize.y + 0.2f), local5 + Vector3.up.z * (0.5f * vehicleSize.y + 0.2f)), new Vector3(vehicleSize.x * 0.45f, vehicleSize.y * 0.45f, vehicleSize.z * 0.45f), quaternion, -1, QueryTriggerInteraction.Ignore);
			if (!(colliderArray.Length < 1)) {
				var local6 = 0;
				var num7 = colliderArray.Length & 0xFFFFFFFF;
				while (true) {
					if ((System.Array.IndexOf<Collider>(own, colliderArray[local6]) & (1L << 31)) != 0) {
						armed = false;
						shake = 1f;
						if (!(bool)audioSource) return;
						if (!(bool)blockedClip) return;
						audioSource.PlayOneShot(blockedClip);
						return;
					}
					if (local6 + 1 < (int)colliderArray.Length) {
						local6++;
						num7 = colliderArray.Length;
						continue;
					}
					break;
				}
			}
			done = true;
			var gameObject = UnityEngine.Resources.Load<GameObject>(vehiclePrefab);
			if (!(bool)gameObject) {
				var text = "[Toy Forklift] No Resources prefab " + vehiclePrefab;
				UnityEngine.Debug.LogWarning(text);
				return;
			}
			if (!grab.Networked) {
				Instantiate(gameObject, new Vector3(local3, local4, local5), quaternion);
				RPC_Pop();
				Destroy(this.gameObject);
				return;
			}
			PhotonNetwork.Instantiate(vehiclePrefab, new Vector3(local3, local4, local5), quaternion, (byte)0, null);
			this.photonView.RPC("RPC_Pop", RpcTarget.All, System.Array.Empty<object>());
			StartCoroutine(DestroySoon());
		}

		[PunRPC]
		private void RPC_Pop()
		{
			// Rebuilt from native code (token 0x06000714, RVA 0x2F72018)
			if ((bool)popClip) {
				AudioSource.PlayClipAtPoint(popClip, this.transform.position, 1f);
			}
			var componentsInChildren = GetComponentsInChildren<Renderer>();
			for (int local = 0; local < componentsInChildren.Length; local++) {
				componentsInChildren[local].enabled = false;
			}
			var componentsInChildren2 = GetComponentsInChildren<Collider>();
			for (int local2 = 0; local2 < componentsInChildren2.Length; local2++) {
				componentsInChildren2[local2].enabled = false;
			}
		}

		private IEnumerator DestroySoon()
		{
			// Rebuilt from native code (token 0x06000715, RVA 0x2F71FAC)
			// Iterator rebuilt from _DestroySoon_d__21.MoveNext.
			yield return new WaitForSeconds(0.4f);
			if (!(!((bool)this) || !this.photonView.IsMine)) {
				PhotonNetwork.Destroy(this.gameObject);
			}
		}

		public GrahamVRToyForklift()
		{
			// Rebuilt from native code (token 0x06000716, RVA 0x2F721B0)
			vehiclePrefab = "Vehicles/Forklift";
			restSince = -1f;
			vehicleSize = new Vector3(1.4f, 2.4f, 3.9f); settleTime = 0.4f;
			baseRot = Quaternion.identity;
		}
	}
}
