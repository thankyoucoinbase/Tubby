using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR
{
	[DisallowMultipleComponent]
	public class GrahamVRGlassShard : MonoBehaviour, GrahamVRDamageable
	{
		public const int MaxGeneration = 2;

		private const float MinSplitArea = 0.0008f;

		public GrahamVRBreakableWindow owner;

		public float lifetime;

		public int shardIndex;

		public int generation;

		public bool stuck;

		private MeshFilter filter;

		private MeshRenderer render;

		private BoxCollider box;

		private Rigidbody body;

		private GrahamGlassShardTrigger trigger;

		private Mesh mesh;

		private static MaterialPropertyBlock props;

		private static readonly int PaneSizeId;

		private static readonly int ImpactCountId;

		private static readonly int RespawnId;

		private readonly List<Vector2> poly;

		private Vector2 origin;

		private float area;

		private float born;

		private bool landed;

		internal bool retiring;

		internal float retireT;

		private bool settled;

		private static readonly List<List<Vector2>> splitResult;

		public bool Retiring
		{
			get
			{
				// Rebuilt from native code (token 0x060002E2, RVA 0x3121618)
				return retiring;
			}
		}

		public Vector2 Origin
		{
			get
			{
				// Rebuilt from native code (token 0x060002E3, RVA 0x3121620)
				return origin;
			}
		}

		public static GrahamVRGlassShard CreatePooled()
		{
			// Rebuilt from native code (token 0x060002E4, RVA 0x311F910)
			var gameObject = new GameObject("Glass Shard");
			var grahamVRGlassShard = gameObject.AddComponent<GrahamVRGlassShard>();
			grahamVRGlassShard.filter = gameObject.AddComponent<MeshFilter>();
			grahamVRGlassShard.render = gameObject.AddComponent<MeshRenderer>();
			grahamVRGlassShard.render.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			grahamVRGlassShard.render.receiveShadows = false;
			grahamVRGlassShard.render.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.BlendProbes;
			grahamVRGlassShard.render.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Simple;
			grahamVRGlassShard.render.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
			grahamVRGlassShard.box = gameObject.AddComponent<BoxCollider>();
			grahamVRGlassShard.body = gameObject.AddComponent<Rigidbody>();
			grahamVRGlassShard.body.collisionDetectionMode = CollisionDetectionMode.Discrete;
			grahamVRGlassShard.body.interpolation = RigidbodyInterpolation.None;
			grahamVRGlassShard.body.sleepThreshold = 0.05f;
			GrahamVRGoreFX.LightPhysics(grahamVRGlassShard.body);
			grahamVRGlassShard.mesh = new UnityEngine.Mesh { name = "Glass Piece" };
			grahamVRGlassShard.mesh.MarkDynamic();
			grahamVRGlassShard.filter.sharedMesh = grahamVRGlassShard.mesh;
			var gameObject2 = new GameObject("Hit");
			gameObject2.transform.SetParent(gameObject.transform, false);
			gameObject2.layer = 0;
			var boxCollider = gameObject2.AddComponent<BoxCollider>();
			boxCollider.isTrigger = true;
			grahamVRGlassShard.trigger = gameObject2.AddComponent<GrahamGlassShardTrigger>();
			grahamVRGlassShard.trigger.shard = grahamVRGlassShard;
			grahamVRGlassShard.trigger.box = boxCollider;
			return grahamVRGlassShard;
		}

		public void Setup(GrahamVRBreakableWindow window, List<Vector2> shape, Vector2 shapeOrigin, int index, int gen, bool stuckInFrame, Material material, float thickness)
		{
			// Rebuilt from native code (token 0x060002E5, RVA 0x3121628)
			owner = window;
			shardIndex = index;
			generation = gen;
			stuck = stuckInFrame;
			poly.Clear();
			poly.AddRange(shape);
			origin = shapeOrigin;
			area = GrahamVRBreakableWindow.PolyArea(poly);
			born = Time.time;
			landed = false;
			retiring = false;
			retireT = 0f;
			settled = false;
			transform.localScale = Vector3.one;
			GrahamVRBreakableWindow.BuildPrismInto(mesh, poly, origin, window.paneSize, thickness);
			render.sharedMaterial = material;
			if (props == null) {
				props = new MaterialPropertyBlock();
			}
			props.SetVector(PaneSizeId, new Vector4(window.paneSize.x, window.paneSize.y, 0f, 0f));
			props.SetFloat(ImpactCountId, 0f);
			props.SetFloat(RespawnId, 1f);
			render.SetPropertyBlock(props);
			render.enabled = true;
			Bounds bounds = mesh.bounds;
			Vector3 size = new Vector3(Mathf.Max(0.015f, bounds.size.x), Mathf.Max(0.015f, bounds.size.y), Mathf.Max(bounds.size.z, 0.01f));
			box.center = bounds.center;
			box.size = size;
			box.enabled = true;
			trigger.box.center = bounds.center;
			trigger.box.size = size * 1.15f;
			trigger.gameObject.SetActive(true);
			gameObject.layer = window.shardLayer;
			body.isKinematic = stuckInFrame;
			body.useGravity = !stuckInFrame;
			if (stuckInFrame) return;
			body.mass = Mathf.Max(area * thickness * 2500f, 0.04f);
			body.linearDamping = 0.05f;
			body.angularDamping = 0.2f;
			body.linearVelocity = Vector3.zero;
			body.angularVelocity = Vector3.zero;
		}

		public void Recycle()
		{
			// Rebuilt from native code (token 0x060002E6, RVA 0x3121B70)
			owner = null;
			render.enabled = false;
			box.enabled = false;
			if (!body.isKinematic) {
				body.linearVelocity = Vector3.zero;
				body.angularVelocity = Vector3.zero;
			}
			body.isKinematic = true;
			var instance = GrahamVRGlassDirector.Instance;
			if (instance == null) {
				Destroy(this.gameObject); return;
			}
			instance.ReturnShard(this);
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060002E7, RVA 0x3121D48)
			if (mesh == null) return;
			Destroy(mesh);
		}

		public void Retire()
		{
			// Rebuilt from native code (token 0x060002E8, RVA 0x311F098)
			if (!retiring) {
				retireT = 0f;
				retiring = true;
			}
		}

		public void Launch(Vector3 velocity, Vector3 spin)
		{
			// Rebuilt from native code (token 0x060002E9, RVA 0x311E2A8)
			if (body.isKinematic) return;
			body.linearVelocity = velocity;
			body.angularVelocity = spin;
			settled = false;
		}

		public void TakeDamage(float amount, Vector3 point)
		{
			// Rebuilt from native code (token 0x060002EA, RVA 0x3121DD8)
			if (!(amount < 0.5f)) {
				BreakLocally(true);
			}
		}

		public void Struck(float speed)
		{
			// Rebuilt from native code (token 0x060002EB, RVA 0x3121EB0)
			if (!(speed < 1.6f)) {
				BreakLocally(true);
			}
		}

		private void OnCollisionEnter(Collision c)
		{
			// Rebuilt from native code (token 0x060002EC, RVA 0x3121ECC)
			if (retiring) return;
			var relativeVelocity = c.relativeVelocity;
			if (!landed) {
				var flag = owner != null;
				if (!(!(Mathf.Sqrt(relativeVelocity.z * relativeVelocity.z + (relativeVelocity.x * relativeVelocity.x + relativeVelocity.y * relativeVelocity.y)) >= 1.2f) || !flag)) {
					landed = true;
					owner.ShardLanded(this.transform.position, Mathf.Sqrt(relativeVelocity.z * relativeVelocity.z + (relativeVelocity.x * relativeVelocity.x + relativeVelocity.y * relativeVelocity.y)));
				}
			}
			var rigidbody = c.rigidbody;
			if (rigidbody == null) return;
			if (!(Mathf.Sqrt(relativeVelocity.z * relativeVelocity.z + (relativeVelocity.x * relativeVelocity.x + relativeVelocity.y * relativeVelocity.y)) > 3.5f)) return;
			if (rigidbody.isKinematic) return;
			if (!(rigidbody.mass > 1.5f)) return;
			if (rigidbody.GetComponent<GrahamVRGlassShard>() != null) return;
			BreakLocally(true);
		}

		public void BreakLocally(bool network)
		{
			// Rebuilt from native code (token 0x060002ED, RVA 0x3121DF0)
			if (!retiring) {
				var num = UnityEngine.Random.Range(1, 100000);
				if (network) {
					if (owner != null) {
						owner.ReportShardBreak(shardIndex, num);
					}
				}
				Break(num);
			}
		}

		public void Break(int seed)
		{
			// Rebuilt from native code (token 0x060002EE, RVA 0x31220F0)
			bool num = default;
			if (!retiring) {
				var grahamVRBreakableWindow = owner;
				var position = this.transform.position;
				if (grahamVRBreakableWindow == null || !(generation <= 1)) {
					num = false;
				} else {
					num = area > 8e-04f;
				}
				if (grahamVRBreakableWindow != null) {
					grahamVRBreakableWindow.ShardBroke(position, num, generation);
				}
				if (num) {
					var random = new System.Random(seed);
					var list = GrahamVRGlassShard.Split(poly, random);
					for (int local = 0; local < list.Count; local++) {
						if (!(GrahamVRBreakableWindow.PolyArea(list[local]) < 8e-05f)) {
							grahamVRBreakableWindow.SpawnChildShard(list[local], this, local + (shardIndex << 2), generation + 1, random);
						}
						if ((ulong)local > (ulong)(1)) {
							break;
						}
					}
				}
				if (grahamVRBreakableWindow != null) {
					grahamVRBreakableWindow.ForgetShard(this);
				}
				Recycle(); return;
			}
		}

		private static List<List<Vector2>> Split(List<Vector2> p, System.Random rng)
		{
			// Rebuilt from native code (token 0x060002EF, RVA 0x31223C4)
			splitResult.Clear();
			Vector2 center = GrahamVRBreakableWindow.PolyCentroid(p);
			float angle = (float)rng.NextDouble() * Mathf.PI;
			Vector2 normal = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
			Vector2 through = center + normal * (((float)rng.NextDouble() - 0.5f) * 0.25f);
			List<Vector2> a = GrahamVRBreakableWindow.HalfPlane(p, through, normal);
			List<Vector2> b = GrahamVRBreakableWindow.HalfPlane(p, through, -normal);
			if (a.Count < 3 || b.Count < 3) {
				splitResult.Add(new List<Vector2>(p));
				return splitResult;
			}
			List<Vector2> bigger = GrahamVRBreakableWindow.PolyArea(a) >= GrahamVRBreakableWindow.PolyArea(b) ? a : b;
			float angle2 = angle + ((float)rng.NextDouble() * 0.3f + 0.35f) * Mathf.PI;
			Vector2 normal2 = new Vector2(Mathf.Cos(angle2), Mathf.Sin(angle2));
			Vector2 center2 = GrahamVRBreakableWindow.PolyCentroid(bigger);
			List<Vector2> c = GrahamVRBreakableWindow.HalfPlane(bigger, center2, normal2);
			List<Vector2> d = GrahamVRBreakableWindow.HalfPlane(bigger, center2, -normal2);
			splitResult.Add(bigger == a ? b : a);
			if (c.Count < 3 || d.Count < 3) {
				splitResult.Add(bigger);
				return splitResult;
			}
			splitResult.Add(c);
			splitResult.Add(d);
			return splitResult;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060002F0, RVA 0x312295C)
			if (!retiring) {
				if (stuck) return;
				if (!settled) {
					if (body.IsSleeping()) {
						settled = true;
						body.isKinematic = true;
					}
				}
				if (!(Time.time - born > lifetime)) return;
				if (retiring) return;
				retireT = 0f;
				retiring = true;
				return;
			}
			var deltaTime = Time.deltaTime;
			var local = retireT + (deltaTime + deltaTime);
			retireT = retireT + (deltaTime + deltaTime);
			if (local >= 1f) {
				if (owner != null) {
					owner.ForgetShard(this);
				}
				Recycle(); return;
			}
			this.transform.localScale = new Vector3((1f - retireT) * Vector3.one.x, Vector3.one.y * (1f - retireT), Vector3.one.z * (1f - retireT));
		}

		public GrahamVRGlassShard()
		{
			// Rebuilt from native code (token 0x060002F1, RVA 0x3122B10)
			lifetime = 7f;
			poly = new List<Vector2>();
		}

		static GrahamVRGlassShard()
		{
			// Rebuilt from native code (token 0x060002F2, RVA 0x3122BA0)
			GrahamVRGlassShard.PaneSizeId = Shader.PropertyToID("_PaneSize");
			GrahamVRGlassShard.ImpactCountId = Shader.PropertyToID("_ImpactCount");
			GrahamVRGlassShard.RespawnId = Shader.PropertyToID("_Respawn");
			GrahamVRGlassShard.splitResult = new List<List<Vector2>>();
		}
	}
}
