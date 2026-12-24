using System;
using System.Collections.Generic;
using RootMotion.FinalIK;
using UnityEngine;

namespace GrahamVR
{
	[RequireComponent(typeof(GrahamVRForklift))]
	public class GrahamVRForkliftSeat : MonoBehaviour
	{
		private class Saved
		{
			public Transform pelvisTarget;

			public float pelvisPos;

			public float pelvisRot;

			public Transform lTarget;

			public Transform rTarget;

			public Transform lBend;

			public Transform rBend;

			public float lPos;

			public float lRot;

			public float rPos;

			public float rRot;

			public float lBendW;

			public float rBendW;

			public float loco;

			public bool plant;

			public Transform root;

			public Vector3 rootLocalPos;

			public Quaternion rootLocalRot;

			public GrahamVRPMlocationFix fix;

			public bool fixEnabled;
		}

		public float seatHeight;

		public float seatRaise;

		public float hipsBack;

		public float feetForward;

		public float feetApart;

		public float blendTime;

		public static Func<int, bool> Blocked;

		private static readonly List<GrahamVRForkliftSeat> all;

		private GrahamVRForklift fork;

		private Transform pelvis;

		private Transform footL;

		private Transform footR;

		private Transform kneeL;

		private Transform kneeR;

		private Vector3 seatLocal;

		private float weight;

		private readonly List<VRIK> bodies;

		private float nextSearch;

		private readonly Dictionary<VRIK, Saved> seated;

