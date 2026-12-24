using UnityEngine;

namespace GrahamVR.Company
{
	[AddComponentMenu("Graham Company/Hand Follower")]
	[DefaultExecutionOrder(1000)]
	public class GrahamVRHandFollower : MonoBehaviour
	{
		public enum Hand
		{
			Left = 0,
			Right = 1
		}

		public Hand hand;

		public Transform handOverride;

		[Header("Offset (relative to the hand)")]
		public Vector3 positionOffset;

		public float heightAboveHand;

		public Vector3 rotationOffset;

		[Header("Look")]
		public bool faceHead;

		public bool scaleWithPlayer;

		private Transform target;

		private Vector3 baseScale;

		private float nextSearch;

		public Transform Target
		{
			get
			{
				// Rebuilt from native code (token 0x060014DC, RVA 0x30BBAFC)
				if (handOverride != null) return handOverride;
				if (target == null && Time.unscaledTime >= nextSearch) {
					nextSearch = Time.unscaledTime + 0.5f;
					target = FindHand(hand);
				}
				return target;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x060014DD, RVA 0x30BBD04)
			baseScale = this.transform.localScale;
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060014DE, RVA 0x30BBD34)
			UnityEngine.Application.onBeforeRender += Follow;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x060014DF, RVA 0x30BBDD8)
			UnityEngine.Application.onBeforeRender -= Follow;
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x060014E0, RVA 0x30BBE7C)
			Follow();
		}

		private void Follow()
		{
			// Rebuilt from native code (token 0x060014E1, RVA 0x30BBE80)
			var target2 = this.Target;
			if (target2 == null) return;
			var lossyScale = target2.lossyScale;
			var transform2 = this.transform;
			var vector3 = target2.TransformPoint(positionOffset);
			transform2.position = new Vector3(vector3.x + lossyScale.y * heightAboveHand * Vector3.up.x, vector3.y + Vector3.up.y * (lossyScale.y * heightAboveHand), vector3.z + Vector3.up.z * (lossyScale.y * heightAboveHand));
			var head = GrahamVRLocalPlayer.Head;
			float x;
			float y;
			float z;
			float w;
			Transform transform;
			if (!faceHead || head == null) {
				var rotation = target2.rotation;
				x = rotation.x;
				y = rotation.y;
				z = rotation.z;
				w = rotation.w;
				transform = this.transform;
				var quaternion = Quaternion.Euler(rotationOffset.x, rotationOffset.y, rotationOffset.z);
				transform.rotation = new Quaternion(y * quaternion.z + (w * quaternion.x + x * quaternion.w) - z * quaternion.y, z * quaternion.x + (w * quaternion.y + y * quaternion.w) - x * quaternion.z, x * quaternion.y + (w * quaternion.z + z * quaternion.w) - y * quaternion.x, w * quaternion.w - x * quaternion.x - y * quaternion.y - z * quaternion.z);
				if (!scaleWithPlayer) return;
				this.transform.localScale = new Vector3(lossyScale.y * baseScale.x, lossyScale.y * baseScale.y, lossyScale.y * baseScale.z);
				return;
			}
			var position = this.transform.position;
			var position2 = head.position;
			if (!((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)) > 1e-06f)) {
				if (!scaleWithPlayer) return;
				this.transform.localScale = new Vector3(lossyScale.y * baseScale.x, lossyScale.y * baseScale.y, lossyScale.y * baseScale.z);
				return;
			}
			var transform3 = this.transform;
			var quaternion2 = Quaternion.LookRotation(new Vector3(position.x - position2.x, position.y - position2.y, position.z - position2.z), Vector3.up);
			x = quaternion2.x;
			y = quaternion2.y;
			z = quaternion2.z;
			w = quaternion2.w;
			transform = transform3;
			var quaternion3 = Quaternion.Euler(rotationOffset.x, rotationOffset.y, rotationOffset.z);
			transform.rotation = new Quaternion(y * quaternion3.z + (w * quaternion3.x + x * quaternion3.w) - z * quaternion3.y, z * quaternion3.x + (w * quaternion3.y + y * quaternion3.w) - x * quaternion3.z, x * quaternion3.y + (w * quaternion3.z + z * quaternion3.w) - y * quaternion3.x, w * quaternion3.w - x * quaternion3.x - y * quaternion3.y - z * quaternion3.z);
			if (!scaleWithPlayer) return;
			this.transform.localScale = new Vector3(lossyScale.y * baseScale.x, lossyScale.y * baseScale.y, lossyScale.y * baseScale.z);
		}

		public static Transform FindHand(Hand side)
		{
			// Rebuilt from native code (token 0x060014E2, RVA 0x30BBBE0)
			Transform leftController;
			Transform transform;
			var grahamVRPhysicsRig = Object.FindAnyObjectByType<GrahamVRPhysicsRig>();
			if (grahamVRPhysicsRig != null) {
				if (side == Hand.Left) {
					leftController = grahamVRPhysicsRig.leftController;
				} else {
					leftController = grahamVRPhysicsRig.rightController;
				}
				var transform2 = leftController;
				if (transform2 != null) {
					transform = transform2;
					return transform;
				}
			}
			var movement = GrahamVRLocalPlayer.Movement;
			if (movement == null) {
				transform = null;
				return transform;
			}
			Transform leftHand;
			if (side == Hand.Left) {
				leftHand = movement.leftHand;
			} else {
				leftHand = movement.rightHand;
			}
			transform = leftHand;
			return transform;
		}

		[ContextMenu("Use Current Placement As Offset")]
		private void UseCurrentPlacement()
		{
			// Rebuilt from native code (token 0x060014E3, RVA 0x30BC1E8)
			Transform hand2;
			if (handOverride == null) {
				hand2 = GrahamVRHandFollower.FindHand(hand);
			} else {
				hand2 = handOverride;
			}
			if (hand2 != null) {
				positionOffset = hand2.InverseTransformPoint(this.transform.position);
				heightAboveHand = 0f;
				var quaternion = Quaternion.Inverse(hand2.rotation);
				var rotation2 = this.transform.rotation;
				var vector33 = new Quaternion(quaternion.y * rotation2.z + (quaternion.w * rotation2.x + quaternion.x * rotation2.w) - quaternion.z * rotation2.y, quaternion.z * rotation2.x + (quaternion.w * rotation2.y + quaternion.y * rotation2.w) - quaternion.x * rotation2.z, quaternion.x * rotation2.y + (quaternion.w * rotation2.z + quaternion.z * rotation2.w) - quaternion.y * rotation2.x, quaternion.w * rotation2.w - quaternion.x * rotation2.x - quaternion.y * rotation2.y - quaternion.z * rotation2.z).eulerAngles;
				rotationOffset = vector33;
				faceHead = false;
				Debug.Log(System.String.Format("[GrahamHandFollower] Offset saved from the current placement ({0} hand). Face Head turned off to keep your rotation.", hand));
				return;
			}
			Debug.LogWarning("[GrahamHandFollower] Couldn't find the hand to measure from.");
		}

		public GrahamVRHandFollower()
		{
			// Rebuilt from native code (token 0x060014E4, RVA 0x30BC480)
			positionOffset = new Vector3(0f, 0f, 0.05f); heightAboveHand = 0.06f;
			var x = Vector3.zero.x;
			var y = Vector3.zero.y;
			var z = Vector3.zero.z;
			faceHead = true; scaleWithPlayer = true;
			rotationOffset = new Vector3(x, y, z);
		}
	}
}
