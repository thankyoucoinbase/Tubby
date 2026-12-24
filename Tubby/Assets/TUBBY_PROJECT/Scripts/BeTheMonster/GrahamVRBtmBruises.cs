using System;
using System.Collections;
using System.Collections.Generic;
using RootMotion.FinalIK;
using GrahamVR.Networking;
using UnityEngine;

namespace GrahamVR.BTM
{
	[DefaultExecutionOrder(32051)]
	public class GrahamVRBtmBruises : MonoBehaviour
	{
		private class Hit
		{
			public string bone;

			public Vector3 at;

			public Vector3 side;

			public Vector3 down;

			public float strength;

			public float seed;

			public float born;

			public readonly List<Transform> on;

			public Hit()
			{
				// Rebuilt from native code (token 0x06000CA4, RVA 0x2FE4FF8)
				on = new List<Transform>();
			}
		}

		private class Marks
		{
			public int actor;

			public Transform root;

			public readonly List<Hit> hits;

			public readonly Dictionary<Renderer, Renderer> copies;

			public float nextScan;

			public Marks()
			{
				// Rebuilt from native code (token 0x06000CA5, RVA 0x2FE3EF4)
				hits = new List<GrahamVRBtmBruises.Hit>();
				copies = new Dictionary<Renderer, Renderer>();
			}
		}

		private const int Max = 10;

		public const float MinSpeed = 2.2f;

		public const float Cooldown = 0.35f;

		public const float Touch = 0.1f;

		private static GrahamVRBtmBruises inst;

		private readonly List<Marks> all;

		private Material mat;

		private MaterialPropertyBlock block;

		private GrahamVRBtmRoundManager hooked;

		private readonly Vector4[] P;

		private readonly Vector4[] S;

		private readonly Vector4[] D;

		private readonly Vector4[] A;

		private static readonly int CountId;

		private static readonly int PId;

		private static readonly int SId;

		private static readonly int DId;

		private static readonly int AId;

		private static readonly List<Transform> found;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			// Rebuilt from native code (token 0x06000C8D, RVA 0x2FE321C)
			GrahamVRBtmBruises.inst = null;
		}

		private static bool Ensure()
		{
			// Rebuilt from native code (token 0x06000C8E, RVA 0x2FE3280)
			bool flag;
			if (!((bool)GrahamVRBtmBruises.inst)) {
				var shader = Shader.Find("GrahamVR/Bruise Skin");
				if (!(bool)shader) {
					flag = false;
					return flag;
				}
				var gameObject = new GameObject("BTM Bruises");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				GrahamVRBtmBruises.inst = gameObject.AddComponent<GrahamVRBtmBruises>();
				GrahamVRBtmBruises.inst.mat = new Material(shader);
				var a = GrahamVRGoreFX.A;
				if (a != null) {
					if (a.strand != null) {
						if (a.strand.HasProperty("_GoreNoiseTex")) {
							GrahamVRBtmBruises.inst.mat.SetTexture("_GoreNoiseTex", a.strand.GetTexture("_GoreNoiseTex"));
						}
					}
				}
				GrahamVRBtmBruises.inst.block = new MaterialPropertyBlock();
			}
			flag = true;
			return flag;
		}

		public static void Slap(int actor, Transform bone, Vector3 local, Vector3 dir, float strength)
		{
			// Rebuilt from native code (token 0x06000C8F, RVA 0x2FE35B4)
			if (!(bool)bone) return;
			Vector3 at = bone.TransformPoint(local);
			Hurt(at, dir, strength);
			if (!Ensure()) return;
			Marks marks = null;
			foreach (Marks m in inst.all)
			{
				if (!(bool)m.root && m.actor == actor)
				{
					marks = m;
				}
			}
			if (marks == null)
			{
				marks = new Marks { actor = actor };
				inst.all.Add(marks);
			}
			inst.Add(marks, bone, at, dir, strength);
		}

		public static void SlapBody(Transform root, Transform bone, Vector3 at, Vector3 dir, float strength)
		{
			// Rebuilt from native code (token 0x06000C90, RVA 0x2FE4870)
			if (!(bool)root) return;
			if (!(bool)bone) return;
			Hurt(at, dir, strength);
			if (!Ensure()) return;
			Marks marks = null;
			foreach (Marks m in inst.all)
			{
				if (m.root == root)
				{
					marks = m;
				}
			}
			if (marks == null)
			{
				marks = new Marks { root = root, actor = int.MinValue };
				inst.all.Add(marks);
			}
			inst.Add(marks, bone, at, dir, strength);
		}