		public static void StandActor(int actor)
		{
			// Rebuilt from native code (token 0x0600060C, RVA 0x31869C8)
			foreach (GrahamVRForkliftSeat seat in all) {
				if (seat == null) continue;
				if (seat.fork == null || seat.fork.DriverActor != actor) continue;
				seat.StandAll();
				seat.bodies.Clear();
			}
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600060D, RVA 0x3186DFC)
			if (!GrahamVRForkliftSeat.all.Contains(this)) {
				GrahamVRForkliftSeat.all.Add(this);
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600060E, RVA 0x3186F20)
			fork = GetComponent<GrahamVRForklift>();
			float x;
			float y;
			float z;
			if (fork.driverSeat == null) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				var vector3 = this.transform.InverseTransformPoint(fork.driverSeat.position);
				x = vector3.x;
				y = vector3.y;
				z = vector3.z;
			}
			seatLocal = new Vector3(x, y, z);
			pelvis = Target("Seat Hips", new Vector3(x, y + seatHeight + seatRaise, z - hipsBack));
			footL = Target("Seat Foot L", new Vector3(seatLocal.x - feetApart, seatLocal.y + 0.05f, seatLocal.z + feetForward));
			footR = Target("Seat Foot R", new Vector3(seatLocal.x + feetApart, seatLocal.y + 0.05f, seatLocal.z + feetForward));
			kneeL = Target("Seat Knee L", new Vector3(seatLocal.x - feetApart * 1.3f, seatLocal.y + 0.8f, seatLocal.z + feetForward + 0.6f));
			kneeR = Target("Seat Knee R", new Vector3(seatLocal.x + feetApart * 1.3f, seatLocal.y + 0.8f, seatLocal.z + feetForward + 0.6f));
		}

		private Transform Target(string n, Vector3 local)
		{
			// Rebuilt from native code (token 0x0600060F, RVA 0x31871F4)
			var gameObject = new GameObject(n).transform;
			gameObject.SetParent(this.transform, false);
			gameObject.localPosition = local;
			return gameObject;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000610, RVA 0x31872CC)
			GrahamVRForkliftSeat.all.Remove(this);
			StandAll();
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000611, RVA 0x3187354)
			StandAll();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000612, RVA 0x3187358)
			if (fork.Occupied && Blocked != null && Blocked(fork.DriverActor)) {
				StandAll();
				bodies.Clear();
				return;
			}
			FindDriverBodies();
			float target;
			if (!fork.Occupied || bodies.Count < 1) {
				target = 0f;
			} else if (fork.LocalDriving) {
				target = fork.Climbing ? 0f : 1f;
			} else {
				target = DriverHeadInSeat() ? 1f : 0f;
			}
			weight = Mathf.MoveTowards(weight, target, Time.deltaTime / Mathf.Max(blendTime, 0.01f));
			if (seated.Count > 0) {
				List<VRIK> stale = new List<VRIK>();
				foreach (VRIK ik in seated.Keys) {
					if (ik == null || !bodies.Contains(ik)) {
						stale.Add(ik);
					}
				}
				foreach (VRIK ik in stale) {
					if (ik != null) {
						Restore(ik, seated[ik]);
					}
					seated.Remove(ik);
				}
			}
			if (weight <= 0f) {
				StandAll();
				return;
			}
			foreach (VRIK ik in bodies) {
				if (ik == null) continue;
				if (!seated.TryGetValue(ik, out Saved saved)) {
					saved = Save(ik);
					seated[ik] = saved;
				}
				Sit(ik, saved, weight);
			}
		}

		private void FindDriverBodies()
		{
			// Rebuilt from native code (token 0x06000613, RVA 0x3187B04)
			if (!fork.Occupied) {
				if (weight <= 0f) {
					bodies.Clear();
				}
				return;
			}
			if (Time.unscaledTime < nextSearch && bodies.Count > 0 && !bodies.Contains(null)) return;
			nextSearch = Time.unscaledTime + 1f;
			bodies.Clear();
			GrahamVR.Networking.GrahamVRNetworkManager manager = GrahamVR.Networking.GrahamVRNetworkManager.Manager;
			if (fork.LocalDriving) {
				foreach (VRIK ik in FindObjectsByType<VRIK>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)) {
					if (ik.GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() == null) {
						bodies.Add(ik);
					}
				}
				if (manager == null || manager.LocalPlayer == null) return;
				bodies.AddRange(manager.LocalPlayer.GetComponentsInChildren<VRIK>(true));
				return;
			}
			if (manager == null) return;
			foreach (GrahamVR.Networking.GrahamVRNetworkPlayer player in manager.Players) {
				if (player == null) continue;
				if (player.photonView == null || player.photonView.OwnerActorNr != fork.DriverActor) continue;
				bodies.AddRange(player.GetComponentsInChildren<VRIK>(true));
			}
		}

		private bool DriverHeadInSeat()
		{
			// Rebuilt from native code (token 0x06000614, RVA 0x31880E0)
			GrahamVR.Networking.GrahamVRNetworkManager manager = GrahamVR.Networking.GrahamVRNetworkManager.Manager;
			if (manager == null || fork.driverSeat == null) return false;
			foreach (GrahamVR.Networking.GrahamVRNetworkPlayer player in manager.Players) {
				if (player == null) continue;
				if (player.photonView == null || player.photonView.OwnerActorNr != fork.DriverActor) continue;
				if (player.Head == null) continue;
				Vector3 head = transform.InverseTransformPoint(player.Head.position);
				float up = head.y - seatLocal.y;
				return up > 0f && up < 2.2f && new Vector2(head.x - seatLocal.x, head.z - seatLocal.z).magnitude < 0.6f;
			}
			return false;
		}

		private Saved Save(VRIK ik)
		{
			// Rebuilt from native code (token 0x06000615, RVA 0x318867C)
			Transform transform;
			var leftLeg = ik.solver.leftLeg;
			var rightLeg = ik.solver.rightLeg;
			var spine = ik.solver.spine;
			if (ik.references.root == null) {
				transform = ik.transform;
			} else {
				transform = ik.references.root;
			}
			var grahamVRPMlocationFix = transform.GetComponent<GrahamVRPMlocationFix>();
			var saved = new Saved { pelvisTarget = spine.pelvisTarget, pelvisPos = spine.pelvisPositionWeight, pelvisRot = spine.pelvisRotationWeight, lTarget = leftLeg.target, lBend = leftLeg.bendGoal, lPos = leftLeg.positionWeight, lRot = leftLeg.rotationWeight, lBendW = leftLeg.bendGoalWeight, rTarget = rightLeg.target, rBend = rightLeg.bendGoal, rPos = rightLeg.positionWeight, rRot = rightLeg.rotationWeight, rBendW = rightLeg.bendGoalWeight, root = transform, loco = ik.solver.locomotion.weight, plant = ik.solver.plantFeet };
			var localPosition = transform.localPosition;
			saved.rootLocalPos = localPosition;
			var localRotation = transform.localRotation;
			saved.fix = grahamVRPMlocationFix;
			saved.rootLocalRot = localRotation;
			bool enabled;
			if (grahamVRPMlocationFix == null) {
				enabled = false;
			} else {
				enabled = grahamVRPMlocationFix.enabled;
			}
			saved.fixEnabled = enabled;
			return saved;
		}

		private void Sit(VRIK ik, Saved s, float w)
		{
			// Rebuilt from native code (token 0x06000616, RVA 0x31888D4)
			ik.solver.spine.pelvisTarget = pelvis;
			var rightLeg = ik.solver.rightLeg;
			var leftLeg = ik.solver.leftLeg;
			ik.solver.spine.pelvisPositionWeight = s.pelvisPos + (1f - s.pelvisPos) * (w < 0 ? 0 : (w > 1f ? 1f : w));
			ik.solver.spine.pelvisRotationWeight = s.pelvisRot + (0f - s.pelvisRot) * (w < 0 ? 0 : (w > 1f ? 1f : w));
			leftLeg.target = footL;
			leftLeg.bendGoal = kneeL;
			leftLeg.positionWeight = s.lPos + (1f - s.lPos) * (w < 0 ? 0 : (w > 1f ? 1f : w));
			leftLeg.rotationWeight = s.lRot + (0f - s.lRot) * (w < 0 ? 0 : (w > 1f ? 1f : w));
			leftLeg.bendGoalWeight = s.lBendW + (w < 0 ? 0 : (w > 1f ? 1f : w)) * (1f - s.lBendW);
			rightLeg.target = footR;
			rightLeg.bendGoal = kneeR;
			rightLeg.positionWeight = s.rPos + (1f - s.rPos) * (w < 0 ? 0 : (w > 1f ? 1f : w));
			rightLeg.rotationWeight = s.rRot + (0f - s.rRot) * (w < 0 ? 0 : (w > 1f ? 1f : w));
			rightLeg.bendGoalWeight = s.rBendW + (w < 0 ? 0 : (w > 1f ? 1f : w)) * (1f - s.rBendW);
			ik.solver.plantFeet = false;
			ik.solver.locomotion.weight = s.loco + (w < 0 ? 0 : (w > 1f ? 1f : w)) * (0 - s.loco);
			if (s.fix != null) {
				s.fix.enabled = false;
			}
			var forward = this.transform.forward;
			var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
			float z;
			float x;
			float y;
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
			if (!(x * x + y * y + z * z < 1e-04f)) {
				num = z;
				num2 = x;
				num3 = y;
			} else {
				var forward2 = this.transform.forward;
				num = forward2.z;
				num2 = forward2.x;
				num3 = forward2.y;
			}
			var root = s.root;
			var vector3 = this.transform.TransformPoint(seatLocal);
			float z_2;
			float x_2;
			float y_2;
			if (!(Mathf.Sqrt(num * num + (num2 * num2 + num3 * num3)) > 1e-05f)) {
				z_2 = Vector3.zero.z;
				x_2 = Vector3.zero.x;
				y_2 = Vector3.zero.y;
			} else {
				z_2 = num / Mathf.Sqrt(num * num + (num2 * num2 + num3 * num3));
				x_2 = num2 / Mathf.Sqrt(num * num + (num2 * num2 + num3 * num3));
				y_2 = num3 / Mathf.Sqrt(num * num + (num2 * num2 + num3 * num3));
			}
			root.SetPositionAndRotation(vector3, Quaternion.LookRotation(new Vector3(x_2, y_2, z_2), Vector3.up));
		}

		private static void Restore(VRIK ik, Saved s)
		{
			// Rebuilt from native code (token 0x06000617, RVA 0x31884D0)
			ik.solver.spine.pelvisTarget = s.pelvisTarget;
			var rightLeg = ik.solver.rightLeg;
			var leftLeg = ik.solver.leftLeg;
			ik.solver.spine.pelvisPositionWeight = s.pelvisPos; ik.solver.spine.pelvisRotationWeight = s.pelvisRot;
			leftLeg.target = s.lTarget;
			leftLeg.bendGoal = s.lBend;
			leftLeg.positionWeight = s.lPos; leftLeg.rotationWeight = s.lRot;
			leftLeg.bendGoalWeight = s.lBendW;
			rightLeg.target = s.rTarget;
			rightLeg.bendGoal = s.rBend;
			rightLeg.positionWeight = s.rPos; rightLeg.rotationWeight = s.rRot;
			rightLeg.bendGoalWeight = s.rBendW;
			ik.solver.locomotion.weight = s.loco;
			ik.solver.plantFeet = s.plant;
			if (s.root != null) {
				s.root.localPosition = s.rootLocalPos;
				s.root.localRotation = s.rootLocalRot;
			}
			if (s.fix == null) return;
			s.fix.enabled = s.fixEnabled;
		}

		private void StandAll()
		{
			// Rebuilt from native code (token 0x06000618, RVA 0x3186C14)
			foreach (var current in seated) {
				var key = current.Key;
				var value2 = current.Value;
				if (key == null) {
					continue;
				}
				GrahamVRForkliftSeat.Restore(key, value2);
			}
			seated.Clear();
			weight = 0f;
		}

		public GrahamVRForkliftSeat()
		{
			// Rebuilt from native code (token 0x06000619, RVA 0x3188D48)
			seatHeight = 0.42f; seatRaise = 0.15f; hipsBack = 0.1f; feetForward = 0.42f;
			feetApart = 0.14f; blendTime = 0.35f;
			bodies = new List<VRIK>();
			seated = new Dictionary<VRIK, Saved>();
		}

		static GrahamVRForkliftSeat()
		{
			// Rebuilt from native code (token 0x0600061A, RVA 0x3188E3C)
			GrahamVRForkliftSeat.all = new List<GrahamVRForkliftSeat>();
		}
	}
}
