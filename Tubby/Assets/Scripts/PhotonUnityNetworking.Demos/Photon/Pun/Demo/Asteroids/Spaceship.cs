using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Photon.Pun.Demo.Asteroids
{
	public class Spaceship : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CWaitForRespawn_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Spaceship _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CWaitForRespawn_003Ed__18(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public float RotationSpeed;

		public float MovementSpeed;

		public float MaxSpeed;

		public ParticleSystem Destruction;

		public GameObject EngineTrail;

		public GameObject BulletPrefab;

		private PhotonView photonView;

		private new Rigidbody rigidbody;

		private new Collider collider;

		private new Renderer renderer;

		private float rotation;

		private float acceleration;

		private float shootingTimer;

		private bool controllable;

		public void Awake()
		{
			// Rebuilt from native code (token 0x060002BB, RVA 0x57824B4)
			photonView = GetComponent<PhotonView>();
			rigidbody = GetComponent<Rigidbody>();
			collider = GetComponent<Collider>();
			renderer = GetComponent<Renderer>();
		}

		public void Start()
		{
			// Rebuilt from native code (token 0x060002BC, RVA 0x57825AC)
			var componentsInChildren = GetComponentsInChildren<Renderer>();
			for (int local = 0; local < componentsInChildren.Length; local++) {
				componentsInChildren[local].material.color = AsteroidsGame.GetColor(Photon.Pun.UtilityScripts.PlayerNumberingExtensions.GetPlayerNumber(photonView.Owner));
			}
		}

		public void Update()
		{
			// Rebuilt from native code (token 0x060002BD, RVA 0x5782678)
			if (!photonView.AmOwner) return;
			if (!controllable) return;
			if (photonView.CreatorActorNr != PhotonNetwork.LocalPlayer.ActorNumber) return;
			rotation = Input.GetAxis("Horizontal");
			acceleration = Input.GetAxis("Vertical");
			if (!(!Input.GetButton("Jump") || !(shootingTimer <= 0))) {
				shootingTimer = 0.2f;
				var array = new object[2];
				var photonView2 = photonView;
				array[0] = (object)rigidbody.position;
				array[1] = (object)rigidbody.rotation;
				photonView2.RPC("Fire", RpcTarget.AllViaServer, array);
			}
			if (!(shootingTimer > 0)) return;
			shootingTimer = shootingTimer - Time.deltaTime;
		}

		public void FixedUpdate()
		{
			// Rebuilt from native code (token 0x060002BE, RVA 0x5782904)
			if (!photonView.IsMine) return;
			if (!controllable) return;
			var rotation2 = rigidbody.rotation;
			var quaternion = Quaternion.Euler(0f, rotation * RotationSpeed * Time.fixedDeltaTime, 0f);
			rigidbody.MoveRotation(new Quaternion(rotation2.y * quaternion.z + (rotation2.w * quaternion.x + rotation2.x * quaternion.w) - rotation2.z * quaternion.y, rotation2.z * quaternion.x + (rotation2.w * quaternion.y + rotation2.y * quaternion.w) - rotation2.x * quaternion.z, rotation2.x * quaternion.y + (rotation2.w * quaternion.z + rotation2.z * quaternion.w) - rotation2.y * quaternion.x, rotation2.w * quaternion.w - rotation2.x * quaternion.x - rotation2.y * quaternion.y - rotation2.z * quaternion.z));
			var vector3 = new Quaternion(rotation2.y * quaternion.z + (rotation2.w * quaternion.x + rotation2.x * quaternion.w) - rotation2.z * quaternion.y, rotation2.z * quaternion.x + (rotation2.w * quaternion.y + rotation2.y * quaternion.w) - rotation2.x * quaternion.z, rotation2.x * quaternion.y + (rotation2.w * quaternion.z + rotation2.z * quaternion.w) - rotation2.y * quaternion.x, rotation2.w * quaternion.w - rotation2.x * quaternion.x - rotation2.y * quaternion.y - rotation2.z * quaternion.z) * Vector3.forward;
			var num = MovementSpeed;
			var fixedDeltaTime = Time.fixedDeltaTime;
			rigidbody.AddForce(new Vector3(vector3.x * acceleration * 1000f * num * fixedDeltaTime, vector3.y * acceleration * 1000f * num * fixedDeltaTime, fixedDeltaTime * (num * (vector3.z * acceleration * 1000f))));
			var linearVelocity = rigidbody.linearVelocity;
			float z;
			float x;
			float y;
			if (!(!(Mathf.Sqrt(linearVelocity.z * linearVelocity.z + (linearVelocity.x * linearVelocity.x + linearVelocity.y * linearVelocity.y)) > (MaxSpeed * 1000f)))) {
				var linearVelocity2 = rigidbody.linearVelocity;
				if (!(Mathf.Sqrt(linearVelocity2.z * linearVelocity2.z + (linearVelocity2.x * linearVelocity2.x + linearVelocity2.y * linearVelocity2.y)) > 1e-05f)) {
					z = Vector3.zero.z;
					x = Vector3.zero.x;
					y = Vector3.zero.y;
				} else {
					z = linearVelocity2.z / Mathf.Sqrt(linearVelocity2.z * linearVelocity2.z + (linearVelocity2.x * linearVelocity2.x + linearVelocity2.y * linearVelocity2.y));
					x = linearVelocity2.x / Mathf.Sqrt(linearVelocity2.z * linearVelocity2.z + (linearVelocity2.x * linearVelocity2.x + linearVelocity2.y * linearVelocity2.y));
					y = linearVelocity2.y / Mathf.Sqrt(linearVelocity2.z * linearVelocity2.z + (linearVelocity2.x * linearVelocity2.x + linearVelocity2.y * linearVelocity2.y));
				}
				rigidbody.linearVelocity = new Vector3(x * MaxSpeed * 1000f, y * MaxSpeed * 1000f, z * MaxSpeed * 1000f);
			}
			CheckExitScreen();
		}

		[IteratorStateMachine(typeof(_003CWaitForRespawn_003Ed__18))]
		private IEnumerator WaitForRespawn()
		{
			// Rebuilt from native code (token 0x060002BF, RVA 0x57830E4)
			// Iterator rebuilt from _WaitForRespawn_d__18.MoveNext.
			yield return new WaitForSeconds(4f);
			this.photonView.RPC("RespawnSpaceship", RpcTarget.AllViaServer, System.Array.Empty<object>());
		}

		[PunRPC]
		public void DestroySpaceship()
		{
		}

		[PunRPC]
		public void Fire(Vector3 position, Quaternion rotation, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x060002C1, RVA 0x5783484)
			var time = PhotonNetwork.Time;
			var sentServerTime = info.SentServerTime;
			Instantiate(BulletPrefab, position, Quaternion.identity).GetComponent<Bullet>().InitializeBullet(photonView.Owner, rotation * Vector3.forward, Mathf.Abs((float)(time - sentServerTime)));
		}

		[PunRPC]
		public void RespawnSpaceship()
		{
			// Rebuilt from native code (token 0x060002C2, RVA 0x578366C)
			collider.enabled = true;
			renderer.enabled = true;
			controllable = true;
			EngineTrail.SetActive(true);
			Destruction.Stop();
		}

		private void CheckExitScreen()
		{
			// Rebuilt from native code (token 0x060002C3, RVA 0x5782CA4)
			if (Camera.main == null) return;
			float x;
			float y;
			float z;
			if (!(!(Mathf.Abs(rigidbody.position.x) > (Camera.main.orthographicSize * Camera.main.aspect)))) {
				rigidbody.position = new Vector3(-((!(rigidbody.position.x >= 0) ? -1f : 1f) * Camera.main.orthographicSize) * Camera.main.aspect, 0, rigidbody.position.z);
				var position = rigidbody.position;
				var position2 = rigidbody.position;
				if (!(Mathf.Sqrt(position2.z * position2.z + (position2.x * position2.x + position2.y * position2.y)) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = position2.x / Mathf.Sqrt(position2.z * position2.z + (position2.x * position2.x + position2.y * position2.y));
					y = position2.y / Mathf.Sqrt(position2.z * position2.z + (position2.x * position2.x + position2.y * position2.y));
					z = position2.z / Mathf.Sqrt(position2.z * position2.z + (position2.x * position2.x + position2.y * position2.y));
				}
				rigidbody.position = new Vector3(position.x - x * 0.1f, position.y - y * 0.1f, position.z - z * 0.1f);
			}
			if (!(Mathf.Abs(rigidbody.position.z) > Camera.main.orthographicSize)) return;
			rigidbody.position = new Vector3(rigidbody.position.x, rigidbody.position.y, -((!(rigidbody.position.z >= 0) ? -1f : 1f) * Camera.main.orthographicSize));
			var position3 = rigidbody.position;
			var position4 = rigidbody.position;
			float x_2;
			float y_2;
			float z_2;
			if (!(Mathf.Sqrt(position4.z * position4.z + (position4.x * position4.x + position4.y * position4.y)) > 1e-05f)) {
				x_2 = Vector3.zero.x;
				y_2 = Vector3.zero.y;
				z_2 = Vector3.zero.z;
			} else {
				x_2 = position4.x / Mathf.Sqrt(position4.z * position4.z + (position4.x * position4.x + position4.y * position4.y));
				y_2 = position4.y / Mathf.Sqrt(position4.z * position4.z + (position4.x * position4.x + position4.y * position4.y));
				z_2 = position4.z / Mathf.Sqrt(position4.z * position4.z + (position4.x * position4.x + position4.y * position4.y));
			}
			rigidbody.position = new Vector3(position3.x - x_2 * 0.1f, position3.y - y_2 * 0.1f, position3.z - z_2 * 0.1f);
		}

		public Spaceship()
		{
			// Rebuilt from native code (token 0x060002C4, RVA 0x57836D8)
			MaxSpeed = 0.2f;
			RotationSpeed = 90f; MovementSpeed = 2f;
			controllable = true;
		}
	}
}
