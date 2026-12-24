using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRPhysicsRig : MonoBehaviour
	{
		public Transform playerHead;

		public Transform leftController;

		public Transform rightController;

		public Transform feetTarget;

		public ConfigurableJoint HeadJoint;

		public ConfigurableJoint leftHandJoint;

		public ConfigurableJoint rightHandJoint;

		public ConfigurableJoint feetJoint;

		[HideInInspector]
		public float handReach;

		public const float MaxEyeHeight = 1.7f;

		private float heightDrop;

		private float offsetBaseY;

		private Transform trackingSpace;

		public const float MaxDuck = 0.45f;

		private const float HeadTop = 0.16f;

		private const float HeadRadius = 0.135f;

		private float duck;

		private GrahamVRContinuousMovementPhysics mover;

		private bool moverSearched;

		private static readonly RaycastHit[] duckHits;

		private float RigScale
		{
			get
			{
				// Rebuilt from native code (token 0x0600027D, RVA 0x3115AF0)
				var body = HeadJoint == null ? null : HeadJoint.connectedBody;
				return body == null ? 1f : body.transform.lossyScale.y;
			}
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x06000278, RVA 0x31155D4)
			var s = RigScale;
			if (leftHandJoint != null && leftController != null)
			{
				leftHandJoint.targetPosition = s * (leftController.localRotation * Vector3.forward * handReach + leftController.localPosition + Vector3.down * heightDrop);
				leftHandJoint.targetRotation = leftController.localRotation;
			}
			if (rightHandJoint != null && rightController != null)
			{
				rightHandJoint.targetPosition = s * (rightController.localRotation * Vector3.forward * handReach + rightController.localPosition + Vector3.down * heightDrop);
				rightHandJoint.targetRotation = rightController.localRotation;
			}
			if (HeadJoint != null && playerHead != null)
			{
				HeadJoint.targetPosition = s * (playerHead.localPosition + Vector3.down * heightDrop);
			}
			if (feetJoint == null) return;
			if (feetTarget == null) return;
			feetJoint.targetPosition = s * feetTarget.localPosition;
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000279, RVA 0x3115BBC)
			if (playerHead == null) return;
			if (trackingSpace == null)
			{
				trackingSpace = playerHead.parent;
				if (trackingSpace == null) return;
				offsetBaseY = trackingSpace.localPosition.y;
			}
			if (GrahamVR.Bots.GrahamVRMonsterDeathView.Running) return;
			var need = DuckNeeded();
			duck = Mathf.MoveTowards(duck, need, Time.deltaTime * (need > duck ? 2.5f : 1f));
			var drop = duck + Mathf.Max(0f, playerHead.localPosition.y - MaxEyeHeight);
			if (drop > 0f || heightDrop > 0f)
			{
				heightDrop = drop;
				var p = trackingSpace.localPosition;
				trackingSpace.localPosition = new Vector3(p.x, offsetBaseY - heightDrop, p.z);
				return;
			}
			offsetBaseY = trackingSpace.localPosition.y;
		}

		private float DuckNeeded()
		{
			// Rebuilt from native code (token 0x0600027A, RVA 0x3115DE4)
			var s = RigScale;
			if (s <= 0.01f) return 0f;
			var body = HeadJoint == null ? null : HeadJoint.connectedBody;
			if (body == null || body.isKinematic) return 0f;
			if (!moverSearched)
			{
				moverSearched = true;
				mover = transform.root.GetComponentInChildren<GrahamVRContinuousMovementPhysics>();
			}
			var head = playerHead.position + Vector3.up * (s * duck);
			var r = s * HeadRadius;
			var floor = head.y + s * -0.65f;
			var count = Physics.RaycastNonAlloc(head, Vector3.down, duckHits, r + (head.y - floor) + 0.05f, ~(1 << 2), QueryTriggerInteraction.Ignore);
			var startY = floor;
			for (var i = 0; i < count; i++)
			{
				var hit = duckHits[i];
				if (!Building(hit.collider)) continue;
				if (!(hit.normal.y > 0.5f)) continue;
				startY = Mathf.Max(startY, r + hit.point.y + 0.02f);
			}
			var top = s * HeadTop + head.y;
			if (r + startY >= top) return 0f;
			var wish = mover == null ? Vector3.zero : mover.WishDirection;
			var under = Under(head, startY, top, r, s);
			if (wish.sqrMagnitude > 0.01f)
			{
				under = Mathf.Max(Mathf.Max(under, Under(head + s * 0.25f * wish, startY, top, r, s)), Under(head + s * 0.5f * wish, startY, top, r, s));
			}
			return under / s;
		}

		private float Under(Vector3 at, float startY, float top, float r, float s)
		{
			// Rebuilt from native code (token 0x0600027B, RVA 0x31164D0)
			var count = Physics.SphereCastNonAlloc(new Vector3(at.x, startY, at.z), r, Vector3.up, duckHits, top - r - startY, ~(1 << 2), QueryTriggerInteraction.Ignore);
			var need = 0f;
			for (var i = 0; i < count; i++)
			{
				var hit = duckHits[i];
				if (!Building(hit.collider)) continue;
				if (hit.distance <= 0f && hit.point == Vector3.zero) continue;
				if (hit.normal.y > -0.5f) continue;
				var depth = s * 0.02f + (top - hit.point.y);
				if (depth > s * MaxDuck) return 0f;
				if (depth > need) need = depth;
			}
			return need;
		}

		private bool Building(Collider c)
		{
			// Rebuilt from native code (token 0x0600027C, RVA 0x3116380)
			if (c == null) return false;
			if (c.transform.IsChildOf(transform.root)) return false;
			if (c.attachedRigidbody == null) return true;
			return c.GetComponentInParent<GrahamVRGate>() != null;
		}

		static GrahamVRPhysicsRig()
		{
			// Rebuilt from native code (token 0x0600027F, RVA 0x3116838)
			duckHits = new RaycastHit[12];
		}
	}
}
