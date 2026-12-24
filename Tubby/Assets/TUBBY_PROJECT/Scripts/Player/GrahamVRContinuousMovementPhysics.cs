using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

namespace GrahamVR
{
	public class GrahamVRContinuousMovementPhysics : MonoBehaviour
	{
		public float walkMaxSpeed;

		public float sprintMaxSpeed;

		public float acceleration;

		public float drag;

		public float sprintThreshold;

		public float deadzone;

		public float directionChangeMultiplier;

		public InputActionProperty moveInputSource;

		public InputActionProperty keyboardMoveInput;

		public float stepHeight;

		public bool autoStepUp;

		public CapsuleCollider feetCollider;

		public LayerMask stepLayers;

		public float slopeHold;

		public float maxStandSlope;

		[HideInInspector]
		public Vector2 debugInput;

		[HideInInspector]
		public Vector3 debugWorldDir;

		public Rigidbody rb;

		public Transform directionSource;

		public Transform leftHand;

		public Transform rightHand;

		private Vector2 dvx;

		private Vector3 dvy;

		private float dvz;

		private Vector3 dwa;

		private Vector3 dwb;

		private Vector3 dwc;

		private float knockbackUntil;

		private float sprintUntil;

		private Transform rigRoot;

		private Rigidbody feetBody;

		private readonly RaycastHit[] stepHits;

		public float headMaxForce;

		public float handMaxForce;

		public float eyeLead;

		private Rigidbody headBody;

		private bool headSearched;

		public float maxClimbSlope;

		public string[] walkableNames;

		private static readonly float[] GuardHeights;

		private readonly Dictionary<Collider, bool> looseCache;

		private float liftRemaining;

		private Rigidbody[] rigBodies;

		public Vector3 WishDirection { get; private set; }

		public void AddKnockback(float seconds)
		{
			// Rebuilt from native code (token 0x06000237, RVA 0x310D884)
			var time = Time.time;
			knockbackUntil = (knockbackUntil > (time + seconds) ? knockbackUntil : time + seconds);
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000238, RVA 0x310D8BC)
			if (moveInputSource.action != null) {
				moveInputSource.action.Enable();
			}
			if (keyboardMoveInput.action != null) {
				keyboardMoveInput.action.Enable();
			}
			dvz = walkMaxSpeed;
			if (!(bool)leftHand) return;
			dwa = leftHand.localPosition;
			if (!(bool)rightHand) return;
			dwb = rightHand.localPosition;
		}

