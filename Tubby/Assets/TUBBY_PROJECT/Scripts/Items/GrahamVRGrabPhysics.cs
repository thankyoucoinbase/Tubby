using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using easyInputs;

namespace GrahamVR
{
	public class GrahamVRGrabPhysics : MonoBehaviour
	{
		public InputActionProperty grabInputSource;

		public float radius;

		public EasyHand eh;

		public AudioSource grabAudioSource;

		public List<AudioClip> grabSounds;

		public Collider handCollider;

		public float maxGrabDistance;

		public float hapticAmplitude;

		public float hapticDuration;

		public float releaseHapticAmplitude;

		public float releaseHapticDuration;

		public FixedJoint fixedJoint;

		public bool isGrabbing;

		private Collider grabbedObjectCollider;

		private Rigidbody grabbedRigidbody;

		private Transform grabbedPosition;

		private Vector3 grabPoint;

		private Quaternion grabRotation;

		private float jointBreakForce;

		private bool wasKinematic;

		private UnityEngine.XR.InputDevice controller;

		public bool testInEditor;

		private float grabCooldownDuration;

		private float nextGrabTime;

		private static readonly Dictionary<Rigidbody, int> holds;

		private void IgnoreRig(Rigidbody body, bool ignore)
		{
			// Rebuilt from native code (token 0x0600020D, RVA 0x3108F5C)
			int num2 = 0;
			GrahamVRGrabPhysics.holds.TryGetValue(body, out num2);
			var local = (!ignore ? num2 - 1 : num2 + 1);
			num2 = (!ignore ? num2 - 1 : num2 + 1);
			if (local < 1) {
				GrahamVRGrabPhysics.holds.Remove(body);
			} else {
				GrahamVRGrabPhysics.holds[body] = (!ignore ? num2 - 1 : num2 + 1);
			}
			if (num2 != (ignore ? 1 : 0)) return;
			body.maxDepenetrationVelocity = 2f;
			var componentsInChildren = this.transform.root.GetComponentsInChildren<Collider>(true);
			var componentsInChildren2 = body.GetComponentsInChildren<Collider>(true);
			if (componentsInChildren2.Length < 1) return;
			var local2 = 0;
			var num3 = componentsInChildren2.Length & 0xFFFFFFFF;
			int num;
			while (true) {
				if (componentsInChildren.Length < 1) {
					num = local2;
				} else {
					var collider = componentsInChildren2[local2];
					var local3 = 0;
					var local4 = local2;
					var num4 = componentsInChildren.Length & 0xFFFFFFFF;
					while (true) {
						var collider2 = componentsInChildren[local3];
						if (collider != collider2) {
							if (collider.attachedRigidbody == body) {
								Physics.IgnoreCollision(collider, collider2, ignore);
							}
						}
						if (local3 + 1 < (int)componentsInChildren.Length) {
							local3++;
							num4 = componentsInChildren.Length;
							continue;
						}
						break;
					}
					num = local4;
				}
				if (num + 1 < (int)componentsInChildren2.Length) {
					local2 = num + 1;
					num3 = componentsInChildren2.Length;
					continue;
				}
				break;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600020E, RVA 0x3109250)
			if (grabAudioSource == null) {
				grabAudioSource = GetComponent<AudioSource>();
			}
			var local = (eh == EasyHand.RightHand ? 0x240 : 320);
			var list = new List<UnityEngine.XR.InputDevice>();
			InputDevices.GetDevicesWithCharacteristics((InputDeviceCharacteristics)local, list);
			if (list.Count < 1) return;
			controller = list[0];
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x0600020F, RVA 0x310939C)
			if (!(!isGrabbing || grabbedObjectCollider == null)) {
				var grahamVRGrabData = grabbedObjectCollider.GetComponent<GrahamVRGrabData>();
				if (!(grahamVRGrabData == null || grahamVRGrabData.canGrab)) {
					ReleaseObject(false);
				}
			}
			if (!testInEditor) {
				HandleNormalGrabbing();
				if (!isGrabbing) return;
			} else if (!isGrabbing) {
				TryGrabNearestObject();
				if (!isGrabbing) return;
			}
			if (grabbedRigidbody == null) return;
			var position = this.transform.position;
			var position2 = grabbedRigidbody.transform.position;
			if (!(Mathf.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > maxGrabDistance)) return;
			ReleaseObject(false);
		}

