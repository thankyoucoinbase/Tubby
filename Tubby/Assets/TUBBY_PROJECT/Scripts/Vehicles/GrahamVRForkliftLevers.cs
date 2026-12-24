using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR
{
	[RequireComponent(typeof(GrahamVRForklift))]
	public class GrahamVRForkliftLevers : MonoBehaviour
	{
		private class Lever
		{
			public Transform pivot;

			public Transform knob;

			public Transform glowInner;

			public Transform glowOuter;

			public Renderer knobR;

			public Renderer innerR;

			public Renderer outerR;

			public Light light;

			public Color color;

			public float angle;

			public float highlight;

			public GrahamVRGrabPhysics holder;

			public int lastTick;

			public float Value(float max)
			{
				// Rebuilt from native code (token 0x0600060A, RVA 0x3185C30)
				float num;
				if (Mathf.Abs(angle / max) < 0.12f) {
					num = 0;
				} else {
					num = (angle / max - (!(angle / max >= 0) ? -0.12f : 0.12f)) / 0.88f;
				}
				return num;
			}
		}

		public Vector3 liftLeverOffset;

		public Vector3 tiltLeverOffset;

		public bool sideShiftLever;

		public Vector3 shiftLeverOffset;

		[HideInInspector]
		public float leverLength;

		[Header("Dash placement (levers stand on the dash beside the steering column)")]
		public float dashSideOffset;

		public float dashBack;

		public float stickLength;

		public bool manualPlacement;

		public float restLean;

		public float maxAngle;

		public float grabRadius;

		public float highlightRadius;

		public Color knobColor;

		public Color liftColor;

		public Color tiltColor;

		public Color shiftColor;

		private GrahamVRForklift fork;

		private Lever lift;

		private Lever tilt;

		private Lever shift;

		private GrahamVRGrabPhysics[] hands;

		private float nextHandSearch;

		private float prevLift;

		private float prevTilt;

		private float prevShift;

		private static Material glowMat;

		private void Awake()
		{
			// Rebuilt from native code (token 0x060005FA, RVA 0x3183E98)
			fork = GetComponent<GrahamVRForklift>();
			leverLength = stickLength;
			Transform transform;
			if (fork.driverSeat == null) {
				transform = this.transform;
			} else {
				transform = fork.driverSeat;
			}
			lift = Build("Lift Lever", transform, liftLeverOffset, liftColor);
			tilt = Build("Tilt Lever", transform, tiltLeverOffset, tiltColor);
			shift = Build("Side Shift Lever", transform, shiftLeverOffset, shiftColor);
			shift.pivot.gameObject.SetActive(sideShiftLever);
			var grahamVRForklift = fork;
			prevLift = fork.ForkLift;
			prevTilt = fork.ForkTilt;
			prevShift = grahamVRForklift.ForkShift;
		}

		private Lever Build(string n, Transform seat, Vector3 offset, Color col)
		{
			// Rebuilt from native code (token 0x060005FB, RVA 0x3184084)
			if (GrahamVRForkliftLevers.glowMat == null) {
				GrahamVRForkliftLevers.glowMat = new Material(Shader.Find("Sprites/Default"));
			}
			var lever = new Lever();
			lever.color = col;
			lever.pivot = new GameObject(n).transform;
			lever.pivot.SetParent(this.transform, false);
			var pivot = lever.pivot;
			float num;
			float num2;
			float num3;
			if (manualPlacement || fork.steeringWheel == null) {
				var position = seat.position;
				var right = this.transform.right;
				var up = this.transform.up;
				var forward = this.transform.forward;
				num = position.x + offset.x * right.x + offset.y * up.x + offset.z * forward.x;
				num2 = position.y + offset.x * right.y + offset.y * up.y + offset.z * forward.y;
				num3 = position.z + offset.x * right.z + offset.y * up.z + offset.z * forward.z;
			} else {
				var vector3 = OnDash((!(offset.x >= 0) ? -1f : 1f));
				num = vector3.x;
				num2 = vector3.y;
				num3 = vector3.z;
			}
			pivot.position = new Vector3(num, num2, num3);
			lever.pivot.rotation = this.transform.rotation;
			GrahamVRForkliftLevers.Prim(PrimitiveType.Cylinder, lever.pivot, Vector3.zero, new Vector3(0.06f, 0.015f, 0.06f), new Color(0.08f, 0.08f, 0.08f, 1f)).name = "Boot";
			GrahamVRForkliftLevers.Prim(PrimitiveType.Cylinder, lever.pivot, new Vector3(Vector3.up.x * leverLength * 0.5f, Vector3.up.y * leverLength * 0.5f, Vector3.up.z * leverLength * 0.5f), new Vector3(0.018f, leverLength * 0.5f, 0.018f), new Color(0.15f, 0.15f, 0.15f, 1f)).name = "Shaft";
			lever.knob = GrahamVRForkliftLevers.Prim(PrimitiveType.Sphere, lever.pivot, new Vector3(Vector3.up.x * leverLength, Vector3.up.y * leverLength, Vector3.up.z * leverLength), new Vector3(0.065f, 0.075f, 0.065f), knobColor).transform;
			lever.knob.name = "Knob";
			lever.knobR = lever.knob.GetComponent<Renderer>();
			lever.glowInner = GrahamVRForkliftLevers.Prim(PrimitiveType.Sphere, lever.knob, Vector3.zero, new Vector3(Vector3.one.x * 1.5f, Vector3.one.y * 1.5f, Vector3.one.z * 1.5f), new Color(0f, 0f, 0f, 0f)).transform;
			lever.glowOuter = GrahamVRForkliftLevers.Prim(PrimitiveType.Sphere, lever.knob, Vector3.zero, new Vector3(Vector3.one.x * 2.4f, Vector3.one.y * 2.4f, Vector3.one.z * 2.4f), new Color(0f, 0f, 0f, 0f)).transform;
			lever.innerR = lever.glowInner.GetComponent<Renderer>();
			lever.outerR = lever.glowOuter.GetComponent<Renderer>();
			var innerR = lever.innerR;
			lever.outerR.enabled = false;
			innerR.enabled = false;
			lever.light = lever.knob.gameObject.AddComponent<Light>();
			lever.light.type = LightType.Point;
			lever.light.color = col;
			lever.light.range = 0.8f;
			lever.light.intensity = 0;
			lever.light.shadows = LightShadows.None;
			lever.light.enabled = false;
			return lever;
		}

		private Vector3 OnDash(float side)
		{
			// Rebuilt from native code (token 0x060005FC, RVA 0x31848FC)
			Vector3 wheel = transform.InverseTransformPoint(fork.steeringWheel.position);
			float seatZ = fork.driverSeat != null ? transform.InverseTransformPoint(fork.driverSeat.position).z : Vector3.zero.z;
			Vector3 from = transform.TransformPoint(new Vector3(wheel.x + dashSideOffset * side, wheel.y + 0.3f, wheel.z + (seatZ - wheel.z >= 0f ? dashBack : -dashBack)));
			Vector3 up = transform.up;
			RaycastHit[] hits = Physics.RaycastAll(from, -transform.up, 1.5f, -1, QueryTriggerInteraction.Ignore);
			Vector3 best = from - up * 0.45f;
			float bestDistance = float.MaxValue;
			foreach (RaycastHit hit in hits) {
				Transform root = hit.collider.transform.root;
				if (root != transform.root && root.name != name + " (Mesh Collision)") continue;
				if (hit.collider is WheelCollider) continue;
				if (hit.collider.transform.IsChildOf(fork.steeringWheel)) continue;
				if (hit.distance < bestDistance) {
					bestDistance = hit.distance;
					best = hit.point;
				}
			}
			return best;
		}

		private static GameObject Prim(PrimitiveType t, Transform parent, Vector3 localPos, Vector3 localScale, Color c)
		{
			// Rebuilt from native code (token 0x060005FD, RVA 0x3184D70)
			var primitive = GameObject.CreatePrimitive(t);
			Object.Destroy(primitive.GetComponent<Collider>());
			primitive.transform.SetParent(parent, false);
			primitive.transform.localPosition = localPos;
			primitive.transform.localScale = localScale;
			var renderer = primitive.GetComponent<Renderer>();
			renderer.sharedMaterial = GrahamVRForkliftLevers.glowMat;
			renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			var materialPropertyBlock = new MaterialPropertyBlock();
			materialPropertyBlock.SetColor("_Color", c);
			renderer.SetPropertyBlock(materialPropertyBlock);
			return primitive;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060005FE, RVA 0x3184F70)
			float num;
			float num2;
			float num3;
			if (!fork.Dead) {
				if (!fork.LocalDriving || fork.Climbing) {
					var grahamVRForklift = fork;
					grahamVRForklift.leverLift = 0f;
					grahamVRForklift.leverTilt = 0f;
					grahamVRForklift.leverShift = 0f;
					shift.holder = null;
					tilt.holder = null;
					lift.holder = null;
					var deltaTime = Time.deltaTime;
					var local = maxAngle * (((fork.ForkShift - prevShift) / System.Math.Max(deltaTime, 1e-04f) + (fork.ForkShift - prevShift) / System.Math.Max(deltaTime, 1e-04f)) < -1f ? -1f : ((fork.ForkShift - prevShift) / System.Math.Max(deltaTime, 1e-04f) + (fork.ForkShift - prevShift) / System.Math.Max(deltaTime, 1e-04f) > 1f ? 1f : (fork.ForkShift - prevShift) / System.Math.Max(deltaTime, 1e-04f) + (fork.ForkShift - prevShift) / System.Math.Max(deltaTime, 1e-04f)));
					var local2 = ((System.Math.Max(deltaTime, 1e-04f) * 10f) < 0 ? 0 : (System.Math.Max(deltaTime, 1e-04f) * 10f > 1f ? 1f : System.Math.Max(deltaTime, 1e-04f) * 10f)) * (local - shift.angle);
					shift.angle = shift.angle + local2;
					shift.highlight = (!(Mathf.Abs(0 - shift.highlight) <= System.Math.Max(deltaTime, 1e-04f) * 4f) ? shift.highlight + (!(0 - shift.highlight >= 0) ? -(System.Math.Max(deltaTime, 1e-04f) * 4f) : System.Math.Max(deltaTime, 1e-04f) * 4f) : 0);
					var local3 = (((fork.ForkLift - prevLift) / System.Math.Max(deltaTime, 1e-04f) * 3f) < -1f ? -1f : ((fork.ForkLift - prevLift) / System.Math.Max(deltaTime, 1e-04f) * 3f > 1f ? 1f : (fork.ForkLift - prevLift) / System.Math.Max(deltaTime, 1e-04f) * 3f)) * maxAngle;
					var local4 = ((System.Math.Max(deltaTime, 1e-04f) * 10f) < 0 ? 0 : (System.Math.Max(deltaTime, 1e-04f) * 10f > 1f ? 1f : System.Math.Max(deltaTime, 1e-04f) * 10f)) * (local3 - lift.angle);
					lift.angle = lift.angle + local4;
					var local5 = (((fork.ForkTilt - prevTilt) / System.Math.Max(deltaTime, 1e-04f) + (fork.ForkTilt - prevTilt) / System.Math.Max(deltaTime, 1e-04f)) < -1f ? -1f : ((fork.ForkTilt - prevTilt) / System.Math.Max(deltaTime, 1e-04f) + (fork.ForkTilt - prevTilt) / System.Math.Max(deltaTime, 1e-04f) > 1f ? 1f : (fork.ForkTilt - prevTilt) / System.Math.Max(deltaTime, 1e-04f) + (fork.ForkTilt - prevTilt) / System.Math.Max(deltaTime, 1e-04f))) * maxAngle;
					var local6 = ((System.Math.Max(deltaTime, 1e-04f) * 10f) < 0 ? 0 : (System.Math.Max(deltaTime, 1e-04f) * 10f > 1f ? 1f : System.Math.Max(deltaTime, 1e-04f) * 10f)) * (local5 - tilt.angle);
					lift.highlight = (!(Mathf.Abs(0 - lift.highlight) <= System.Math.Max(deltaTime, 1e-04f) * 4f) ? lift.highlight + (!(0 - lift.highlight >= 0) ? -(System.Math.Max(deltaTime, 1e-04f) * 4f) : System.Math.Max(deltaTime, 1e-04f) * 4f) : 0);
					tilt.angle = tilt.angle + local6;
					tilt.highlight = (!(Mathf.Abs(0 - tilt.highlight) <= System.Math.Max(deltaTime, 1e-04f) * 4f) ? tilt.highlight + (!(0 - tilt.highlight >= 0) ? -(System.Math.Max(deltaTime, 1e-04f) * 4f) : System.Math.Max(deltaTime, 1e-04f) * 4f) : 0);
				} else {
					FindHands();
					Drive(lift);
					Drive(tilt);
					if (sideShiftLever) {
						Drive(shift);
					}
					if (Mathf.Abs(lift.angle / maxAngle) < 0.12f) {
						num = 0;
					} else {
						num = (lift.angle / maxAngle - (!(lift.angle / maxAngle >= 0) ? -0.12f : 0.12f)) / 0.88f;
					}
					if (Mathf.Abs(tilt.angle / maxAngle) < 0.12f) {
						num2 = 0;
					} else {
						num2 = (tilt.angle / maxAngle - (!(tilt.angle / maxAngle >= 0) ? -0.12f : 0.12f)) / 0.88f;
					}
					if (Mathf.Abs(shift.angle / maxAngle) < 0.12f) {
						num3 = 0;
					} else {
						num3 = (shift.angle / maxAngle - (!(shift.angle / maxAngle >= 0) ? -0.12f : 0.12f)) / 0.88f;
					}
					fork.leverLift = num;
					fork.leverTilt = num2;
					fork.leverShift = num3;
				}
				var lever = lift;
				var grahamVRForklift2 = fork;
				prevLift = fork.ForkLift;
				prevTilt = fork.ForkTilt;
				prevShift = grahamVRForklift2.ForkShift;
				Pose(lever);
				Pose(tilt);
				Pose(shift);
				return;
			}
			var grahamVRForklift3 = fork;
			grahamVRForklift3.leverLift = 0f;
			grahamVRForklift3.leverTilt = 0f;
			grahamVRForklift3.leverShift = 0f;
		}

		private void SetValues(float l, float t, float s)
		{
			// Rebuilt from native code (token 0x060005FF, RVA 0x31852E8)
			fork.leverLift = l;
			fork.leverTilt = t;
			fork.leverShift = s;
		}

		private bool HeldByOther(Lever l, GrahamVRGrabPhysics h)
		{
			// Rebuilt from native code (token 0x06000600, RVA 0x3186164)
			bool flag;
			if ((lift == l || !(lift.holder == h)) && (tilt == l || !(tilt.holder == h))) {
				if (shift == l) {
					flag = false;
				} else {
					return shift.holder == h;
				}
			} else {
				flag = true;
			}
			return flag;
		}

		private void Drive(Lever l)
		{
			// Rebuilt from native code (token 0x06000601, RVA 0x3185544)
			if (l.holder != null) {
				if (GrahamVRForkliftLevers.Grip(l.holder) < 0.35f) {
					GrahamVRForkliftLevers.Haptic(l.holder, 0.1f, 0.03f);
					l.holder = null;
				} else {
					var position = l.holder.transform.position;
					var position2 = l.knob.position;
					if (!(!(Mathf.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > (grabRadius * 3f)))) {
						GrahamVRForkliftLevers.Haptic(l.holder, 0.1f, 0.03f);
						l.holder = null;
					}
				}
			}
			var grahamVRGrabPhysicsArray = hands;
			float num;
			GrahamVRGrabPhysics grahamVRGrabPhysics;
			float num2;
			GrahamVRGrabPhysics grahamVRGrabPhysics2;
			if (grahamVRGrabPhysicsArray.Length < 1) {
				num2 = 99f;
				grahamVRGrabPhysics2 = null;
			} else {
				var num5 = 99f;
				GrahamVRGrabPhysics grahamVRGrabPhysics3 = null;
				var local2 = 0;
				var num6 = grahamVRGrabPhysicsArray.Length & 0xFFFFFFFF;
				while (true) {
					var grahamVRGrabPhysics4 = grahamVRGrabPhysicsArray[local2];
					if (grahamVRGrabPhysics4 == null) {
						num = num5;
						grahamVRGrabPhysics = grahamVRGrabPhysics3;
					} else if (HeldByOther(l, grahamVRGrabPhysics4)) {
						num = num5;
						grahamVRGrabPhysics = grahamVRGrabPhysics3;
					} else {
						var position3 = grahamVRGrabPhysics4.transform.position;
						var position4 = l.knob.position;
						var local3 = (position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + (position3.y - position4.y) * (position3.y - position4.y));
						if (!(Mathf.Sqrt(local3) < num5)) {
							num = num5;
							grahamVRGrabPhysics = grahamVRGrabPhysics3;
						} else {
							num = Mathf.Sqrt(local3);
							grahamVRGrabPhysics = grahamVRGrabPhysics4;
						}
					}
					if (local2 + 1 < (int)grahamVRGrabPhysicsArray.Length) {
						num5 = num;
						grahamVRGrabPhysics3 = grahamVRGrabPhysics;
						local2++;
						num6 = grahamVRGrabPhysicsArray.Length;
						continue;
					}
					break;
				}
				num2 = num;
				grahamVRGrabPhysics2 = grahamVRGrabPhysics;
			}
			if (!(l.holder != null || grahamVRGrabPhysics2 == null || !(num2 < grabRadius) || !(GrahamVRForkliftLevers.Grip(grahamVRGrabPhysics2) > 0.6f))) {
				l.holder = grahamVRGrabPhysics2;
				GrahamVRForkliftLevers.Haptic(grahamVRGrabPhysics2, 0.5f, 0.06f);
				l.lastTick = 0;
			}
			double local;
			double num3;
			if (l.holder == null) {
				var angle = l.angle;
				var deltaTime = Time.deltaTime;
				l.angle = (!(Mathf.Abs(0 - angle) <= deltaTime * 160f) ? angle + (!(0 - angle >= 0) ? -(deltaTime * 160f) : deltaTime * 160f) : 0);
			} else {
				var position5 = l.holder.transform.position;
				var position6 = l.pivot.position;
				var vector3 = this.transform.InverseTransformDirection(new Vector3(position5.x - position6.x, position5.y - position6.y, position5.z - position6.z));
				var num7 = Mathf.Atan2(-vector3.z, (vector3.y < 0.05f ? 0.05f : vector3.y));
				var num8 = Mathf.Exp(Time.deltaTime * -25f);
				var local4 = ((num7 * 57.29578f - restLean) < -maxAngle ? -maxAngle : (num7 * 57.29578f - restLean > maxAngle ? maxAngle : num7 * 57.29578f - restLean)) - l.angle;
				var local5 = (l.angle + local4 * ((1f - num8) < 0 ? 0 : (1f - num8 > 1f ? 1f : 1f - num8))) / maxAngle;
				l.angle = l.angle + local4 * ((1f - num8) < 0 ? 0 : (1f - num8 > 1f ? 1f : 1f - num8));
				var num9 = (double)(local5 * 4f);
				var num10 = System.Math.Truncate(num9);
				var num11 = num9 - System.Math.Truncate(num9);
				if (local5 * 4f >= 0) {
					if (num11 != 0.5) {
						num3 = System.Math.Floor((double)(local5 * 4f) + 0.5);
					} else {
						local = 1.0;
						num3 = (((long)num10 & 1) == 0 ? num10 : num10 + local);
					}
				} else if (num11 != -0.5) {
					num3 = System.Math.Ceiling((double)(local5 * 4f) + -0.5);
				} else {
					local = -1.0;
					num3 = (((long)num10 & 1) == 0 ? num10 : num10 + local);
				}
				if (!((num3 == double.PositiveInfinity ? -0x80000000 : (int)num3) == l.lastTick)) {
					l.lastTick = (num3 == double.PositiveInfinity ? -0x80000000 : (int)num3);
					GrahamVRForkliftLevers.Haptic(l.holder, (((num3 == double.PositiveInfinity ? -0x80000000 : (int)num3) < 0 ? -(num3 == double.PositiveInfinity ? -0x80000000 : (int)num3) : (num3 == double.PositiveInfinity ? -0x80000000 : (int)num3)) == 4 ? 0.45f : 0.15f), 0.02f);
				}
			}
			float num4;
			if (l.holder != null) {
				num4 = 1f;
				var deltaTime2 = Time.deltaTime;
				l.highlight = (!(Mathf.Abs(num4 - l.highlight) <= deltaTime2 * 6f) ? l.highlight + (!(num4 - l.highlight >= 0) ? -(deltaTime2 * 6f) : deltaTime2 * 6f) : num4);
				return;
			}
			if (grahamVRGrabPhysics2 == null) {
				num4 = 0;
				var deltaTime3 = Time.deltaTime;
				l.highlight = (!(Mathf.Abs(num4 - l.highlight) <= deltaTime3 * 6f) ? l.highlight + (!(num4 - l.highlight >= 0) ? -(deltaTime3 * 6f) : deltaTime3 * 6f) : num4);
				return;
			}
			if (highlightRadius == grabRadius) {
				num4 = 0;
				var deltaTime4 = Time.deltaTime;
				l.highlight = (!(Mathf.Abs(num4 - l.highlight) <= deltaTime4 * 6f) ? l.highlight + (!(num4 - l.highlight >= 0) ? -(deltaTime4 * 6f) : deltaTime4 * 6f) : num4);
				return;
			}
			num4 = (((num2 - highlightRadius) / (grabRadius - highlightRadius)) < 0 ? 0 : ((num2 - highlightRadius) / (grabRadius - highlightRadius) > 1f ? 1f : (num2 - highlightRadius) / (grabRadius - highlightRadius)) * 0.6f);
			var deltaTime5 = Time.deltaTime;
			l.highlight = (!(Mathf.Abs(num4 - l.highlight) <= deltaTime5 * 6f) ? l.highlight + (!(num4 - l.highlight >= 0) ? -(deltaTime5 * 6f) : deltaTime5 * 6f) : num4);
		}

		private void Pose(Lever l)
		{
			// Rebuilt from native code (token 0x06000602, RVA 0x3185C78)
			l.pivot.localRotation = Quaternion.AngleAxis(-(l.angle + restLean), Vector3.right);
			var highlight = l.highlight;
			var innerR = l.innerR;
			l.outerR.enabled = highlight > 0.01f;
			innerR.enabled = highlight > 0.01f;
			l.light.enabled = highlight > 0.01f;
			var num = Mathf.Sin(Time.time * ((l.holder != null) ? 18f : 7f));
			var flag = l.holder != null;
			var r = l.color.r;
			var g = l.color.g;
			var b = l.color.b;
			var a = l.color.a;
			var materialPropertyBlock = new MaterialPropertyBlock();
			var local = ((highlight * ((num * 0.5f + 0.5f) * 0.25f) + (flag ? 1f : 0) * 0.35f) < 0 ? 0 : (highlight * ((num * 0.5f + 0.5f) * 0.25f) + (flag ? 1f : 0) * 0.35f > 1f ? 1f : highlight * ((num * 0.5f + 0.5f) * 0.25f) + (flag ? 1f : 0) * 0.35f));
			materialPropertyBlock.SetColor("_Color", new Color(knobColor.r + ((r + (1f - r) * local) * 1.6f - knobColor.r) * (highlight < 0 ? 0 : (highlight > 1f ? 1f : highlight)), knobColor.g + ((g + (1f - g) * local) * 1.6f - knobColor.g) * (highlight < 0 ? 0 : (highlight > 1f ? 1f : highlight)), knobColor.b + ((b + (1f - b) * local) * 1.6f - knobColor.b) * (highlight < 0 ? 0 : (highlight > 1f ? 1f : highlight)), knobColor.a + ((a + (1f - a) * local) * 1.6f - knobColor.a) * (highlight < 0 ? 0 : (highlight > 1f ? 1f : highlight))));
			l.knobR.SetPropertyBlock(materialPropertyBlock);
			if (!(!(highlight > 0.01f))) {
				materialPropertyBlock.SetColor("_Color", new Color(r + (1f - r) * local, g + (1f - g) * local, b + (1f - b) * local, highlight * ((num * 0.5f + 0.5f) * 0.25f + 0.35f)));
				l.innerR.SetPropertyBlock(materialPropertyBlock);
				materialPropertyBlock.SetColor("_Color", new Color(l.color.r, l.color.g, l.color.b, highlight * ((num * 0.5f + 0.5f) * 0.18f + 0.12f)));
				l.outerR.SetPropertyBlock(materialPropertyBlock);
				l.glowInner.localScale = new Vector3((highlight * ((num * 0.5f + 0.5f) * 0.25f) + 1.4f) * Vector3.one.x, (highlight * ((num * 0.5f + 0.5f) * 0.25f) + 1.4f) * Vector3.one.y, (highlight * ((num * 0.5f + 0.5f) * 0.25f) + 1.4f) * Vector3.one.z);
				l.glowOuter.localScale = new Vector3((highlight * ((num * 0.5f + 0.5f) * 0.9f) + 2.2f + (flag ? 1f : 0) * 0.6f) * Vector3.one.x, (highlight * ((num * 0.5f + 0.5f) * 0.9f) + 2.2f + (flag ? 1f : 0) * 0.6f) * Vector3.one.y, (highlight * ((num * 0.5f + 0.5f) * 0.9f) + 2.2f + (flag ? 1f : 0) * 0.6f) * Vector3.one.z);
				l.light.intensity = highlight * ((num * 0.5f + 0.5f) * 2.5f + 1.5f + ((flag ? 1f : 0) + (flag ? 1f : 0)));
				l.light.range = highlight * 0.6f + 0.6f;
			}
			l.knob.localScale = new Vector3((highlight * 0.25f + 1f + highlight * ((num * 0.5f + 0.5f) * 0.08f)) * 0.065f, (highlight * 0.25f + 1f + highlight * ((num * 0.5f + 0.5f) * 0.08f)) * 0.075f, (highlight * 0.25f + 1f + highlight * ((num * 0.5f + 0.5f) * 0.08f)) * 0.065f);
		}

		private void OnDrawGizmos()
		{
			// Rebuilt from native code (token 0x06000603, RVA 0x31863D4)
			if (Application.isPlaying) return;
			if (!manualPlacement) return;
			GrahamVRForklift forklift = GetComponent<GrahamVRForklift>();
			Transform seat = forklift != null && forklift.driverSeat != null ? forklift.driverSeat : transform;
			Color[] colors = new Color[] { liftColor, tiltColor, shiftColor };
			Vector3[] offsets = new Vector3[] { liftLeverOffset, tiltLeverOffset, shiftLeverOffset };
			for (int i = 0; i < (sideShiftLever ? 3 : 2); i++) {
				Vector3 pivot = seat.position + transform.right * offsets[i].x + transform.up * offsets[i].y + transform.forward * offsets[i].z;
				Vector3 tip = pivot + Quaternion.AngleAxis(-restLean, transform.right) * transform.up * leverLength;
				Gizmos.color = colors[i];
				Gizmos.DrawLine(pivot, tip);
				Gizmos.DrawSphere(tip, 0.035f);
			}
		}

		private void FindHands()
		{
			// Rebuilt from native code (token 0x06000604, RVA 0x3185308)
			if (!(Time.unscaledTime < nextHandSearch)) {
				nextHandSearch = Time.unscaledTime + 2f;
				var list = new System.Collections.Generic.List<GrahamVRGrabPhysics>();
				var objectsByType = Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
				for (int local = 0; local < objectsByType.Length; local++) {
					var grahamVRGrabPhysics = objectsByType[(int)local];
					if (grahamVRGrabPhysics.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() == null) {
						list.Add(grahamVRGrabPhysics);
					}
				}
				hands = list.ToArray();
				return;
			}
		}

		private static InputDevice Dev(GrahamVRGrabPhysics h)
		{
			// Rebuilt from native code (token 0x06000605, RVA 0x318684C)
			return InputDevices.GetDeviceAtXRNode((h.eh != easyInputs.EasyHand.LeftHand ? XRNode.RightHand : XRNode.LeftHand));
		}

		private static float Grip(GrahamVRGrabPhysics h)
		{
			// Rebuilt from native code (token 0x06000606, RVA 0x3186274)
			float num;
			var num2 = 0f;
			var inputDevice = GrahamVRForkliftLevers.Dev(h);
			if (!inputDevice.isValid) {
				num = 0;
			} else {
				num = (inputDevice.TryGetFeatureValue(UnityEngine.XR.CommonUsages.grip, out num2) ? num2 : 0);
			}
			return num;
		}

		private static void Haptic(GrahamVRGrabPhysics h, float a, float t)
		{
			// Rebuilt from native code (token 0x06000607, RVA 0x3186320)
			if (h == null) return;
			var inputDevice = GrahamVRForkliftLevers.Dev(h);
			if (!inputDevice.isValid) return;
			inputDevice.SendHapticImpulse(0, a, t);
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000608, RVA 0x3186870)
			if (fork == null) return;
			var grahamVRForklift = fork;
			grahamVRForklift.leverLift = 0f; grahamVRForklift.leverTilt = 0f;
			grahamVRForklift.leverShift = 0f;
		}

		public GrahamVRForkliftLevers()
		{
			// Rebuilt from native code (token 0x06000609, RVA 0x31868EC)
			liftLeverOffset = new Vector3(-0.28f, 0.62f, 0.25f); tiltLeverOffset = new Vector3(0.28f, 0.62f, 0.25f);
			shiftLeverOffset = new Vector3(0.3f, 0.78f, 0.55f); leverLength = 0.3f;
			dashSideOffset = 0.2f; dashBack = 0.05f;
			restLean = 25f; maxAngle = 28f; grabRadius = 0.1f; highlightRadius = 0.28f;
			knobColor = new Color(0.05f, 0.05f, 0.05f, 1f);
			liftColor = new Color(1f, 0.25f, 0.1f, 1f);
			tiltColor = new Color(0.15f, 0.55f, 1f, 1f);
			stickLength = 0.42f;
			shiftColor = new Color(0.2f, 1f, 0.35f, 1f);
			hands = new GrahamVRGrabPhysics[0];
		}
	}
}
