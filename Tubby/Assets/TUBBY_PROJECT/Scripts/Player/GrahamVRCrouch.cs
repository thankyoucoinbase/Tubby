using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRCrouch : MonoBehaviour
	{
		public CapsuleCollider targetCollider;

		public Rigidbody playerRigidbody;

		public float forceAmount;

		public bool testInEditor;

		public Transform crouchTarget;

		public Vector3 returnLocalPosition;

		public float lerpSpeed;

		public float holdDuration;

		private bool wasCrouching;

		private float holdTimer;

		private bool standingUp;

		private static readonly RaycastHit[] floorHits;

		private void Update()
		{
			// Rebuilt from native code (token 0x0600024E, RVA 0x3111884)
			bool flag2 = false;
			var deviceAtXRNode = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.RightHand);
			deviceAtXRNode.TryGetFeatureValue(UnityEngine.XR.CommonUsages.secondaryButton, out flag2);
			bool flag = false;
			deviceAtXRNode.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxisClick, out flag);
			float num;
			if (flag | flag2 || testInEditor) {
				var local = holdTimer + Time.deltaTime;
				holdTimer = local;
				num = local;
			} else {
				holdTimer = 0f;
				num = 0;
			}
			var num2 = holdDuration;
			if (!(bool)targetCollider) return;
			var transform = targetCollider.transform;
			if (!(bool)transform) return;
			if (!(num >= num2)) {
				var localPosition = transform.localPosition;
				var deltaTime = Time.deltaTime;
				transform.localPosition = new Vector3(localPosition.x + (returnLocalPosition.x - localPosition.x) * (((deltaTime * lerpSpeed) < 0 ? 0 : (deltaTime * lerpSpeed > 1f ? 1f : deltaTime * lerpSpeed)) < 0 ? 0 : ((deltaTime * lerpSpeed) < 0 ? 0 : (deltaTime * lerpSpeed > 1f ? 1f : deltaTime * lerpSpeed))), localPosition.y + (returnLocalPosition.y - localPosition.y) * (((deltaTime * lerpSpeed) < 0 ? 0 : (deltaTime * lerpSpeed > 1f ? 1f : deltaTime * lerpSpeed)) < 0 ? 0 : ((deltaTime * lerpSpeed) < 0 ? 0 : (deltaTime * lerpSpeed > 1f ? 1f : deltaTime * lerpSpeed))), localPosition.z + (returnLocalPosition.z - localPosition.z) * (((deltaTime * lerpSpeed) < 0 ? 0 : (deltaTime * lerpSpeed > 1f ? 1f : deltaTime * lerpSpeed)) < 0 ? 0 : ((deltaTime * lerpSpeed) < 0 ? 0 : (deltaTime * lerpSpeed > 1f ? 1f : deltaTime * lerpSpeed))));
				if (wasCrouching) {
					standingUp = true;
					if ((bool)playerRigidbody) {
						playerRigidbody.AddForce(new Vector3(forceAmount * Vector3.up.x, forceAmount * Vector3.up.y, Vector3.up.z * forceAmount), ForceMode.Impulse);
					}
				}
				if (standingUp) {
					if (!KeepFeetAboveFloor(transform)) {
						transform.localPosition = localPosition;
					}
					var localPosition2 = transform.localPosition;
					if (!(!((localPosition2.x - returnLocalPosition.x) * (localPosition2.x - returnLocalPosition.x) + (localPosition2.y - returnLocalPosition.y) * (localPosition2.y - returnLocalPosition.y) + (localPosition2.z - returnLocalPosition.z) * (localPosition2.z - returnLocalPosition.z) < 1e-04f))) {
						standingUp = false;
					}
				}
			} else {
				if (!(bool)crouchTarget) return;
				var deltaTime2 = Time.deltaTime;
				var position = transform.position;
				var position2 = crouchTarget.position;
				transform.position = new Vector3(position.x + (((deltaTime2 * lerpSpeed) < 0 ? 0 : (deltaTime2 * lerpSpeed > 1f ? 1f : deltaTime2 * lerpSpeed)) < 0 ? 0 : ((deltaTime2 * lerpSpeed) < 0 ? 0 : (deltaTime2 * lerpSpeed > 1f ? 1f : deltaTime2 * lerpSpeed))) * (position2.x - position.x), position.y + (((deltaTime2 * lerpSpeed) < 0 ? 0 : (deltaTime2 * lerpSpeed > 1f ? 1f : deltaTime2 * lerpSpeed)) < 0 ? 0 : ((deltaTime2 * lerpSpeed) < 0 ? 0 : (deltaTime2 * lerpSpeed > 1f ? 1f : deltaTime2 * lerpSpeed))) * (position2.y - position.y), position.z + (((deltaTime2 * lerpSpeed) < 0 ? 0 : (deltaTime2 * lerpSpeed > 1f ? 1f : deltaTime2 * lerpSpeed)) < 0 ? 0 : ((deltaTime2 * lerpSpeed) < 0 ? 0 : (deltaTime2 * lerpSpeed > 1f ? 1f : deltaTime2 * lerpSpeed))) * (position2.z - position.z));
			}
			wasCrouching = num >= num2;
		}

		private bool KeepFeetAboveFloor(Transform colliderTransform)
		{
			// Rebuilt from native code (token 0x0600024F, RVA 0x3111C54)
			if (!crouchTarget) return true;
			Vector3 scale = colliderTransform.lossyScale;
			Vector3 center = colliderTransform.TransformPoint(targetCollider.center);
			float bottom = center.y - Mathf.Abs(scale.y) * Mathf.Max(targetCollider.height * 0.5f, targetCollider.radius);
			Vector3 feet = crouchTarget.position;
			Vector3 from = feet + Vector3.up * (Mathf.Abs(scale.y) * 0.2f);
			float reach = from.y - bottom;
			if (reach <= 0f) return true;
			Transform root = playerRigidbody && playerRigidbody.transform.parent ? playerRigidbody.transform.parent : transform.root;
			int count = Physics.RaycastNonAlloc(from, Vector3.down, floorHits, reach, ~4, QueryTriggerInteraction.Ignore);
			if (count < 1) return true;
			float floor = float.NegativeInfinity;
			for (int i = 0; i < count; i++) {
				RaycastHit hit = floorHits[i];
				Collider col = hit.collider;
				if (col == null || col.attachedRigidbody != null || col.transform.IsChildOf(root) || hit.normal.y < 0.5f || !(hit.point.y > floor)) continue;
				floor = hit.point.y;
			}
			float lift = floor + 0.01f - bottom;
			if (floor == float.NegativeInfinity || lift <= 0f) return true;
			int blocked = Physics.SphereCastNonAlloc(feet, Mathf.Abs(scale.y) * 0.14f, Vector3.up, floorHits, lift + Mathf.Abs(scale.y) * 0.05f, ~4, QueryTriggerInteraction.Ignore);
			for (int i = 0; i < blocked; i++) {
				RaycastHit hit = floorHits[i];
				Collider col = hit.collider;
				if (col == null || col.attachedRigidbody != null || col.transform.IsChildOf(root)) continue;
				if (hit.distance <= 0f && hit.point == Vector3.zero) continue;
				if (!(hit.normal.y > -0.3f)) return false;
			}
			Vector3 offset = Vector3.up * lift;
			foreach (Rigidbody body in root.GetComponentsInChildren<Rigidbody>()) {
				if (body.isKinematic) continue;
				body.transform.position += offset;
				body.position = body.transform.position;
				Vector3 velocity = body.linearVelocity;
				if (velocity.y < 0f) {
					body.linearVelocity = new Vector3(velocity.x, 0f, velocity.z);
				}
			}
			return true;
		}

		public GrahamVRCrouch()
		{
			// Rebuilt from native code (token 0x06000250, RVA 0x3112540)
			holdDuration = 0.2f;
		}

		static GrahamVRCrouch()
		{
			// Rebuilt from native code (token 0x06000251, RVA 0x3112554)
			GrahamVRCrouch.floorHits = new UnityEngine.RaycastHit[16];
		}
	}
}