		private void SendHapticFeedback(float amplitude, float duration)
		{
			// Rebuilt from native code (token 0x06000210, RVA 0x31099C8)
			if (!controller.isValid) return;
			controller.SendHapticImpulse(0, amplitude, duration);
		}

		private void HandleNormalGrabbing()
		{
			// Rebuilt from native code (token 0x06000211, RVA 0x3109968)
			if (!(EasyInputs.GetGripButtonFloat(eh) > 0.1f)) {
				ReleaseObject(false);
				return;
			}
			if (!isGrabbing) {
				TryGrabNearestObject();
			}
		}

		private void HandleTestGrabbing()
		{
			// Rebuilt from native code (token 0x06000212, RVA 0x31099B8)
			if (!isGrabbing) {
				TryGrabNearestObject();
			}
		}

		private static float Reach(Collider c, Vector3 hand)
		{
			// Rebuilt from native code (token 0x06000213, RVA 0x310A234)
			var exact = c is BoxCollider || c is SphereCollider || c is CapsuleCollider || c is MeshCollider mesh && mesh.convex;
			var closest = exact ? c.ClosestPoint(hand) : c.bounds.ClosestPoint(hand);
			return (closest - hand).sqrMagnitude + (c.bounds.center - hand).sqrMagnitude * 0.01f;
		}