		private static void CapDrive(ConfigurableJoint j, float max)
		{
			// Rebuilt from native code (token 0x06000239, RVA 0x310D9D0)
			if (j == null) return;
			JointDrive xDrive = j.xDrive;
			xDrive.maximumForce = max;
			j.xDrive = xDrive;
			JointDrive yDrive = j.yDrive;
			yDrive.maximumForce = max;
			j.yDrive = yDrive;
			JointDrive zDrive = j.zDrive;
			zDrive.maximumForce = max;
			j.zDrive = zDrive;
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x0600023A, RVA 0x310DAEC)
			float num = default;
			Rigidbody attachedRigidbody = default;
			if (this.transform.root == null) {
				autoStepUp = true;
			} else {
				var componentsInChildren = this.transform.root.GetComponentsInChildren<ConfigurableJoint>(true);
				if (componentsInChildren.Length < 1) {
					autoStepUp = true;
				} else {
					var local = 0;
					do {
						var configurableJoint = componentsInChildren[(int)local];
						var text = configurableJoint.name.ToLower();
						if (!text.Contains("head")) {
							if (text.Contains("hand")) {
								num = handMaxForce;
								GrahamVRContinuousMovementPhysics.CapDrive(configurableJoint, num);
							}
						} else {
							num = headMaxForce;
							GrahamVRContinuousMovementPhysics.CapDrive(configurableJoint, num);
						}
						local++;
					} while (local < componentsInChildren.Length);
					autoStepUp = true;
				}
			}
			if (rb != null) {
				rigRoot = rb.transform.root;
			}
			if (!(feetCollider != null || rigRoot == null)) {
				var componentsInChildren2 = rigRoot.GetComponentsInChildren<CapsuleCollider>(true);
				for (int local2 = 0; local2 < componentsInChildren2.Length; local2++) {
					var capsuleCollider = componentsInChildren2[(int)local2];
					if (!(capsuleCollider.isTrigger || capsuleCollider.attachedRigidbody == null)) {
						if (capsuleCollider.attachedRigidbody.name.ToLower().Contains("feet")) {
							feetCollider = capsuleCollider;
							break;
						}
					}
				}
			}
			if (feetCollider == null) {
				attachedRigidbody = null;
				feetBody = attachedRigidbody;
			} else {
				attachedRigidbody = feetCollider.attachedRigidbody;
				feetBody = attachedRigidbody;
			}
			if (rigRoot == null) return;
			var componentsInChildren3 = rigRoot.GetComponentsInChildren<Rigidbody>(true);
			for (int local3 = 0; local3 < componentsInChildren3.Length; local3++) {
				componentsInChildren3[local3].maxDepenetrationVelocity = 3f;
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x0600023B, RVA 0x310DF5C)
			if (moveInputSource.action != null) {
				moveInputSource.action.Disable();
			}
			if (keyboardMoveInput.action == null) return;
			keyboardMoveInput.action.Disable();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600023C, RVA 0x310DFC4)
			dvx = Vector2.zero;
			if (moveInputSource.action != null && moveInputSource.action.enabled) {
				dvx = moveInputSource.action.ReadValue<Vector2>();
			}
			if (keyboardMoveInput.action != null && keyboardMoveInput.action.enabled) {
				Vector2 keys = keyboardMoveInput.action.ReadValue<Vector2>();
				if (keys.sqrMagnitude > dvx.sqrMagnitude) {
					dvx = keys;
				}
			}
			if (debugInput.sqrMagnitude > 0f) {
				dvx = debugInput;
			}
			if (dvx.magnitude < deadzone) {
				dvx = Vector2.zero;
			}
			float left = HandSpeed(XRNode.LeftHand, leftHand, ref dwa);
			float right = HandSpeed(XRNode.RightHand, rightHand, ref dwb);
			if (left > sprintThreshold || right > sprintThreshold) {
				sprintUntil = Time.time + 0.25f;
			}
			dvz = Time.time < sprintUntil ? sprintMaxSpeed : walkMaxSpeed;
		}

		private float HandSpeed(XRNode node, Transform hand, ref Vector3 last)
		{
			// Rebuilt from native code (token 0x0600023D, RVA 0x310E1EC)
			float num;
			Vector3 vector3 = default;
			var deviceAtXRNode = InputDevices.GetDeviceAtXRNode(node);
			if (deviceAtXRNode.isValid) {
				if (deviceAtXRNode.TryGetFeatureValue(UnityEngine.XR.CommonUsages.deviceVelocity, out vector3)) {
					num = Mathf.Sqrt(vector3.x * vector3.x + vector3.y * vector3.y + vector3.z * vector3.z);
					return num;
				}
			}
			if (!(bool)hand) {
				num = 0;
				return num;
			}
			var localPosition = hand.localPosition;
			var local = (localPosition.z - last.z) * (localPosition.z - last.z) + ((localPosition.x - last.x) * (localPosition.x - last.x) + (localPosition.y - last.y) * (localPosition.y - last.y));
			var maxResult = System.Math.Max(Time.deltaTime, 1e-04f);
			var localPosition2 = hand.localPosition;
			last = localPosition2;
			num = Mathf.Sqrt(local) / maxResult;
			return num;
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x0600023E, RVA 0x310E400)
			KeepEyesInHead();
			ApplyLift();
			PropGuard();
			if (!directionSource) return;
			Vector3 forward = directionSource.forward;
			Quaternion yaw = Quaternion.LookRotation(new Vector3(forward.x, 0f, forward.z).normalized, Vector3.up);
			Vector3 input = new Vector3(dvx.x, 0f, dvx.y);
			Vector3 wish = yaw * input;
			if (debugWorldDir.sqrMagnitude > 0f && dvx.sqrMagnitude > 0f) {
				wish = debugWorldDir.normalized * dvx.magnitude;
				input = wish;
			}
			WishDirection = wish.sqrMagnitude > 1e-06f ? wish.normalized : Vector3.zero;
			if (!rb) return;
			if (dvx == Vector2.zero) {
				rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, default(Vector3), drag * Time.fixedDeltaTime);
				HoldOnSlope();
			} else {
				if (!rb) return;
				Vector3 velocity = rb.linearVelocity;
				Vector3 wishDir = wish.normalized;
				Vector3 inputDir = input.sqrMagnitude > 1e-05f ? input.normalized : Vector3.zero;
				Vector3 lastDir = dwc.sqrMagnitude > 1e-05f ? dwc.normalized : Vector3.zero;
				if (Vector3.Dot(inputDir, lastDir) < 0.5f && dwc.sqrMagnitude >= 1e-10f) {
					if (!rb) return;
					Vector3 damped = rb.linearVelocity;
					rb.linearVelocity = new Vector3(damped.x * 0.3f, damped.y, damped.z * 0.3f);
				}
				// Horizontal velocity projected onto the wish direction.
				float wishSqr = wish.magnitude * wish.magnitude;
				Vector3 along = wishSqr >= Mathf.Epsilon ? wish * (velocity.x * wish.x + velocity.z * wish.z) / wishSqr : Vector3.zero;
				float alongSpeed = Vector3.Dot(along, wish) < 0f ? 0f : along.magnitude;
				if (alongSpeed < dvz) {
					if (!rb) return;
					rb.AddForce(wish * acceleration, ForceMode.Acceleration);
				}
				if (!rb) return;
				Vector3 current = rb.linearVelocity;
				float dt = Time.fixedDeltaTime;
				rb.linearVelocity = new Vector3(current.x - dt * ((velocity.x - along.x) * drag), current.y, current.z - dt * ((velocity.z - along.z) * drag));
				dwc = input;
				if (wish.magnitude > 1e-05f && autoStepUp) {
					StepUp(wishDir);
					if (liftRemaining <= 0f) {
						ClimbSlope();
					}
				}
			}
			if (!rb) return;
			Vector3 v = rb.linearVelocity;
			Vector3 flat = new Vector3(v.x, 0f, v.z);
			if (flat.magnitude <= dvz || Time.time < knockbackUntil) return;
			Vector3 capped = flat.normalized * dvz;
			if (!rb) return;
			rb.linearVelocity = new Vector3(capped.x, rb.linearVelocity.y, capped.z);
		}

		private void KeepEyesInHead()
		{
			// Rebuilt from native code (token 0x0600023F, RVA 0x310EE6C)
			if (rb == null || rb.isKinematic || directionSource == null || eyeLead <= 0f) return;
			if (!headSearched) {
				headSearched = true;
				GrahamVRPhysicsRig rig = rigRoot == null ? null : rigRoot.GetComponentInChildren<GrahamVRPhysicsRig>();
				headBody = rig == null || rig.HeadJoint == null ? null : rig.HeadJoint.GetComponent<Rigidbody>();
			}
			if (headBody == null || headBody.isKinematic) return;
			Vector3 offset = directionSource.position + (rb.position - rb.transform.position) - headBody.position;
			offset.y = 0f;
			float limit = eyeLead * Mathf.Max(rb.transform.lossyScale.y, 0.25f);
			float distance = offset.magnitude;
			if (distance <= limit) return;
			Vector3 dir = offset / distance;
			rb.position -= dir * (distance - limit);
			Vector3 velocity = rb.linearVelocity;
			float into = Vector3.Dot(dir, velocity);
			if (into > 0f) {
				rb.linearVelocity = velocity - dir * into;
			}
		}

		private void StepUp(Vector3 dir)
		{
			// Rebuilt from native code (token 0x06000240, RVA 0x3110098)
			if (feetCollider == null || rb == null || stepHeight <= 0.01f) return;
			Vector3 scale = feetCollider.transform.lossyScale;
			float maxStep = Mathf.Max(stepHeight, scale.x * 0.4f);
			float radius = feetCollider.radius;
			Bounds bounds = feetCollider.bounds;
			if (dir.x * dir.x + dir.z * dir.z < 1e-06f) return;
			Vector3 foot = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
			Vector3 flat = new Vector3(dir.x, 0f, dir.z).normalized;
			if (liftRemaining > 0f) return;
			float r = scale.x * radius;
			if (!Cast(foot + Vector3.up * (r + 0.02f), r * 0.9f, Vector3.down, r * 0.2f + 0.08f, out _)) return;
			Vector3 shin = foot + Vector3.up * Mathf.Min(r, maxStep * 0.5f + 0.01f);
			if (!Cast(shin - flat * 0.02f, r * 0.85f, flat, 0.2f, out RaycastHit wall)) return;
			if (Loose(wall)) return;
			if (wall.normal.y > 0.7f) return;
			Vector3 probe = new Vector3(wall.point.x, maxStep + foot.y + 0.05f, wall.point.z) + flat * (r * 0.6f + 0.05f);
			if (!Cast(probe, 0.03f, Vector3.down, maxStep + 0.05f, out RaycastHit ledge)) return;
			if (Loose(ledge)) return;
			if (ledge.normal.y < 0.7f) return;
			float rise = ledge.point.y - foot.y;
			if (rise < 0.04f || rise > maxStep) return;
			if (Cast(foot + Vector3.up * (r + rise + 0.03f) - flat * 0.02f, r * 0.85f, flat, 0.15f, out _)) return;
			if (headBody != null && Cast(headBody.position, scale.x * 0.12f, Vector3.up, rise + 0.05f, out RaycastHit ceiling) && ceiling.normal.y < -0.3f) return;
			liftRemaining = rise + 0.01f;
		}

		private void ClimbSlope()
		{
			// Rebuilt from native code (token 0x06000241, RVA 0x3110658)
			if (feetCollider == null || rb == null) return;
			float radius = feetCollider.radius;
			Vector3 scale = feetCollider.transform.lossyScale;
			Bounds bounds = feetCollider.bounds;
			float r = radius * scale.x;
			Vector3 foot = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
			if (!Cast(foot + Vector3.up * (r + 0.02f), r * 0.9f, Vector3.down, r * 0.2f + 0.1f, out RaycastHit hit)) return;
			float slope = Vector3.Angle(hit.normal, Vector3.up);
			if (slope < 3f || slope > maxClimbSlope) return;
			if (Loose(hit)) return;
			Vector3 n = hit.normal;
			Vector3 gravity = Physics.gravity;
			Vector3 downhill = gravity - n * Vector3.Dot(n, gravity);
			Assist(rb, downhill, n);
			if (feetBody == null || feetBody == rb) return;
			Assist(feetBody, downhill, n);
		}

		private static void Assist(Rigidbody body, Vector3 downhill, Vector3 n)
		{
			// Rebuilt from native code (token 0x06000242, RVA 0x3111098)
			if (body.useGravity) {
				body.AddForce(-downhill, ForceMode.Acceleration);
			}
			var linearVelocity = body.linearVelocity;
			if (Mathf.Sqrt(linearVelocity.x * linearVelocity.x + linearVelocity.z * linearVelocity.z) < 0.05f) return;
			float num;
			float num2;
			float num3;
			if (n.z * n.z + (n.x * n.x + n.y * n.y) < Mathf.Epsilon) {
				num = linearVelocity.x * linearVelocity.x;
				num2 = 0;
				num3 = linearVelocity.z * linearVelocity.z;
			} else {
				num = (linearVelocity.x - n.x * (n.z * linearVelocity.z + (n.y * 0 + n.x * linearVelocity.x)) / (n.z * n.z + (n.x * n.x + n.y * n.y))) * (linearVelocity.x - n.x * (n.z * linearVelocity.z + (n.y * 0 + n.x * linearVelocity.x)) / (n.z * n.z + (n.x * n.x + n.y * n.y)));
				num2 = 0 - n.y * (n.z * linearVelocity.z + (n.y * 0 + n.x * linearVelocity.x)) / (n.z * n.z + (n.x * n.x + n.y * n.y));
				num3 = (linearVelocity.z - n.z * (n.z * linearVelocity.z + (n.y * 0 + n.x * linearVelocity.x)) / (n.z * n.z + (n.x * n.x + n.y * n.y))) * (linearVelocity.z - n.z * (n.z * linearVelocity.z + (n.y * 0 + n.x * linearVelocity.x)) / (n.z * n.z + (n.x * n.x + n.y * n.y)));
			}
			float y;
			if (!(num + num2 * num2 + num3 < 1e-06f)) {
				if (!(Mathf.Sqrt(num + num2 * num2 + num3) > 1e-05f)) {
					y = Vector3.zero.y;
				} else {
					y = num2 / Mathf.Sqrt(num + num2 * num2 + num3);
				}
				if (!(Mathf.Sqrt(linearVelocity.x * linearVelocity.x + linearVelocity.z * linearVelocity.z) * y > 0) || !(linearVelocity.y < Mathf.Sqrt(linearVelocity.x * linearVelocity.x + linearVelocity.z * linearVelocity.z) * y)) {
					return;
				}
				body.linearVelocity = new Vector3(linearVelocity.x, Mathf.Sqrt(linearVelocity.x * linearVelocity.x + linearVelocity.z * linearVelocity.z) * y, linearVelocity.z);
			}
		}

		private void PropGuard()
		{
			// Rebuilt from native code (token 0x06000243, RVA 0x310F3FC)
			if (feetCollider == null || rb == null) return;
			float r = feetCollider.radius * feetCollider.transform.lossyScale.x;
			Bounds bounds = feetCollider.bounds;
			Vector3 foot = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
			if (Cast(foot + Vector3.up * (r + 0.02f), r * 0.9f, Vector3.down, r * 0.2f + 0.1f, out RaycastHit ground) && ground.rigidbody == null && ground.normal.y > 0.5f && Loose(ground)) {
				Vector3 away = new Vector3(foot.x - ground.collider.bounds.center.x, 0f, foot.z - ground.collider.bounds.center.z);
				if (away.sqrMagnitude < 1e-04f) {
					away = Vector3.right;
				}
				away.Normalize();
				Nudge(rb, away);
				if (feetBody != null && feetBody != rb) {
					Nudge(feetBody, away);
				}
				return;
			}
			Vector3 flat = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
			if (flat.sqrMagnitude < 0.01f) return;
			Vector3 dir = flat.normalized;
			float scale = feetCollider.transform.lossyScale.x;
			foreach (float height in GuardHeights) {
				Vector3 from = foot + Vector3.up * (r + scale * height) - dir * 0.02f;
				if (Cast(from, r * 1.1f, dir, 0.2f, out RaycastHit wall) && wall.rigidbody == null && Loose(wall)) {
					Vector3 n = new Vector3(wall.normal.x, 0f, wall.normal.z);
					if (n.sqrMagnitude < 1e-04f) {
						n = -dir;
					}
					n.Normalize();
					Block(rb, n);
					if (feetBody != null && feetBody != rb) {
						Block(feetBody, n);
					}
					return;
				}
			}
		}

		private static void Nudge(Rigidbody body, Vector3 away)
		{
			// Rebuilt from native code (token 0x06000244, RVA 0x3111314)
			var linearVelocity = body.linearVelocity;
			body.linearVelocity = new Vector3(away.x * 2.5f, (linearVelocity.y > 0 ? 0 : linearVelocity.y), away.z * 2.5f);
		}

		private static void Block(Rigidbody body, Vector3 n)
		{
			// Rebuilt from native code (token 0x06000245, RVA 0x3111364)
			var linearVelocity = body.linearVelocity;
			body.linearVelocity = new Vector3(linearVelocity.x - (n.z * linearVelocity.z + (n.y * 0 + n.x * linearVelocity.x) < 0 ? n.x * (n.z * linearVelocity.z + (n.y * 0 + n.x * linearVelocity.x)) : 0), (linearVelocity.y > 0 ? 0 : linearVelocity.y), linearVelocity.z - (n.z * linearVelocity.z + (n.y * 0 + n.x * linearVelocity.x) < 0 ? n.z * (n.z * linearVelocity.z + (n.y * 0 + n.x * linearVelocity.x)) : 0));
		}

		private bool Loose(RaycastHit hit)
		{
			// Rebuilt from native code (token 0x06000246, RVA 0x3110E0C)
			if (hit.rigidbody != null) return true;
			Collider col = hit.collider;
			if (col == null) return true;
			if (looseCache.TryGetValue(col, out bool cached)) return cached;
			bool loose = true;
			Transform t = col.transform;
			while (t != null) {
				string name = t.name.ToLowerInvariant();
				bool walkable = false;
				foreach (string part in walkableNames) {
					if (name.Contains(part)) {
						walkable = true;
						break;
					}
				}
				if (walkable) {
					loose = false;
					break;
				}
				if (t == rigRoot) break;
				t = t.parent;
			}
			if (looseCache.Count > 2048) {
				looseCache.Clear();
			}
			looseCache[col] = loose;
			return loose;
		}

		private void ApplyLift()
		{
			// Rebuilt from native code (token 0x06000247, RVA 0x310F1E8)
			if (liftRemaining <= 0) return;
			Rigidbody[] rigidbodyArray;
			if (rigBodies != null) {
				rigidbodyArray = rigBodies;
			} else {
				if (rigRoot != null) {
					rigBodies = rigRoot.GetComponentsInChildren<Rigidbody>(true);
				}
				var rigidbodyArray2 = rigBodies;
				if (rigidbodyArray2 == null) {
					liftRemaining = 0f;
					return;
				}
				rigidbodyArray = rigidbodyArray2;
			}
			var minResult = System.Math.Min(liftRemaining, 0.06f);
			liftRemaining = liftRemaining - minResult;
			if (rigidbodyArray.Length < 1) return;
			var local = 0;
			var num = rigidbodyArray.Length & 0xFFFFFFFF;
			while (true) {
				var rigidbody = rigidbodyArray[local];
				if (!(rigidbody == null || rigidbody.isKinematic)) {
					var position = rigidbody.position;
					rigidbody.position = new Vector3(position.x + minResult * Vector3.up.x, position.y + minResult * Vector3.up.y, position.z + minResult * Vector3.up.z);
					var linearVelocity = rigidbody.linearVelocity;
					if (!(!(linearVelocity.y < 0))) {
						rigidbody.linearVelocity = new Vector3(linearVelocity.x, 0, linearVelocity.z);
					}
				}
				if (local + 1 < (int)rigidbodyArray.Length) {
					local++;
					num = rigidbodyArray.Length;
					continue;
				}
				break;
			}
		}

		private static void Lift(Rigidbody body, float vy)
		{
			// Rebuilt from native code (token 0x06000248, RVA 0x31113E4)
			var linearVelocity = body.linearVelocity;
			if (!(linearVelocity.y < vy)) return;
			body.linearVelocity = new Vector3(linearVelocity.x, vy, linearVelocity.z);
		}

		private void HoldOnSlope()
		{
			// Rebuilt from native code (token 0x06000249, RVA 0x310FBAC)
			if (slopeHold <= 0) return;
			if (feetCollider == null) return;
			if (rb == null) return;
			var radius = feetCollider.radius;
			var lossyScale = feetCollider.transform.lossyScale;
			var bounds = feetCollider.bounds;
			if (!Cast(new Vector3(bounds.center.x + (radius * lossyScale.x + 0.02f) * Vector3.up.x, bounds.center.y - bounds.extents.y + (radius * lossyScale.x + 0.02f) * Vector3.up.y, bounds.center.z + (radius * lossyScale.x + 0.02f) * Vector3.up.z), radius * lossyScale.x * 0.9f, Vector3.down, radius * lossyScale.x * 0.2f + 0.08f, out var raycastHit)) return;
			var normal = raycastHit.normal;
			var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
			if (Mathf.Sqrt((normal.z * normal.z + (normal.x * normal.x + normal.y * normal.y)) * local) < 1e-15f) return;
			var local2 = (normal.z * Vector3.up.z + (normal.x * Vector3.up.x + normal.y * Vector3.up.y)) / Mathf.Sqrt((normal.z * normal.z + (normal.x * normal.x + normal.y * normal.y)) * local);
			var num = System.Math.Acos((double)(local2 < -1f ? -1f : (local2 > 1f ? 1f : local2)));
			if ((float)num * 57.29578f < 3f) return;
			if ((float)num * 57.29578f > maxStandSlope) return;
			if (raycastHit.rigidbody != null) {
				if (!raycastHit.rigidbody.isKinematic) return;
			}
			var normal2 = raycastHit.normal;
			var gravity = Physics.gravity;
			var fixedDeltaTime = Time.fixedDeltaTime;
			var local3 = ((slopeHold * fixedDeltaTime) < 0 ? 0 : (slopeHold * fixedDeltaTime > 1f ? 1f : slopeHold * fixedDeltaTime));
			GrahamVRContinuousMovementPhysics.Hold(rb, new Vector3(gravity.x - normal2.x * (normal2.z * gravity.z + (normal2.x * gravity.x + normal2.y * gravity.y)), gravity.y - normal2.y * (normal2.z * gravity.z + (normal2.x * gravity.x + normal2.y * gravity.y)), gravity.z - normal2.z * (normal2.z * gravity.z + (normal2.x * gravity.x + normal2.y * gravity.y))), normal2, local3);
			if (feetBody == null) return;
			if (feetBody == rb) return;
			GrahamVRContinuousMovementPhysics.Hold(feetBody, new Vector3(gravity.x - normal2.x * (normal2.z * gravity.z + (normal2.x * gravity.x + normal2.y * gravity.y)), gravity.y - normal2.y * (normal2.z * gravity.z + (normal2.x * gravity.x + normal2.y * gravity.y)), gravity.z - normal2.z * (normal2.z * gravity.z + (normal2.x * gravity.x + normal2.y * gravity.y))), normal2, local3);
		}

		private static void Hold(Rigidbody body, Vector3 downhill, Vector3 n, float k)
		{
			// Rebuilt from native code (token 0x0600024A, RVA 0x3111430)
			if (body.useGravity) {
				body.AddForce(-downhill, ForceMode.Acceleration);
			}
			var linearVelocity = body.linearVelocity;
			body.linearVelocity = new Vector3(linearVelocity.x - (linearVelocity.x - n.x * (n.z * linearVelocity.z + (n.x * linearVelocity.x + n.y * linearVelocity.y))) * k, linearVelocity.y - (linearVelocity.y - n.y * (n.z * linearVelocity.z + (n.x * linearVelocity.x + n.y * linearVelocity.y))) * k, linearVelocity.z - (linearVelocity.z - n.z * (n.z * linearVelocity.z + (n.x * linearVelocity.x + n.y * linearVelocity.y))) * k);
		}

		private bool Cast(Vector3 from, float radius, Vector3 dir, float dist, out RaycastHit hit)
		{
			// Rebuilt from native code (token 0x0600024B, RVA 0x3110AD4)
			hit = default(RaycastHit);
			int count = Physics.SphereCastNonAlloc(from, radius, dir, stepHits, dist, stepLayers, QueryTriggerInteraction.Ignore);
			if (count < 1) return false;
			float best = float.MaxValue;
			for (int i = 0; i < count; i++) {
				RaycastHit h = stepHits[i];
				Collider col = h.collider;
				if (col == null) continue;
				if (rigRoot != null && col.transform.IsChildOf(rigRoot)) continue;
				if (h.distance <= 0f && h.point == Vector3.zero) continue;
				if (!(h.distance < best)) continue;
				best = h.distance;
				hit = h;
			}
			return best < float.MaxValue;
		}

		public GrahamVRContinuousMovementPhysics()
		{
			// Rebuilt from native code (token 0x0600024C, RVA 0x3111504)
			autoStepUp = true;
			stepHeight = 0.3f;
			stepLayers = (LayerMask)(-1);
			slopeHold = 8f; maxStandSlope = 45f;
			stepHits = new UnityEngine.RaycastHit[16];
			headMaxForce = 1500f;
			handMaxForce = 1500f; eyeLead = 0.1f;
			maxClimbSlope = 55f;
			walkableNames = new string[] { "map", "floor", "stair", "ramp", "terrain", "ground", "level", "world" };
			looseCache = new Dictionary<Collider, bool>();
		}

		static GrahamVRContinuousMovementPhysics()
		{
			// Rebuilt from native code (token 0x0600024D, RVA 0x31117E4)
			GrahamVRContinuousMovementPhysics.GuardHeights = new float[] { 0f, 0.3f, 0.6f, 0.9f, 1.2f };
		}
	}
}
