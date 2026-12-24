using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Admin
{
	public sealed class GrahamVRAdminRig
	{
		public struct Defaults
		{
			public float walkMaxSpeed;

			public float sprintMaxSpeed;

			public float acceleration;

			public float stepHeight;

			public Vector3 spawnPosition;
		}

		public const int GravityHoldFly = 1;

		public const int GravityHoldNoclip = 2;

		public const int GravityHoldFreeze = 4;

		public const int GravityHoldCustom = 8;

		public const float HandRadius = 0.06f;

		private readonly List<Collider> noclipColliders;

		private GrahamVRContinuousMovementPhysics capturedFor;

		private GrahamVRPhysicsRig physicsRig;

		private Rigidbody[] bodies;

		private bool[] bodyGravity;

		internal int gravityHolds;

		internal bool gravityOverridden;

		private bool movementWasEnabled;

		private bool movementDisabled;

		public Defaults Default;

		public float GravityScale;

		public float LowGravityFactor;

		public GrahamVRContinuousMovementPhysics Player { get; private set; }

		public Rigidbody Body { get; private set; }

		public Transform Head { get; private set; }

		public Transform Root { get; private set; }

		public bool Valid
		{
			get
			{
				// Rebuilt from native code (token 0x060010D4, RVA 0x3048348)
				if (Player == null) {
					return false;
				}
				if (Head == null) {
					return false;
				}
				return Body != null;
			}
		}

		public Vector3 Velocity
		{
			get
			{
				// Rebuilt from native code (token 0x060010D5, RVA 0x3043D68)
				if (Body == null) {
					return Vector3.zero;
				}
				return Body.linearVelocity;
			}
		}

		public bool GravityChanged
		{
			get
			{
				// Rebuilt from native code (token 0x060010D6, RVA 0x30526F0)
				if (gravityHolds == 0 && !(GravityScale != 1f)) {
					return LowGravityFactor != 1f;
				}
				return true;
			}
		}

		public bool Noclip { get; private set; }

		public int WalkLayers
		{
			get
			{
				// Rebuilt from native code (token 0x060010D9, RVA 0x3052730)
				if (Player == null) {
					return -5;
				}
				return Player.stepLayers.value;
			}
		}

		internal bool NeedsFixedTick
		{
			get
			{
				// Rebuilt from native code (token 0x060010DA, RVA 0x304CF98)
				if (gravityHolds == 0 && !(GravityScale != 1f) && !(LowGravityFactor != 1f)) {
					return gravityOverridden;
				}
				return true;
			}
		}

		public bool MovementDisabled
		{
			get
			{
				// Rebuilt from native code (token 0x060010DB, RVA 0x30527BC)
				return movementDisabled;
			}
			set
			{
				// Rebuilt from native code (token 0x060010DC, RVA 0x3048424)
				if (movementDisabled == value) return;
				bool flag;
				if (Player != null) {
					movementDisabled = value;
					if (!value) {
						flag = movementWasEnabled;
					} else {
						movementWasEnabled = Player.enabled;
						flag = false;
					}
					Player.enabled = flag;
				}
			}
		}

		public bool Refresh()
		{
			// Rebuilt from native code (token 0x060010DD, RVA 0x30439B4)
			GrahamVRPhysicsRig grahamVRPhysicsRig;
			bool useGravity;
			bool flag;
			if (Player == null || Head == null || Body == null) {
				var movement = GrahamVR.Company.GrahamVRLocalPlayer.Movement;
				if (movement == null || movement.rb == null || movement.directionSource == null) {
					Player = null;
					flag = false;
					return flag;
				}
				Player = movement;
				Body = movement.rb;
				Head = movement.directionSource;
				Root = GrahamVR.Company.GrahamVRLocalPlayer.Root;
				if (Root == null) {
					grahamVRPhysicsRig = null;
				} else {
					grahamVRPhysicsRig = Root.GetComponentInChildren<GrahamVRPhysicsRig>();
				}
				physicsRig = grahamVRPhysicsRig;
				bodies = GrahamVR.Company.GrahamVRLocalPlayer.Bodies;
				bodyGravity = new bool[bodies.Length];
				var local = 0;
				var rigidbodyArray = bodies;
				while (local < (int)rigidbodyArray.Length) {
					var array = bodyGravity;
					if (rigidbodyArray[local] == null) {
						useGravity = false;
					} else {
						useGravity = bodies[local].useGravity;
					}
					var rigidbodyArray2 = bodies;
					array[local] = useGravity;
					local++;
					rigidbodyArray = rigidbodyArray2;
				}
				gravityOverridden = false;
				movementDisabled = false;
				Noclip = false;
				var count = noclipColliders.Count;
				noclipColliders.Clear();
				if (!(count < 1)) {
				}
				if (capturedFor == movement) {
					flag = true;
					return flag;
				}
				capturedFor = movement;
				Capture();
				flag = true;
				return flag;
			}
			flag = true;
			return flag;
		}

		public Transform Hand(GrahamAdminHand hand)
		{
			// Rebuilt from native code (token 0x060010DE, RVA 0x3050A7C)
			Transform transform;
			if (Player == null) {
				transform = null;
				return transform;
			}
			Transform leftController;
			if (physicsRig != null) {
				if (hand == GrahamAdminHand.Left) {
					leftController = physicsRig.leftController;
				} else {
					leftController = physicsRig.rightController;
				}
				var transform2 = leftController;
				if (transform2 != null) {
					transform = transform2;
					return transform;
				}
			}
			Transform leftHand;
			if (hand == GrahamAdminHand.Left) {
				leftHand = Player.leftHand;
			} else {
				leftHand = Player.rightHand;
			}
			transform = leftHand;
			return transform;
		}

		public Transform HandFollower(GrahamAdminHand hand)
		{
			// Rebuilt from native code (token 0x060010DF, RVA 0x3050B88)
			ConfigurableJoint leftHandJoint;
			Transform leftHand;
			Transform transform;
			if (Player == null) {
				transform = null;
			} else {
				if (physicsRig != null) {
					if (hand == GrahamAdminHand.Left) {
						leftHandJoint = physicsRig.leftHandJoint;
					} else {
						leftHandJoint = physicsRig.rightHandJoint;
					}
					var configurableJoint = leftHandJoint;
					if (configurableJoint != null) {
						return configurableJoint.transform;
					}
				}
				if (hand == GrahamAdminHand.Left) {
					leftHand = Player.leftHand;
				} else {
					leftHand = Player.rightHand;
				}
				var transform2 = leftHand;
				if (transform2 == null) {
					return Hand(hand);
				}
				transform = transform2;
			}
			return transform;
		}

		public void GetColliders(List<Collider> list)
		{
			// Rebuilt from native code (token 0x060010E0, RVA 0x3052810)
			var count = list.Count;
			list.Clear();
			if (!(count < 1)) {
			}
			if (Root == null) return;
			Root.GetComponentsInChildren<Collider>(false, list);
			if (list.Count < 1) return;
			var count2 = list.Count;
			do {
				if (list[count2 - 1] == null || !(!list[count2 - 1].isTrigger)) {
					list.RemoveAt(count2 - 1);
				}
				count2--;
			} while (count2 > 0);
		}

		public void MoveBy(Vector3 delta, bool stop)
		{
			// Rebuilt from native code (token 0x060010E1, RVA 0x3048658)
			if (!Refresh()) return;
			if (Root != null) {
				if (!((delta.z - Vector3.zero.z) * (delta.z - Vector3.zero.z) + ((delta.x - Vector3.zero.x) * (delta.x - Vector3.zero.x) + (delta.y - Vector3.zero.y) * (delta.y - Vector3.zero.y)) < 9.9999994e-11f)) {
					var position = Root.position;
					Root.position = new Vector3(delta.x + position.x, delta.y + position.y, delta.z + position.z);
					Physics.SyncTransforms();
				}
				for (int local = 0; local < (int)bodies.Length; local++) {
					var rigidbody = bodies[local];
					if (!(rigidbody == null)) {
						rigidbody.position = rigidbody.transform.position;
						rigidbody.rotation = rigidbody.transform.rotation;
						if (!(!stop || rigidbody.isKinematic)) {
							rigidbody.linearVelocity = Vector3.zero;
							rigidbody.angularVelocity = Vector3.zero;
						}
					}
				}
				Physics.SyncTransforms(); return;
			}
		}

		public void TeleportRoot(Vector3 position)
		{
			// Rebuilt from native code (token 0x060010E2, RVA 0x30489C0)
			if (!Refresh()) return;
			if (Root != null) {
				GrahamVRSeat.ReleaseLocal(false);
				var position2 = Root.position;
				MoveBy(new Vector3(position.x - position2.x, position.y - position2.y, position.z - position2.z), true);
			}
		}

		public void TeleportHead(Vector3 position)
		{
			// Rebuilt from native code (token 0x060010E3, RVA 0x3048924)
			if (!Refresh()) return;
			var position2 = Root.position;
			var position3 = Head.position;
			TeleportRoot(new Vector3(position2.x + (position.x - position3.x), position2.y + (position.y - position3.y), position2.z + (position.z - position3.z)));
		}

		public void TeleportFeet(Vector3 ground)
		{
			// Rebuilt from native code (token 0x060010E4, RVA 0x30529A8)
			if (!Refresh()) return;
			var position = Root.position;
			TeleportRoot(new Vector3(ground.x - Head.position.x + position.x + Vector3.up.x * 0.03f, ground.y - Body.position.y + position.y + Vector3.up.y * 0.03f, ground.z - Head.position.z + position.z + Vector3.up.z * 0.03f));
		}

		public void SetVelocity(Vector3 velocity)
		{
			// Rebuilt from native code (token 0x060010E5, RVA 0x3048ABC)
			for (int local = 0; local < (int)bodies.Length; local++) {
				var rigidbody = bodies[local];
				if (rigidbody == null || rigidbody.isKinematic) {
					continue;
				}
				rigidbody.linearVelocity = velocity;
			}
		}

		public void SetNoclip(bool on)
		{
			// Rebuilt from native code (token 0x060010E6, RVA 0x3052AC8)
			if (Noclip == on)
			{
				return;
			}
			if (!on)
			{
				Noclip = false;
				for (int i = 0; i < noclipColliders.Count; i++)
				{
					if (noclipColliders[i] != null)
					{
						noclipColliders[i].enabled = true;
					}
				}
				noclipColliders.Clear();
				return;
			}
			if (!Refresh())
			{
				return;
			}
			Noclip = true;
			GetColliders(noclipColliders);
			for (int i = noclipColliders.Count - 1; i >= 0; i--)
			{
				if (!noclipColliders[i].enabled)
				{
					noclipColliders.RemoveAt(i);
				}
				else
				{
					noclipColliders[i].enabled = false;
				}
			}
			SetVelocity(Vector3.zero);
		}

		public void HoldGravity(int holder, bool hold)
		{
			// Rebuilt from native code (token 0x060010E7, RVA 0x3048408)
			gravityHolds = (hold ? (gravityHolds | holder) : (gravityHolds & ~holder));
		}

		public bool IsGravityHeld(int holder)
		{
			// Rebuilt from native code (token 0x060010E8, RVA 0x3052D1C)
			return (gravityHolds & holder) != 0;
		}

		internal void FixedTick()
		{
			// Rebuilt from native code (token 0x060010E9, RVA 0x304CFD4)
			bool useGravity = default;
			float num = default;
			if (Body != null) {
				if (gravityHolds == 0 && !(GravityScale != 1f) && !(LowGravityFactor != 1f)) {
					RestoreGravity(); return;
				}
				if (!gravityOverridden) {
					gravityOverridden = true;
					var local = 0;
					var rigidbodyArray = bodies;
					while (local < (int)rigidbodyArray.Length) {
						var array = bodyGravity;
						if (rigidbodyArray[local] == null) {
							useGravity = false;
						} else {
							useGravity = bodies[local].useGravity;
						}
						var rigidbodyArray2 = bodies;
						array[local] = useGravity;
						local = local + 1;
						rigidbodyArray = rigidbodyArray2;
					}
				}
				if (gravityHolds != 0) {
					num = 0;
				} else {
					num = GravityScale * LowGravityFactor;
				}
				for (int local2 = 0; local2 < (int)bodies.Length; local2++) {
					var rigidbody = bodies[local2];
					if (!(rigidbody == null || !bodyGravity[local2])) {
						rigidbody.useGravity = false;
						if (!(num == 0 || rigidbody.isKinematic)) {
							var gravity = Physics.gravity;
							rigidbody.AddForce(new Vector3(num * gravity.x, num * gravity.y, num * gravity.z), ForceMode.Acceleration);
						}
					}
				}
				return;
			}
		}

		internal void ResetGravity()
		{
			// Rebuilt from native code (token 0x060010EA, RVA 0x304BBF8)
			gravityHolds = 0;
			GravityScale = 1f; LowGravityFactor = 1f;
			RestoreGravity();
		}

		internal void RestoreGravity()
		{
			// Rebuilt from native code (token 0x060010EB, RVA 0x3052D2C)
			if (!gravityOverridden) return;
			gravityOverridden = false;
			for (int local = 0; local < (int)bodies.Length; local++) {
				if (!(bodies[local] == null || !bodyGravity[local])) {
					bodies[local].useGravity = true;
				}
			}
		}

		private void Capture()
		{
			// Rebuilt from native code (token 0x060010EC, RVA 0x30527C4)
			var transform = Root;
			Default.walkMaxSpeed = Player.walkMaxSpeed; Default.sprintMaxSpeed = Player.sprintMaxSpeed; Default.acceleration = Player.acceleration; Default.stepHeight = Player.stepHeight;
			var position = transform.position;
			Default.spawnPosition.x = position.x; Default.spawnPosition.y = position.y;
			Default.spawnPosition.z = position.z;
		}

		public GrahamVRAdminRig()
		{
			// Rebuilt from native code (token 0x060010ED, RVA 0x304ABE4)
			noclipColliders = new List<Collider>();
			bodies = new Rigidbody[0];
			bodyGravity = new bool[0];
			movementWasEnabled = true;
			GravityScale = 1f; LowGravityFactor = 1f;
		}
	}
}