		public static void Died(int actor, GameObject corpse)
		{
			// Rebuilt from native code (token 0x06000C91, RVA 0x2FE4C20)
			if (!(bool)GrahamVRBtmBruises.inst) return;
			if (!(bool)corpse) return;
			if (GrahamVRBtmBruises.inst.all.Count < 1) return;
			var count = GrahamVRBtmBruises.inst.all.Count;
			do {
				var marks = GrahamVRBtmBruises.inst.all[count - 1];
				if (!((bool)marks.root || marks.actor != actor)) {
					GrahamVRBtmBruises.Drop(marks);
					marks.root = corpse.transform;
					marks.actor = -0x80000000;
					marks.nextScan = 0f;
				}
				count--;
			} while (count > 0);
		}

		private static void Hurt(Vector3 at, Vector3 dir, float strength)
		{
			// Rebuilt from native code (token 0x06000C92, RVA 0x2FE395C)
			float x;
			float y;
			float z;
			var local3 = (dir.x + Vector3.up.x * 0.25f) * (dir.x + Vector3.up.x * 0.25f) + (dir.y + Vector3.up.y * 0.25f) * (dir.y + Vector3.up.y * 0.25f);
			if (!(Mathf.Sqrt((dir.z + Vector3.up.z * 0.25f) * (dir.z + Vector3.up.z * 0.25f) + local3) > 1e-05f)) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				var local4 = (dir.x + Vector3.up.x * 0.25f) / Mathf.Sqrt((dir.z + Vector3.up.z * 0.25f) * (dir.z + Vector3.up.z * 0.25f) + local3);
				var local5 = (dir.y + Vector3.up.y * 0.25f) / Mathf.Sqrt((dir.z + Vector3.up.z * 0.25f) * (dir.z + Vector3.up.z * 0.25f) + local3);
				var local6 = (dir.z + Vector3.up.z * 0.25f) / Mathf.Sqrt((dir.z + Vector3.up.z * 0.25f) * (dir.z + Vector3.up.z * 0.25f) + local3);
				x = local4;
				y = local5;
				z = local6;
			}
			var num3 = (double)((strength < 0 ? 0 : (strength > 1f ? 1f : strength)) * 50f + 30f);
			var num4 = System.Math.Truncate(num3);
			var num5 = num3 - System.Math.Truncate(num3);
			double local;
			double num;
			if ((strength < 0 ? 0 : (strength > 1f ? 1f : strength)) * 50f + 30f >= 0) {
				if (num5 != 0.5) {
					num = System.Math.Floor((double)((strength < 0 ? 0 : (strength > 1f ? 1f : strength)) * 50f + 30f) + 0.5);
					GrahamVRGoreFX.Burst(at, new Vector3(x, y, z), (num == double.PositiveInfinity ? -0x80000000 : (int)num), (strength < 0 ? 0 : (strength > 1f ? 1f : strength)) * 0.7f + 0.8f, null);
				} else {
					local = 1.0;
					num = (((long)num4 & 1) == 0 ? num4 : num4 + local);
					GrahamVRGoreFX.Burst(at, new Vector3(x, y, z), (num == double.PositiveInfinity ? -0x80000000 : (int)num), (strength < 0 ? 0 : (strength > 1f ? 1f : strength)) * 0.7f + 0.8f, null);
				}
			} else if (num5 != -0.5) {
				num = System.Math.Ceiling((double)((strength < 0 ? 0 : (strength > 1f ? 1f : strength)) * 50f + 30f) + -0.5);
				GrahamVRGoreFX.Burst(at, new Vector3(x, y, z), (num == double.PositiveInfinity ? -0x80000000 : (int)num), (strength < 0 ? 0 : (strength > 1f ? 1f : strength)) * 0.7f + 0.8f, null);
			} else {
				local = -1.0;
				num = (((long)num4 & 1) == 0 ? num4 : num4 + local);
				GrahamVRGoreFX.Burst(at, new Vector3(x, y, z), (num == double.PositiveInfinity ? -0x80000000 : (int)num), (strength < 0 ? 0 : (strength > 1f ? 1f : strength)) * 0.7f + 0.8f, null);
			}
			var local7 = (Vector3.up.x * 0.4f - dir.x) * (Vector3.up.x * 0.4f - dir.x) + (Vector3.up.y * 0.4f - dir.y) * (Vector3.up.y * 0.4f - dir.y);
			float y_2;
			float z_2;
			float x_2;
			if (!(Mathf.Sqrt((Vector3.up.z * 0.4f - dir.z) * (Vector3.up.z * 0.4f - dir.z) + local7) > 1e-05f)) {
				y_2 = Vector3.zero.y;
				z_2 = Vector3.zero.z;
				x_2 = Vector3.zero.x;
			} else {
				var local8 = (Vector3.up.x * 0.4f - dir.x) / Mathf.Sqrt((Vector3.up.z * 0.4f - dir.z) * (Vector3.up.z * 0.4f - dir.z) + local7);
				var local9 = (Vector3.up.y * 0.4f - dir.y) / Mathf.Sqrt((Vector3.up.z * 0.4f - dir.z) * (Vector3.up.z * 0.4f - dir.z) + local7);
				var local10 = (Vector3.up.z * 0.4f - dir.z) / Mathf.Sqrt((Vector3.up.z * 0.4f - dir.z) * (Vector3.up.z * 0.4f - dir.z) + local7);
				y_2 = local9;
				z_2 = local10;
				x_2 = local8;
			}
			var num6 = (double)((strength < 0 ? 0 : (strength > 1f ? 1f : strength)) * 14f + 8f);
			num4 = System.Math.Truncate(num6);
			var num7 = num6 - System.Math.Truncate(num6);
			double local2;
			double num2;
			if ((strength < 0 ? 0 : (strength > 1f ? 1f : strength)) * 14f + 8f >= 0) {
				if (num7 != 0.5) {
					num2 = System.Math.Floor((double)((strength < 0 ? 0 : (strength > 1f ? 1f : strength)) * 14f + 8f) + 0.5);
				} else {
					local2 = 1.0;
					num2 = (((long)num4 & 1) == 0 ? num4 : num4 + local2);
				}
			} else if (num7 != -0.5) {
				num2 = System.Math.Ceiling((double)((strength < 0 ? 0 : (strength > 1f ? 1f : strength)) * 14f + 8f) + -0.5);
			} else {
				local2 = -1.0;
				num2 = (((long)num4 & 1) == 0 ? num4 : num4 + local2);
			}
			GrahamVRGoreFX.Burst(at, new Vector3(x_2, y_2, z_2), (num2 == double.PositiveInfinity ? -0x80000000 : (int)num2), 0.6f, null);
			var a = GrahamVRGoreFX.A;
			if (a == null) return;
			GrahamVRGoreFX.Sound(a.splat, at, (strength < 0 ? 0 : (strength > 1f ? 1f : strength)) * 0.39999998f + 0.6f, 0.08f, 14f);
			if (!(strength > 0.6f)) return;
			GrahamVRGoreFX.Sound(a.squelch, at, 0.6f, 0.08f, 14f);
		}

		private void Add(Marks m, Transform bone, Vector3 at, Vector3 dir, float strength)
		{
			// Rebuilt from native code (token 0x06000C93, RVA 0x2FE3FD0)
			if (m.hits.Count >= Max)
			{
				m.hits.RemoveAt(0);
			}
			Vector3 position = bone.position;
			Vector3 along = Vector3.down;
			Vector3 axis = bone.childCount > 0 ? (bone.GetChild(0).position - bone.position).normalized : Vector3.up;
			Vector3 offset = Vector3.ProjectOnPlane(at - position, axis);
			Vector3 outward = (offset.sqrMagnitude < 1e-6f ? -dir : offset).normalized;
			if (Mathf.Abs(Vector3.Dot(along, outward)) > 0.85f)
			{
				Vector3 projected = Vector3.ProjectOnPlane(dir, outward);
				along = projected.sqrMagnitude > 1e-4f ? projected : Vector3.forward;
			}
			Vector3 down = Vector3.ProjectOnPlane(along, outward).normalized;
			Vector3 side = Vector3.Cross(outward, down).normalized;
			Quaternion inverse = Quaternion.Inverse(bone.rotation);
			m.hits.Add(new Hit
			{
				bone = bone.name,
				at = bone.InverseTransformPoint(at),
				side = inverse * side,
				down = inverse * down,
				strength = Mathf.Clamp01(strength) * 0.5f + 0.5f,
				seed = UnityEngine.Random.value * 9f,
				born = Time.time
			});
			m.nextScan = 0f;
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000C94, RVA 0x2FE5080)
			var instance = GrahamVRBtmRoundManager.Instance;
			if (instance != hooked) {
				Unhook();
				hooked = instance;
				if ((bool)instance) {
					var action = new Action<int[], int[], string>(OnRoundStarted);
					instance.RoundStarted += action;
					instance.RoundEnded += OnRoundEnded;
					instance.PlayerKilled += OnKilled;
				}
			}
			if (all.Count < 1) return;
			var count = all.Count;
			do {
				var marks = all[count - 1];
				if ((marks.actor != -0x80000000 || (bool)marks.root) && (!(Time.time >= marks.nextScan) || Scan(marks))) {
					Draw(marks);
				} else {
					GrahamVRBtmBruises.Drop(marks);
					all.RemoveAt(count - 1);
				}
				count--;
			} while (count > 0);
		}

		private void Draw(Marks m)
		{
			// Rebuilt from native code (token 0x06000C95, RVA 0x2FE64A4)
			int count = 0;
			for (int i = m.hits.Count - 1; i >= 0 && count < Max; i--)
			{
				Hit hit = m.hits[i];
				float age = Time.time - hit.born;
				float grow = Mathf.SmoothStep(0f, 1f, age / 5f);
				float fade = Mathf.Exp(-0.45f * age);
				foreach (Transform on in hit.on)
				{
					if (!(bool)on || count >= Max) continue;
					if (on.lossyScale.sqrMagnitude < 1e-6f) continue;
					Vector3 at = on.TransformPoint(hit.at);
					Vector3 side = on.rotation * hit.side;
					Vector3 down = on.rotation * hit.down;
					P[count] = new Vector4(at.x, at.y, at.z, Mathf.Lerp(0.065f, 0.1f, hit.strength));
					S[count] = new Vector4(side.x, side.y, side.z, hit.seed);
					D[count] = new Vector4(down.x, down.y, down.z, hit.strength);
					A[count] = new Vector4(Mathf.Lerp(0.45f, 1f, grow), 1f - fade);
					count++;
				}
			}
			block.SetFloat(CountId, count);
			block.SetVectorArray(PId, P);
			block.SetVectorArray(SId, S);
			block.SetVectorArray(DId, D);
			block.SetVectorArray(AId, A);
			foreach (KeyValuePair<Renderer, Renderer> pair in m.copies)
			{
				if (!(bool)pair.Key || !(bool)pair.Value) continue;
				bool show = false;
				if (pair.Key.enabled && pair.Key.gameObject.activeInHierarchy)
				{
					Bounds bounds = pair.Key.bounds;
					for (int i = 0; i < count; i++)
					{
						if (bounds.SqrDistance(P[i]) < 49f * P[i].w * P[i].w)
						{
							show = true;
							break;
						}
					}
				}
				if (pair.Value.enabled != show)
				{
					pair.Value.enabled = show;
				}
				if (show)
				{
					pair.Value.SetPropertyBlock(block);
				}
			}
		}

		private bool Scan(Marks m)
		{
			// Rebuilt from native code (token 0x06000C96, RVA 0x2FE5510)
			m.nextScan = Time.time + 1f;
			List<Transform> roots = new List<Transform>();
			Transform skeleton = null;
			if ((bool)m.root)
			{
				roots.Add(m.root);
				GrahamVRGoreRagdoll rag = m.root.GetComponent<GrahamVRGoreRagdoll>();
				if ((bool)rag && (bool)rag.DebrisRoot)
				{
					roots.Add(rag.DebrisRoot);
				}
			}
			else
			{
				GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
				GrahamVRNetworkPlayer p = manager == null ? null : manager.GetPlayerByActorId(m.actor);
				if (!(bool)p) return false;
				roots.Add(p.transform);
				GrahamVRBtmGoreBody body = GrahamVRBtmGoreBody.Get(m.actor);
				if ((bool)body)
				{
					roots.Add(body.transform);
					if ((bool)body.Rag && (bool)body.Rag.DebrisRoot)
					{
						roots.Add(body.Rag.DebrisRoot);
					}
					if (body.GoreShown)
					{
						skeleton = body.transform;
					}
				}
				if (!(bool)skeleton)
				{
					Transform local = m.actor == GrahamVRBtmRoundManager.LocalActor ? GrahamVR.Company.GrahamVRLocalPlayer.Root : null;
					VRIK ik = null;
					if ((bool)local)
					{
						roots.Add(local.root);
						ik = local.root.GetComponentInChildren<VRIK>();
					}
					if (!(bool)ik)
					{
						ik = GrahamVRBtmMonsterAvatars.FindActiveIk(p.transform);
					}
					if ((bool)ik)
					{
						skeleton = ik.transform;
					}
				}
			}
			foreach (Hit hit in m.hits)
			{
				hit.on.Clear();
				if ((bool)skeleton)
				{
					Find(skeleton, hit.bone, hit.on);
				}
				if (hit.on.Count == 0)
				{
					Find(roots[0], hit.bone, hit.on);
				}
			}
			foreach (Transform root in roots)
			{
				Cover(root, m);
			}
			List<Renderer> dead = null;
			foreach (KeyValuePair<Renderer, Renderer> pair in m.copies)
			{
				if ((bool)pair.Key && (bool)pair.Value)
				{
					if (pair.Key is SkinnedMeshRenderer source && pair.Value is SkinnedMeshRenderer copy)
					{
						if (copy.sharedMesh != source.sharedMesh)
						{
							copy.sharedMesh = source.sharedMesh;
							Fill(copy, (bool)source.sharedMesh ? source.sharedMesh.subMeshCount : 1);
						}
						copy.bones = source.bones;
					}
					continue;
				}
				if (dead == null)
				{
					dead = new List<Renderer>();
				}
				dead.Add(pair.Key);
			}
			if (dead != null)
			{
				foreach (Renderer r in dead)
				{
					if ((bool)m.copies[r])
					{
						Destroy(m.copies[r].gameObject);
					}
					m.copies.Remove(r);
				}
			}
			return true;
		}

		private static void Find(Transform root, string name, List<Transform> into)
		{
			// Rebuilt from native code (token 0x06000C97, RVA 0x2FE6D14)
			root.GetComponentsInChildren<Transform>(false, GrahamVRBtmBruises.found);
			foreach (var current in GrahamVRBtmBruises.found) {
				if (current.name != name) {
					continue;
				}
				if ((bool)current.GetComponent<Renderer>()) {
					continue;
				}
				into.Add(current);
			}
		}

		private void Cover(Transform root, Marks m)
		{
			// Rebuilt from native code (token 0x06000C98, RVA 0x2FE6FCC)
			var componentsInChildren = root.GetComponentsInChildren<SkinnedMeshRenderer>(false);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				var skinnedMeshRenderer = componentsInChildren[(int)local];
				if (skinnedMeshRenderer.enabled) {
					if ((bool)skinnedMeshRenderer.sharedMesh) {
						if (!m.copies.ContainsKey(skinnedMeshRenderer)) {
							if (!((bool)skinnedMeshRenderer.GetComponent<BtmBloodOverlay>())) {
								if (!skinnedMeshRenderer.name.StartsWith("Cap_")) {
									var gameObject = new GameObject("Bruises") { layer = skinnedMeshRenderer.gameObject.layer };
									gameObject.transform.SetParent(skinnedMeshRenderer.transform, false);
									gameObject.AddComponent<BtmBloodOverlay>();
									var skinnedMeshRenderer2 = gameObject.AddComponent<SkinnedMeshRenderer>();
									skinnedMeshRenderer2.sharedMesh = skinnedMeshRenderer.sharedMesh;
									skinnedMeshRenderer2.bones = skinnedMeshRenderer.bones;
									skinnedMeshRenderer2.rootBone = skinnedMeshRenderer.rootBone;
									skinnedMeshRenderer2.localBounds = skinnedMeshRenderer.localBounds;
									skinnedMeshRenderer2.updateWhenOffscreen = skinnedMeshRenderer.updateWhenOffscreen;
									skinnedMeshRenderer2.quality = skinnedMeshRenderer.quality;
									skinnedMeshRenderer2.enabled = false;
									Fill(skinnedMeshRenderer2, skinnedMeshRenderer.sharedMesh.subMeshCount);
									m.copies[skinnedMeshRenderer] = skinnedMeshRenderer2;
								}
							}
						}
					}
				}
			}
		}

		private void Fill(Renderer c, int subMeshes)
		{
			// Rebuilt from native code (token 0x06000C99, RVA 0x2FE73B8)
			Material[] materials = new Material[Mathf.Max(subMeshes, 1)];
			for (int i = 0; i < materials.Length; i++)
			{
				materials[i] = mat;
			}
			c.sharedMaterials = materials;
			c.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			c.receiveShadows = false;
		}

		private static void Drop(Marks m)
		{
			// Rebuilt from native code (token 0x06000C9A, RVA 0x2FE4E10)
			foreach (var current in m.copies.Values) {
				if (!(bool)current) {
					continue;
				}
				UnityEngine.Object.Destroy(current.gameObject);
			}
			m.copies.Clear();
		}

		private void ClearAll()
		{
			// Rebuilt from native code (token 0x06000C9B, RVA 0x2FE74D4)
			foreach (var current in all) {
				GrahamVRBtmBruises.Drop(current);
			}
			var count = all.Count;
			all.Clear();
			if (count < 1) return;
		}

		private void OnRoundStarted(int[] s, int[] m, string map)
		{
			// Rebuilt from native code (token 0x06000C9C, RVA 0x2FE765C)
			CancelInvoke();
			ClearAll();
		}

		private void OnRoundEnded(string winner)
		{
			// Rebuilt from native code (token 0x06000C9D, RVA 0x2FE7678)
			Invoke("ClearAll", 8f);
		}

		private void OnKilled(int victim, int killer)
		{
			// Rebuilt from native code (token 0x06000C9E, RVA 0x2FE76C8)
			StartCoroutine(Whole(victim));
		}

		private IEnumerator Whole(int victim)
		{
			// Rebuilt from native code (token 0x06000C9F, RVA 0x2FE76E8)
			// Iterator rebuilt from _Whole_d__39.MoveNext.
			yield return null;
			if (!(this.all.Count < 1)) {
				var count = this.all.Count;
				while (true) {
					if (!((bool)this.all[count - 1].root || this.all[count - 1].actor != victim)) {
						GrahamVRBtmBruises.Drop(this.all[count - 1]);
						this.all.RemoveAt(count - 1);
					}
					if (count - 1 > 0) {
						count = count - 1;
						continue;
					}
					break;
				}
			}
		}

		private void Unhook()
		{
			// Rebuilt from native code (token 0x06000CA0, RVA 0x2FE538C)
			if (!(bool)hooked) return;
			var grahamVRBtmRoundManager = hooked;
			var action = new Action<int[], int[], string>(OnRoundStarted);
			grahamVRBtmRoundManager.RoundStarted -= action;
			hooked.RoundEnded -= OnRoundEnded;
			hooked.PlayerKilled -= OnKilled;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000CA1, RVA 0x2FE778C)
			Unhook();
			ClearAll();
			if (!(bool)mat) return;
			Destroy(mat);
		}

		public GrahamVRBtmBruises()
		{
			// Rebuilt from native code (token 0x06000CA2, RVA 0x2FE7828)
			all = new List<Marks>();
			P = new Vector4[10];
			S = new Vector4[10];
			D = new Vector4[10];
			A = new Vector4[10];
		}

		static GrahamVRBtmBruises()
		{
			// Rebuilt from native code (token 0x06000CA3, RVA 0x2FE7934)
			GrahamVRBtmBruises.CountId = Shader.PropertyToID("_SlapCount");
			GrahamVRBtmBruises.PId = Shader.PropertyToID("_SlapP");
			GrahamVRBtmBruises.SId = Shader.PropertyToID("_SlapS");
			GrahamVRBtmBruises.DId = Shader.PropertyToID("_SlapD");
			GrahamVRBtmBruises.AId = Shader.PropertyToID("_SlapA");
			GrahamVRBtmBruises.found = new List<Transform>();
		}
	}
}