		private void TryGrabNearestObject()
		{
			// Rebuilt from native code (token 0x06000214, RVA 0x3109A18)
			Vector3 hand = default;
			if (Time.time < nextGrabTime) return;
			var colliderArray = Physics.OverlapSphere(this.transform.position, radius, -1, QueryTriggerInteraction.UseGlobal);
			hand = this.transform.position;
			System.Array.Sort<Collider>(colliderArray, (a, b) => {
				var num = GrahamVRGrabPhysics.Reach(a, hand);
				return num.CompareTo(GrahamVRGrabPhysics.Reach(b, hand));
			});
			if (colliderArray.Length < 1) return;
			var local = 0;
			GrahamVRGrabData grahamVRGrabData;
			Collider collider;
			while (true) {
				collider = colliderArray[(int)local];
				grahamVRGrabData = collider.GetComponent<GrahamVRGrabData>();
				if (grahamVRGrabData == null || !grahamVRGrabData.canGrab || !(!grahamVRGrabData.IsHeld || grahamVRGrabData.allowTwoHanded)) {
					if (local + 1 < colliderArray.Length) {
						local++;
						continue;
					}
					return;
				}
				break;
			}
			grabbedRigidbody = collider.attachedRigidbody;
			grabbedObjectCollider = collider;
			var local2 = (eh == EasyHand.LeftHand ? grahamVRGrabData.leftHandGrabPosition : grahamVRGrabData.rightHandGrabPosition);
			var flag = local2 != null;
			Transform transform;
			if (flag) {
				transform = local2;
			} else {
				transform = this.transform;
			}
			grabbedPosition = transform;
			if (grabbedRigidbody == null) {
				var rigidbody = GetComponent<Rigidbody>();
				if (rigidbody != null) {
					rigidbody.isKinematic = true;
				}
				this.transform.position = grabbedPosition.position;
				this.transform.rotation = grabbedPosition.rotation;
			} else {
				wasKinematic = grabbedRigidbody.isKinematic;
				grabbedRigidbody.isKinematic = false;
				IgnoreRig(grabbedRigidbody, true);
				this.transform.position = grabbedPosition.position;
				this.transform.rotation = grabbedPosition.rotation;
				if (flag) {
					if (grabbedPosition != this.transform) {
						var rotation = this.transform.rotation;
						var quaternion = Quaternion.Inverse(grabbedPosition.rotation);
						var rotation2 = grabbedRigidbody.transform.rotation;
						grabbedRigidbody.MoveRotation(new Quaternion((rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * rotation2.z + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * rotation2.x + (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * rotation2.w) - (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * rotation2.y, (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * rotation2.x + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * rotation2.y + (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * rotation2.w) - (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * rotation2.z, (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * rotation2.y + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * rotation2.z + (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * rotation2.w) - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * rotation2.x, (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * rotation2.w - (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * rotation2.x - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * rotation2.y - (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * rotation2.z));
						Physics.SyncTransforms();
					}
				}
				fixedJoint = this.gameObject.AddComponent<FixedJoint>();
				fixedJoint.autoConfigureConnectedAnchor = false;
				fixedJoint.breakForce = jointBreakForce;
				fixedJoint.breakTorque = jointBreakForce;
				var vector3 = grabbedRigidbody.transform.InverseTransformPoint(this.transform.position);
				fixedJoint.connectedAnchor = vector3;
				fixedJoint.connectedBody = grabbedRigidbody;
			}
			grabPoint = this.transform.position;
			grabRotation = this.transform.rotation;
			isGrabbing = true;
			grahamVRGrabData.IsHeld = true;
			if (handCollider != null) {
				if (grabbedRigidbody == null) {
					Physics.IgnoreCollision(handCollider, grabbedObjectCollider, true);
				}
			}
			SendHapticFeedback(hapticAmplitude, hapticDuration);
			PlayGrabSound();
		}

		private void PlayGrabSound()
		{
			// Rebuilt from native code (token 0x06000215, RVA 0x310A458)
			if (grabAudioSource == null) return;
			if (grabSounds == null) return;
			if (grabSounds.Count < 1) return;
			var num = UnityEngine.Random.Range(0, grabSounds.Count);
			grabAudioSource.clip = grabSounds[num];
			grabAudioSource.Play();
		}

		public void ForceRelease()
		{
			// Rebuilt from native code (token 0x06000216, RVA 0x310A54C)
			ReleaseObject(false);
		}

		private void ReleaseObject(bool forced)
		{
			// Rebuilt from native code (token 0x06000217, RVA 0x31095B8)
			if (!isGrabbing) return;
			isGrabbing = false;
			var rigidbody = GetComponent<Rigidbody>();
			if (grabbedRigidbody == null) {
				if (rigidbody != null) {
					rigidbody.isKinematic = false;
				}
			}
			bool containsKey;
			if (grabbedObjectCollider != null) {
				var grahamVRGrabData = grabbedObjectCollider.GetComponent<GrahamVRGrabData>();
				if (grabbedRigidbody == null) {
					if (handCollider != null) {
						Physics.IgnoreCollision(handCollider, grabbedObjectCollider, false);
					}
				} else {
					IgnoreRig(grabbedRigidbody, false);
				}
				if (grahamVRGrabData != null) {
					if (grabbedRigidbody == null) {
						containsKey = false;
					} else {
						containsKey = GrahamVRGrabPhysics.holds.ContainsKey(grabbedRigidbody);
					}
					grahamVRGrabData.IsHeld = containsKey;
				}
			}
			if (grabbedRigidbody != null) {
				if (!GrahamVRGrabPhysics.holds.ContainsKey(grabbedRigidbody)) {
					grabbedRigidbody.isKinematic = wasKinematic;
				}
			}
			if (fixedJoint != null) {
				Object.Destroy(fixedJoint);
			}
			SendHapticFeedback(releaseHapticAmplitude, releaseHapticDuration);
			grabbedObjectCollider = null;
			grabbedRigidbody = null;
			grabbedPosition = null;
			nextGrabTime = Time.time + grabCooldownDuration;
		}

		private void OnJointBreak(float breakForce)
		{
			// Rebuilt from native code (token 0x06000218, RVA 0x310A554)
			SendHapticFeedback(hapticAmplitude * 1.5f, hapticDuration * 1.5f);
			ReleaseObject(false);
		}

		public GrahamVRGrabPhysics()
		{
			// Rebuilt from native code (token 0x06000219, RVA 0x310A580)
			radius = 0.1f;
			hapticAmplitude = 0.7f; hapticDuration = 0.1f; releaseHapticAmplitude = 0.3f; releaseHapticDuration = 0.05f;
			jointBreakForce = 10000f;
			grabCooldownDuration = 0.05f;
		}

		static GrahamVRGrabPhysics()
		{
			// Rebuilt from native code (token 0x0600021A, RVA 0x310A5B8)
			GrahamVRGrabPhysics.holds = new Dictionary<Rigidbody, int>();
		}
	}
}
