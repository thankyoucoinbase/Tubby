using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR
{
	[DefaultExecutionOrder(32052)]
	public class GrahamVRSandboxStains : MonoBehaviour
	{
		private class Mark
		{
			public string bone;

			public Vector3 at;

			public Vector3 side;

			public Vector3 down;

			public float strength;

			public float seed;

			public float born;

			public bool bruise;

			public Transform on;
		}

		private class Body
		{
			public int actor;

			public Transform root;

			public bool thing;

			public readonly List<Mark> marks;

			public readonly Dictionary<Renderer, Renderer> copies;

			public float nextScan;

			public Body()
			{
				// Rebuilt from native code (token 0x06000519, RVA 0x3167428)
				marks = new List<GrahamVRSandboxStains.Mark>();
				copies = new Dictionary<Renderer, Renderer>();
			}
		}

		private const int Max = 10;

		private const float Stay = 90f;

		private const float DryOff = 12f;

		private const float SeenFrom = 22f;

		private static GrahamVRSandboxStains inst;

		private readonly List<Body> bodies;

		private Material mat;

		private MaterialPropertyBlock block;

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

		private static readonly List<Transform> roots;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			// Rebuilt from native code (token 0x06000500, RVA 0x3166C80)
			GrahamVRSandboxStains.inst = null;
		}

		private static bool Ensure()
		{
			// Rebuilt from native code (token 0x06000501, RVA 0x3166CE4)
			bool flag;
			if (GrahamVRSandboxStains.inst == null) {
				if (GrahamVRSandboxCombat.Instance == null) {
					flag = false;
					return flag;
				}
				var material = UnityEngine.Resources.Load<Material>("Gore/BruiseSkin");
				if (material != null) {
					GrahamVRSandboxStains.inst = new GameObject("Sandbox Stains").AddComponent<GrahamVRSandboxStains>();
					GrahamVRSandboxStains.inst.mat = new Material(material);
					var a = GrahamVRGoreFX.A;
					if (!(a == null || a.strand == null || !a.strand.HasProperty("_GoreNoiseTex"))) {
						GrahamVRSandboxStains.inst.mat.SetTexture("_GoreNoiseTex", a.strand.GetTexture("_GoreNoiseTex"));
					}
					GrahamVRSandboxStains.inst.block = new MaterialPropertyBlock();
				} else {
					flag = false;
					return flag;
				}
			}
			flag = true;
			return flag;
		}

		public static void OnPlayer(int actor, Transform bone, Vector3 at, Vector3 dir, float strength, bool bruise = true)
		{
			// Rebuilt from native code (token 0x06000502, RVA 0x31670B8)
			if (bone == null) return;
			if (!Ensure()) return;
			Body body = null;
			foreach (var x in inst.bodies)
			{
				if (x.root != null) continue;
				if (x.actor == actor) body = x;
			}
			if (body == null)
			{
				body = new Body { actor = actor };
				inst.bodies.Add(body);
			}
			inst.Add(body, bone, at, dir, strength, bruise);
		}

		public static void OnBody(Transform root, Transform bone, Vector3 at, Vector3 dir, float strength, bool bruise = true)
		{
			// Rebuilt from native code (token 0x06000503, RVA 0x3168048)
			if (root == null) return;
			if (bone == null) return;
			if (!Ensure()) return;
			inst.Add(inst.Of(root, false), bone, at, dir, strength, bruise);
		}

		public static void OnThing(Transform thing, Vector3 at, Vector3 dir, float strength)
		{
			// Rebuilt from native code (token 0x06000504, RVA 0x3168434)
			if (thing == null) return;
			if (!Ensure()) return;
			inst.Add(inst.Of(thing, true), thing, at, dir, strength, false);
		}

		private Body Of(Transform root, bool thing)
		{
			// Rebuilt from native code (token 0x06000505, RVA 0x31681C0)
			foreach (var x in bodies)
			{
				if (x.root == root) return x;
			}
			var body = new Body { root = root, actor = int.MinValue, thing = thing };
			bodies.Add(body);
			return body;
		}

		public static void Died(int actor, Transform corpse)
		{
			// Rebuilt from native code (token 0x06000506, RVA 0x3168574)
			if (GrahamVRSandboxStains.inst == null) return;
			GrahamVRSandboxStains.inst.Over(x => {
				bool flag = default;
				if (x.root != null) {
					flag = false;
				} else {
					flag = x.actor == actor;
				}
				return flag;
			}, corpse);
		}

		public static void Died(Transform npc, Transform corpse)
		{
			// Rebuilt from native code (token 0x06000507, RVA 0x3168850)
			if (GrahamVRSandboxStains.inst == null) return;
			GrahamVRSandboxStains.inst.Over(x => (x.root == npc), corpse);
		}

		private void Over(Predicate<Body> who, Transform corpse)
		{
			// Rebuilt from native code (token 0x06000508, RVA 0x31686D4)
			if (bodies.Count < 1) return;
			var count = bodies.Count;
			do {
				var body = bodies[count - 1];
				if (who.Invoke(body)) {
					GrahamVRSandboxStains.Drop(body);
					if (corpse != null) {
						body.root = corpse;
						body.actor = -0x80000000;
						body.nextScan = 0f;
					} else {
						bodies.RemoveAt(count - 1);
					}
				}
				count--;
			} while (count > 0);
		}

		public static void ClearAll()
		{
			// Rebuilt from native code (token 0x06000509, RVA 0x3168BA8)
			if (GrahamVRSandboxStains.inst == null) return;
			foreach (var current in GrahamVRSandboxStains.inst.bodies) {
				GrahamVRSandboxStains.Drop(current);
			}
			var count = GrahamVRSandboxStains.inst.bodies.Count;
			GrahamVRSandboxStains.inst.bodies.Clear();
			if (count < 1) return;
		}

		public static int Count(int actor, Transform root)
		{
			// Rebuilt from native code (token 0x0600050A, RVA 0x3168DC8)
			if (inst == null) return 0;
			foreach (var x in inst.bodies)
			{
				if (root == null ? (x.root == null && x.actor == actor) : x.root == root)
				{
					return x.marks.Count;
				}
			}
			return 0;
		}

		private void Add(Body b, Transform bone, Vector3 at, Vector3 dir, float strength, bool bruise)
		{
			// Rebuilt from native code (token 0x0600050B, RVA 0x3167504)
			var local = bone.InverseTransformPoint(at);
			foreach (var m in b.marks)
			{
				if (m.bruise != bruise || m.bone != bone.name) continue;
				if ((b.thing || bruise) && !((bone.TransformPoint(m.at) - at).sqrMagnitude < 0.002025f)) continue;
				m.strength = Mathf.Min(Mathf.Max(m.strength, Mathf.Clamp01(strength)) + 0.2f, 1f);
				m.born = Mathf.Max(m.born, Time.time - 6f);
				return;
			}
			if (b.marks.Count >= Max)
			{
				b.marks.RemoveAt(0);
			}
			Vector3 outward;
			if (b.thing)
			{
				outward = Side(bone, at, -dir);
			}
			else
			{
				var axis = bone.childCount > 0 ? (bone.GetChild(0).position - bone.position).normalized : Vector3.up;
				outward = Vector3.ProjectOnPlane(at - bone.position, axis);
				if (outward.sqrMagnitude < 1e-06f)
				{
					outward = -dir;
				}
			}
			var normal = outward.sqrMagnitude > 1e-06f ? outward.normalized : Vector3.forward;
			var down = Mathf.Abs(normal.y) > 0.85f ? Vector3.ProjectOnPlane(dir, normal) : Vector3.ProjectOnPlane(Vector3.down, normal);
			if (down.sqrMagnitude < 1e-04f)
			{
				down = Vector3.Cross(normal, Vector3.right).sqrMagnitude > 0.01f ? Vector3.Cross(normal, Vector3.right) : Vector3.forward;
			}
			down = down.normalized;
			var toLocal = Quaternion.Inverse(bone.rotation);
			b.marks.Add(new Mark
			{
				bone = bone.name,
				at = local,
				side = toLocal * Vector3.Cross(normal, down).normalized,
				down = toLocal * down,
				strength = Mathf.Clamp01(strength),
				seed = UnityEngine.Random.value * 9f,
				bruise = bruise,
				born = Time.time
			});
			b.nextScan = 0f;
		}

		private static Vector3 Side(Transform thing, Vector3 at, Vector3 otherwise)
		{
			// Rebuilt from native code (token 0x0600050C, RVA 0x3169080)
			MeshFilter best = null;
			foreach (var filter in thing.GetComponentsInChildren<MeshFilter>(false))
			{
				if (filter.sharedMesh == null) continue;
				if (filter.GetComponent<GrahamVR.BTM.BtmBloodOverlay>() != null) continue;
				if (best == null || filter.sharedMesh.vertexCount > best.sharedMesh.vertexCount)
				{
					best = filter;
				}
			}
			if (best == null) return otherwise;
			var bounds = best.sharedMesh.bounds;
			var p = best.transform.InverseTransformPoint(at) - bounds.center;
			var face = Vector3.zero;
			var most = 0f;
			for (int i = 0; i < 3; i++)
			{
				var d = p[i] / Mathf.Max(bounds.extents[i], 1e-05f);
				if (Mathf.Abs(d) > most)
				{
					face = Vector3.zero;
					face[i] = Mathf.Sign(d);
					most = Mathf.Abs(d);
				}
			}
			if (!(most > 0f)) return otherwise;
			return best.transform.TransformDirection(face);
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x0600050D, RVA 0x31694E4)
			var head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (bodies.Count < 1) return;
			var count = bodies.Count;
			do {
				var body = bodies[count - 1];
				var marks = body.marks;
				marks.RemoveAll(m => (Time.time - m.born > 102f));
				if (body.marks.Count == 0 || !(body.actor != -0x80000000 || body.root != null) || !(!(Time.time >= body.nextScan) || Scan(body))) {
					GrahamVRSandboxStains.Drop(body);
					bodies.RemoveAt(count - 1);
				} else {
					Draw(body, head);
				}
				count--;
			} while (count > 0);
		}

		private void Draw(Body b, Transform eye)
		{
			// Rebuilt from native code (token 0x0600050E, RVA 0x316A9C8)
			var n = 0;
			for (int i = b.marks.Count - 1; i >= 0 && n < Max; i--)
			{
				var m = b.marks[i];
				if (m.on == null) continue;
				if (m.on.lossyScale.sqrMagnitude < 1e-06f) continue;
				var age = Time.time - m.born;
				var size = Mathf.Clamp01((Stay + DryOff - age) / DryOff) * ((m.bruise ? 1f : 0.8f) * Mathf.Lerp(0.05f, 0.1f, m.strength));
				if (size < 0.002f) continue;
				var pos = m.on.TransformPoint(m.at);
				var side = m.on.rotation * m.side;
				var down = m.on.rotation * m.down;
				P[n] = new Vector4(pos.x, pos.y, pos.z, size);
				S[n] = new Vector4(side.x, side.y, side.z, m.seed);
				D[n] = new Vector4(down.x, down.y, down.z, m.strength);
				var purple = m.bruise ? Mathf.Lerp(0.45f, 1f, Mathf.SmoothStep(0f, 1f, age / 5f)) : 0f;
				A[n] = new Vector4(purple, 1f - Mathf.Exp(age * -0.45f), 0f, b.thing ? 1f : 0f);
				n++;
			}
			var show = n > 0 && (eye == null || ((Vector3)P[0] - eye.position).sqrMagnitude < SeenFrom * SeenFrom);
			if (show)
			{
				block.SetFloat(CountId, n);
				block.SetVectorArray(PId, P);
				block.SetVectorArray(SId, S);
				block.SetVectorArray(DId, D);
				block.SetVectorArray(AId, A);
			}
			foreach (var pair in b.copies)
			{
				var source = pair.Key;
				var copy = pair.Value;
				if (source == null || copy == null) continue;
				var on = false;
				if (show && source.enabled && source.gameObject.activeInHierarchy && source.isVisible)
				{
					var bounds = source.bounds;
					for (int i = 0; i < n; i++)
					{
						if (bounds.SqrDistance(P[i]) < P[i].w * (P[i].w * 49f))
						{
							on = true;
							break;
						}
					}
				}
				if (copy.enabled != on)
				{
					copy.enabled = on;
				}
				if (on)
				{
					copy.SetPropertyBlock(block);
				}
			}
		}

		private bool Scan(Body b)
		{
			// Rebuilt from native code (token 0x0600050F, RVA 0x3169760)
			b.nextScan = Time.time + 1f;
			roots.Clear();
			Transform skeleton = null;
			if (b.root == null)
			{
				var manager = GrahamVR.Networking.GrahamVRNetworkManager.Manager;
				var player = manager == null ? null : manager.GetPlayerByActorId(b.actor);
				if (player == null) return false;
				roots.Add(player.transform);
				var gore = GrahamVR.BTM.GrahamVRBtmGoreBody.Get(b.actor);
				if (gore != null)
				{
					roots.Add(gore.transform);
					if (gore.Rag != null && gore.Rag.DebrisRoot != null)
					{
						roots.Add(gore.Rag.DebrisRoot);
					}
					if (gore.GoreShown)
					{
						skeleton = gore.transform;
					}
				}
				if (skeleton == null)
				{
					RootMotion.FinalIK.VRIK ik = null;
					if (player.photonView != null && player.photonView.IsMine && GrahamVR.Company.GrahamVRLocalPlayer.Root != null)
					{
						var local = GrahamVR.Company.GrahamVRLocalPlayer.Root.root;
						foreach (var skin in local.GetComponentsInChildren<SkinnedMeshRenderer>(false))
						{
							if (skin.enabled && skin.sharedMesh != null && skin.GetComponent<GrahamVR.BTM.BtmBloodOverlay>() == null)
							{
								roots.Add(local);
								ik = local.GetComponentInChildren<RootMotion.FinalIK.VRIK>();
								break;
							}
						}
					}
					if (ik == null)
					{
						ik = GrahamVR.BTM.GrahamVRBtmMonsterAvatars.FindActiveIk(player.transform);
					}
					if (ik != null)
					{
						skeleton = ik.transform;
					}
				}
			}
			else
			{
				roots.Add(b.root);
				var rag = b.thing ? null : b.root.GetComponent<GrahamVRGoreRagdoll>();
				if (rag != null && rag.DebrisRoot != null)
				{
					roots.Add(rag.DebrisRoot);
				}
			}
			foreach (var m in b.marks)
			{
				m.on = b.thing ? b.root : null;
				if (m.on == null && skeleton != null)
				{
					m.on = Find(skeleton, m.bone);
				}
				if (m.on == null)
				{
					m.on = Find(roots[0], m.bone);
				}
			}
			foreach (var root in roots)
			{
				Cover(root, b);
			}
			List<Renderer> dead = null;
			foreach (var pair in b.copies)
			{
				if (pair.Key == null || pair.Value == null)
				{
					if (dead == null)
					{
						dead = new List<Renderer>();
					}
					dead.Add(pair.Key);
					continue;
				}
				var source = pair.Key as SkinnedMeshRenderer;
				var copy = pair.Value as SkinnedMeshRenderer;
				if (source == null || copy == null) continue;
				if (copy.sharedMesh != source.sharedMesh)
				{
					copy.sharedMesh = source.sharedMesh;
					Fill(copy, source.sharedMesh != null ? source.sharedMesh.subMeshCount : 1);
				}
				copy.bones = source.bones;
			}
			if (dead != null)
			{
				foreach (var r in dead)
				{
					if (b.copies[r] != null)
					{
						Destroy(b.copies[r].gameObject);
					}
					b.copies.Remove(r);
				}
			}
			return true;
		}

		private static Transform Find(Transform root, string name)
		{
			// Rebuilt from native code (token 0x06000510, RVA 0x316B1FC)
			root.GetComponentsInChildren(false, found);
			foreach (var t in found)
			{
				if (t.name != name) continue;
				if (t.GetComponent<Renderer>() != null) continue;
				return t;
			}
			return null;
		}

		private void Cover(Transform root, Body b)
		{
			// Rebuilt from native code (token 0x06000511, RVA 0x316B42C)
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			UnityEngine.Mesh sharedMesh = default;
			Renderer renderer = default;
			var componentsInChildren = root.GetComponentsInChildren<Renderer>(false);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				var renderer2 = componentsInChildren[(int)local];
				if (renderer2.enabled) {
					if (!b.copies.ContainsKey(renderer2)) {
						if (renderer2.GetComponent<GrahamVR.BTM.BtmBloodOverlay>() == null) {
							skinnedMeshRenderer = renderer2 as SkinnedMeshRenderer;
							if (skinnedMeshRenderer == null) {
								if (!(!b.thing || !(renderer2 is MeshRenderer))) {
									var meshFilter = renderer2.GetComponent<MeshFilter>();
									if (!(meshFilter == null)) {
										if (!(meshFilter.sharedMesh == null)) {
											var gameObject = GrahamVRSandboxStains.Copy(renderer2);
											gameObject.AddComponent<MeshFilter>().sharedMesh = meshFilter.sharedMesh;
											var meshRenderer = gameObject.AddComponent<MeshRenderer>();
											meshRenderer.enabled = false;
											sharedMesh = meshFilter.sharedMesh;
											renderer = meshRenderer;
											Fill(renderer, sharedMesh.subMeshCount);
											b.copies[renderer2] = renderer;
										}
									}
								}
							} else if (!(skinnedMeshRenderer.sharedMesh == null)) {
								if (!renderer2.name.StartsWith("Cap_")) {
									var skinnedMeshRenderer2 = GrahamVRSandboxStains.Copy(renderer2).AddComponent<SkinnedMeshRenderer>();
									skinnedMeshRenderer2.sharedMesh = skinnedMeshRenderer.sharedMesh;
									skinnedMeshRenderer2.bones = skinnedMeshRenderer.bones;
									skinnedMeshRenderer2.rootBone = skinnedMeshRenderer.rootBone;
									skinnedMeshRenderer2.localBounds = skinnedMeshRenderer.localBounds;
									skinnedMeshRenderer2.updateWhenOffscreen = skinnedMeshRenderer.updateWhenOffscreen;
									skinnedMeshRenderer2.quality = skinnedMeshRenderer.quality;
									skinnedMeshRenderer2.enabled = false;
									sharedMesh = skinnedMeshRenderer.sharedMesh;
									renderer = skinnedMeshRenderer2;
									Fill(renderer, sharedMesh.subMeshCount);
									b.copies[renderer2] = renderer;
								}
							}
						}
					}
				}
			}
		}

		private static GameObject Copy(Renderer r)
		{
			// Rebuilt from native code (token 0x06000512, RVA 0x316BA8C)
			var gameObject = new GameObject("Stains") { layer = r.gameObject.layer };
			gameObject.transform.SetParent(r.transform, false);
			gameObject.AddComponent<GrahamVR.BTM.BtmBloodOverlay>();
			return gameObject;
		}

		private void Fill(Renderer c, int subMeshes)
		{
			// Rebuilt from native code (token 0x06000513, RVA 0x316B970)
			var materials = new Material[Mathf.Max(subMeshes, 1)];
			for (int i = 0; i < materials.Length; i++)
			{
				materials[i] = mat;
			}
			c.sharedMaterials = materials;
			c.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			c.receiveShadows = false;
		}

		private static void Drop(Body b)
		{
			// Rebuilt from native code (token 0x06000514, RVA 0x31689BC)
			foreach (var current in b.copies.Values) {
				if (current == null) {
					continue;
				}
				UnityEngine.Object.Destroy(current.gameObject);
			}
			b.copies.Clear();
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000515, RVA 0x316BB8C)
			foreach (var current in bodies) {
				GrahamVRSandboxStains.Drop(current);
			}
			var count = bodies.Count;
			bodies.Clear();
			if (!(count < 1)) {
			}
			if (mat == null) return;
			UnityEngine.Object.Destroy(mat);
		}

		public GrahamVRSandboxStains()
		{
			// Rebuilt from native code (token 0x06000516, RVA 0x316BD78)
			bodies = new List<Body>();
			P = new Vector4[10];
			S = new Vector4[10];
			D = new Vector4[10];
			A = new Vector4[10];
		}

		static GrahamVRSandboxStains()
		{
			// Rebuilt from native code (token 0x06000517, RVA 0x316BE84)
			GrahamVRSandboxStains.CountId = Shader.PropertyToID("_SlapCount");
			GrahamVRSandboxStains.PId = Shader.PropertyToID("_SlapP");
			GrahamVRSandboxStains.SId = Shader.PropertyToID("_SlapS");
			GrahamVRSandboxStains.DId = Shader.PropertyToID("_SlapD");
			GrahamVRSandboxStains.AId = Shader.PropertyToID("_SlapA");
			GrahamVRSandboxStains.found = new List<Transform>();
			GrahamVRSandboxStains.roots = new List<Transform>();
		}
	}
}
