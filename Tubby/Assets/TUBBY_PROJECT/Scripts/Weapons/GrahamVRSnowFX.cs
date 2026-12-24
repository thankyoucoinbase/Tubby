using System;
using System.Collections.Generic;
using GrahamVR.Bots;
using GrahamVR.Networking;
using Photon.Pun;
using UnityEngine;
using UnityEngine.Rendering;

namespace GrahamVR.Company
{
	public class GrahamVRSnowFX : MonoBehaviour
	{
		[Serializable]
		public class Look
		{
			public Mesh ball;

			public Mesh lump;

			public Mesh[] mounds;

			public Material snow;

			public Material powder;

			public Material flakes;

			public Material coat;
		}

		private class Ball
		{
			public Transform t;

			public Vector3 velocity;

			public Vector3 spin;

			public float radius;

			public float born;

			public float trail;

			public GrahamVRSnowCannon from;

			public int id;

			public int mask;

			public bool mine;

			public bool flying;

			public bool byHand;
		}

		private class Mound
		{
			public Transform t;

			public MeshFilter mesh;

			public Transform on;

			public Vector3 localPos;

			public Quaternion localRot;

			public bool sticks;

			public bool active;

			public float born;

			public float stay;

			public Vector3 size;

			public int balls;
		}

		private const int MaxMounds = 80;

		private const float MoundStay = 16f;

		private const float HeapStay = 45f;

		private const float MoundMelt = 5f;

		private const float BallLife = 6f;

		private static GrahamVRSnowFX instance;

		private Look look;

		private ParticleSystem powder;

		private ParticleSystem lumps;

		private ParticleSystem flakes;

		private readonly List<Ball> balls;

		private readonly Mound[] mounds;

		private int nextMound;

		private readonly RaycastHit[] hits;

		private GrahamVRSnowHands hands;

		private Ball lastBall;

		private const int HandMask = 4563;

		private readonly List<AudioSource> voices;

		private int nextVoice;

		public int FlyingBalls
		{
			get
			{
				// Rebuilt from native code (token 0x060015E4, RVA 0x30D6D98)
				int count = 0;
				foreach (Ball b in balls)
				{
					if (b.flying) count++;
				}
				return count;
			}
		}

		public int StuckMounds
		{
			get
			{
				// Rebuilt from native code (token 0x060015E5, RVA 0x30D6ED4)
				int count = 0;
				foreach (Mound m in mounds)
				{
					if (m != null && m.active) count++;
				}
				return count;
			}
		}

		public Look TheLook
		{
			get
			{
				// Rebuilt from native code (token 0x060015E7, RVA 0x30D74E0)
				return look;
			}
		}

		public static GrahamVRSnowFX Get(Look look)
		{
			// Rebuilt from native code (token 0x060015E6, RVA 0x30D35B4)
			if (!(GrahamVRSnowFX.instance != null)) {
				GrahamVRSnowFX.instance = new GameObject("Snow Effects").AddComponent<GrahamVRSnowFX>();
				GrahamVRSnowFX.instance.Build(look);
				var instance2 = GrahamVRSnowFX.instance;
				instance2.hands = instance2.gameObject.AddComponent<GrahamVRSnowHands>();
			}
			return GrahamVRSnowFX.instance;
		}

		private static bool IsPerson(Collider c)
		{
			// Rebuilt from native code (token 0x060015E8, RVA 0x30D74E8)
			if (!GrahamVRSnowFX.IsLocalPlayer(c)) {
				return c.GetComponentInParent<GrahamVRSandboxPlayerHitbox>() != null;
			}
			return true;
		}

		public static bool IsLocalPlayer(Collider c)
		{
			// Rebuilt from native code (token 0x060015E9, RVA 0x30D6B4C)
			var root = GrahamVRLocalPlayer.Root;
			if (root == null) {
				return false;
			}
			if (c == null) {
				return false;
			}
			return c.transform.IsChildOf(root);
		}

		private void Build(Look l)
		{
			// Rebuilt from native code (token 0x060015EA, RVA 0x30D6F38)
			look = l;
			powder = MakeSystem("Powder", l.powder, 120);
			ParticleSystem.MainModule main = powder.main;
			main.gravityModifier = 0.03f;
			Slow(powder, 0.12f, 0.12f);
			Grow(powder, 1f, 2.6f);
			Fade(powder, 0.05f, 0.35f);
			Sheet(powder);
			ParticleSystem.RotationOverLifetimeModule rotation = powder.rotationOverLifetime;
			rotation.enabled = true;
			rotation.z = new ParticleSystem.MinMaxCurve(-0.4f, 0.4f);
			flakes = MakeSystem("Flakes", l.flakes, 480);
			main = flakes.main;
			main.gravityModifier = 0.055f;
			Slow(flakes, 0.07f, 0.35f);
			Fade(flakes, 0.03f, 0.7f);
			Sheet(flakes);
			ParticleSystem.NoiseModule noise = flakes.noise;
			noise.enabled = true;
			noise.strength = 0.22f;
			noise.frequency = 0.5f;
			noise.scrollSpeed = 0.2f;
			noise.quality = ParticleSystemNoiseQuality.Low;
			rotation = flakes.rotationOverLifetime;
			rotation.enabled = true;
			rotation.z = new ParticleSystem.MinMaxCurve(-1.5f, 1.5f);
			lumps = MakeSystem("Lumps", l.snow, 150);
			main = lumps.main;
			main.gravityModifier = 1f;
			main.startRotation3D = true;
			ParticleSystem.SizeOverLifetimeModule size = lumps.sizeOverLifetime;
			size.enabled = true;
			size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.6f, 0.85f), new Keyframe(1f, 0f)));
			ParticleSystemRenderer renderer = lumps.GetComponent<ParticleSystemRenderer>();
			renderer.renderMode = ParticleSystemRenderMode.Mesh;
			renderer.mesh = l.lump;
			renderer.alignment = ParticleSystemRenderSpace.World;
			renderer.lightProbeUsage = LightProbeUsage.BlendProbes;
		}

		private ParticleSystem MakeSystem(string name, Material mat, int max)
		{
			// Rebuilt from native code (token 0x060015EB, RVA 0x30D7590)
			GameObject go = new GameObject(name);
			go.transform.SetParent(transform, false);
			ParticleSystem ps = go.AddComponent<ParticleSystem>();
			ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
			ParticleSystem.MainModule main = ps.main;
			main.playOnAwake = false;
			main.loop = true;
			main.simulationSpace = ParticleSystemSimulationSpace.World;
			main.maxParticles = max;
			ParticleSystem.EmissionModule emission = ps.emission;
			emission.enabled = false;
			ParticleSystem.ShapeModule shape = ps.shape;
			shape.enabled = false;
			ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
			renderer.sharedMaterial = mat;
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			renderer.receiveShadows = false;
			renderer.sortMode = ParticleSystemSortMode.None;
			ps.Play();
			return ps;
		}

		private static void Slow(ParticleSystem ps, float dampen, float speed)
		{
			// Rebuilt from native code (token 0x060015EC, RVA 0x30D778C)
			var limitVelocityOverLifetime = ps.limitVelocityOverLifetime;
			limitVelocityOverLifetime.enabled = true;
			limitVelocityOverLifetime.dampen = dampen;
			limitVelocityOverLifetime.limit = (ParticleSystem.MinMaxCurve)speed;
		}

		private static void Grow(ParticleSystem ps, float from, float to)
		{
			// Rebuilt from native code (token 0x060015ED, RVA 0x30D780C)
			ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
			size.enabled = true;
			size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, from, 0f, 9f), new Keyframe(0.3f, Mathf.Lerp(from, to, 0.75f)), new Keyframe(1f, to)));
		}

		private static void Fade(ParticleSystem ps, float full, float hold)
		{
			// Rebuilt from native code (token 0x060015EE, RVA 0x30D79E8)
			var colorOverLifetime = ps.colorOverLifetime;
			colorOverLifetime.enabled = true;
			var gradient = new Gradient();
			var gradientColorKeyArray = new GradientColorKey[2];
			GradientColorKey gradientColorKey2 = new GradientColorKey(new Color(1f, 1f, 1f, 1f), 0);
			var r = gradientColorKey2.color.r;
			var g = gradientColorKey2.color.g;
			var b = gradientColorKey2.color.b;
			var a = gradientColorKey2.color.a;
			var time = gradientColorKey2.time;
			gradientColorKeyArray[0].color.r = r;
			gradientColorKeyArray[0].color.g = g;
			gradientColorKeyArray[0].color.b = b;
			gradientColorKeyArray[0].color.a = a;
			gradientColorKeyArray[0].time = time;
			GradientColorKey gradientColorKey = new GradientColorKey(new Color(1f, 1f, 1f, 1f), 1f);
			var r_2 = gradientColorKey.color.r;
			var g_2 = gradientColorKey.color.g;
			var b_2 = gradientColorKey.color.b;
			var a_2 = gradientColorKey.color.a;
			gradientColorKeyArray[1].time = gradientColorKey.time;
			gradientColorKeyArray[1].color.r = r_2;
			gradientColorKeyArray[1].color.g = g_2;
			gradientColorKeyArray[1].color.b = b_2;
			gradientColorKeyArray[1].color.a = a_2;
			var gradientAlphaKeyArray = new GradientAlphaKey[4];
			GradientAlphaKey gradientAlphaKey4 = new GradientAlphaKey(0, 0);
			var alpha = gradientAlphaKey4.alpha;
			var time2 = gradientAlphaKey4.time;
			gradientAlphaKeyArray[0].alpha = alpha;
			gradientAlphaKeyArray[0].time = time2;
			GradientAlphaKey gradientAlphaKey3 = new GradientAlphaKey(1f, full);
			var alpha2 = gradientAlphaKey3.alpha;
			var time3 = gradientAlphaKey3.time;
			gradientAlphaKeyArray[1].alpha = alpha2;
			gradientAlphaKeyArray[1].time = time3;
			GradientAlphaKey gradientAlphaKey2 = new GradientAlphaKey(0.75f, hold);
			gradientAlphaKeyArray[2].alpha = gradientAlphaKey2.alpha;
			gradientAlphaKeyArray[2].time = gradientAlphaKey2.time;
			GradientAlphaKey gradientAlphaKey = new GradientAlphaKey(0, 1f);
			gradientAlphaKeyArray[3].alpha = gradientAlphaKey.alpha;
			gradientAlphaKeyArray[3].time = gradientAlphaKey.time;
			gradient.SetKeys(gradientColorKeyArray, gradientAlphaKeyArray);
			colorOverLifetime.color = (ParticleSystem.MinMaxGradient)gradient;
		}

		private static void Sheet(ParticleSystem ps)
		{
			// Rebuilt from native code (token 0x060015EF, RVA 0x30D7C60)
			ParticleSystem.TextureSheetAnimationModule sheet = ps.textureSheetAnimation;
			sheet.enabled = true;
			sheet.numTilesX = 2;
			sheet.numTilesY = 2;
			sheet.animation = ParticleSystemAnimationType.WholeSheet;
			sheet.frameOverTime = new ParticleSystem.MinMaxCurve(0f);
			sheet.startFrame = new ParticleSystem.MinMaxCurve(0f, 3.999f);
		}

		private static Color Lit(float alpha)
		{
			// Rebuilt from native code (token 0x060015F0, RVA 0x30D7D30)
			var ambientSkyColor = RenderSettings.ambientSkyColor;
			var local = ((ambientSkyColor.r > (ambientSkyColor.g > ambientSkyColor.b ? ambientSkyColor.g : ambientSkyColor.b) ? ambientSkyColor.r : (ambientSkyColor.g > ambientSkyColor.b ? ambientSkyColor.g : ambientSkyColor.b)) < 0.01f ? 0.01f : (ambientSkyColor.r > (ambientSkyColor.g > ambientSkyColor.b ? ambientSkyColor.g : ambientSkyColor.b) ? ambientSkyColor.r : (ambientSkyColor.g > ambientSkyColor.b ? ambientSkyColor.g : ambientSkyColor.b))) * 1.1f;
			return new Color(((ambientSkyColor.r / ((ambientSkyColor.r > (ambientSkyColor.g > ambientSkyColor.b ? ambientSkyColor.g : ambientSkyColor.b) ? ambientSkyColor.r : (ambientSkyColor.g > ambientSkyColor.b ? ambientSkyColor.g : ambientSkyColor.b)) < 0.01f ? 0.01f : (ambientSkyColor.r > (ambientSkyColor.g > ambientSkyColor.b ? ambientSkyColor.g : ambientSkyColor.b) ? ambientSkyColor.r : (ambientSkyColor.g > ambientSkyColor.b ? ambientSkyColor.g : ambientSkyColor.b))) + -1f) * 0.25f + 1f) * ((local + 0.3f) < 0 ? 0 : (local + 0.3f > 1f ? 1f : local + 0.3f) * 0.9f), ((ambientSkyColor.g / ((ambientSkyColor.r > (ambientSkyColor.g > ambientSkyColor.b ? ambientSkyColor.g : ambientSkyColor.b) ? ambientSkyColor.r : (ambientSkyColor.g > ambientSkyColor.b ? ambientSkyColor.g : ambientSkyColor.b)) < 0.01f ? 0.01f : (ambientSkyColor.r > (ambientSkyColor.g > ambientSkyColor.b ? ambientSkyColor.g : ambientSkyColor.b) ? ambientSkyColor.r : (ambientSkyColor.g > ambientSkyColor.b ? ambientSkyColor.g : ambientSkyColor.b))) + -1f) * 0.25f + 1f) * ((local + 0.3f) < 0 ? 0 : (local + 0.3f > 1f ? 1f : local + 0.3f) * 0.9f), ((ambientSkyColor.b / ((ambientSkyColor.r > (ambientSkyColor.g > ambientSkyColor.b ? ambientSkyColor.g : ambientSkyColor.b) ? ambientSkyColor.r : (ambientSkyColor.g > ambientSkyColor.b ? ambientSkyColor.g : ambientSkyColor.b)) < 0.01f ? 0.01f : (ambientSkyColor.r > (ambientSkyColor.g > ambientSkyColor.b ? ambientSkyColor.g : ambientSkyColor.b) ? ambientSkyColor.r : (ambientSkyColor.g > ambientSkyColor.b ? ambientSkyColor.g : ambientSkyColor.b))) + -1f) * 0.25f + 1f) * ((local + 0.3f) < 0 ? 0 : (local + 0.3f > 1f ? 1f : local + 0.3f) * 0.9f), alpha);
		}

		private static Vector3 Out(Vector3 along, float spread)
		{
			// Rebuilt from native code (token 0x060015F1, RVA 0x30D7DF8)
			float x;
			float y;
			float z;
			var insideUnitSphere = UnityEngine.Random.insideUnitSphere;
			var local = (along.z + insideUnitSphere.z * spread) * (along.z + insideUnitSphere.z * spread) + ((along.x + insideUnitSphere.x * spread) * (along.x + insideUnitSphere.x * spread) + (along.y + insideUnitSphere.y * spread) * (along.y + insideUnitSphere.y * spread));
			if (!(Mathf.Sqrt(local) > 1e-05f)) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				x = (along.x + insideUnitSphere.x * spread) / Mathf.Sqrt(local);
				y = (along.y + insideUnitSphere.y * spread) / Mathf.Sqrt(local);
				z = (along.z + insideUnitSphere.z * spread) / Mathf.Sqrt(local);
			}
			return new Vector3(x, y, z);
		}

		private void Powder(Vector3 at, Vector3 velocity, float size, float life, float alpha)
		{
			// Rebuilt from native code (token 0x060015F2, RVA 0x30D7EF4)
			ParticleSystem.EmitParams emit = new ParticleSystem.EmitParams();
			emit.position = at;
			emit.velocity = velocity;
			emit.startSize = size;
			emit.startLifetime = life;
			emit.startColor = Lit(alpha);
			emit.rotation = UnityEngine.Random.Range(0f, 360f);
			powder.Emit(emit, 1);
		}

		private void Flake(Vector3 at, Vector3 velocity, float size, float life)
		{
			// Rebuilt from native code (token 0x060015F3, RVA 0x30D8028)
			ParticleSystem.EmitParams emit = new ParticleSystem.EmitParams();
			emit.position = at;
			emit.velocity = velocity;
			emit.startSize = size;
			emit.startLifetime = life;
			emit.startColor = Lit(0.95f);
			emit.rotation = UnityEngine.Random.Range(0f, 360f);
			flakes.Emit(emit, 1);
		}

		private void Lump(Vector3 at, Vector3 velocity, float size, float life)
		{
			// Rebuilt from native code (token 0x060015F4, RVA 0x30D815C)
			ParticleSystem.EmitParams emit = new ParticleSystem.EmitParams();
			emit.position = at;
			emit.velocity = velocity;
			emit.startSize = size;
			emit.startLifetime = life;
			emit.startColor = Color.white;
			emit.rotation3D = UnityEngine.Random.insideUnitSphere * 180f;
			emit.angularVelocity3D = UnityEngine.Random.insideUnitSphere * 400f;
			lumps.Emit(emit, 1);
		}

		public void Muzzle(Vector3 at, Vector3 dir)
		{
			// Rebuilt from native code (token 0x060015F5, RVA 0x30D3734)
			var local = 7;
			while (true) {
				var insideUnitSphere = UnityEngine.Random.insideUnitSphere;
				var vector3 = GrahamVRSnowFX.Out(dir, 0.35f);
				var num = UnityEngine.Random.Range(1f, 4.5f);
				var num2 = UnityEngine.Random.Range(0.1f, 0.2f);
				var num3 = UnityEngine.Random.Range(0.5f, 1f);
				Powder(new Vector3(at.x + insideUnitSphere.x * 0.05f, at.y + insideUnitSphere.y * 0.05f, at.z + insideUnitSphere.z * 0.05f), new Vector3(vector3.x * num, vector3.y * num, vector3.z * num), num2, num3, 0.4f);
				if (local != 1) {
					local--;
					continue;
				}
				break;
			}
			var local2 = 22;
			while (true) {
				var insideUnitSphere2 = UnityEngine.Random.insideUnitSphere;
				var vector32 = GrahamVRSnowFX.Out(dir, 0.5f);
				var num4 = UnityEngine.Random.Range(1.5f, 7f);
				var num5 = UnityEngine.Random.Range(0.012f, 0.026f);
				var num6 = UnityEngine.Random.Range(1.2f, 2.6f);
				Flake(new Vector3(at.x + insideUnitSphere2.x * 0.07f, at.y + insideUnitSphere2.y * 0.07f, at.z + insideUnitSphere2.z * 0.07f), new Vector3(vector32.x * num4, vector32.y * num4, vector32.z * num4), num5, num6);
				if (local2 != 1) {
					local2--;
					continue;
				}
				break;
			}
			var local3 = 6;
			while (true) {
				var insideUnitSphere3 = UnityEngine.Random.insideUnitSphere;
				var vector33 = GrahamVRSnowFX.Out(dir, 0.4f);
				var num7 = UnityEngine.Random.Range(2f, 6f);
				var num8 = UnityEngine.Random.Range(0.012f, 0.03f);
				var num9 = UnityEngine.Random.Range(0.4f, 0.8f);
				Lump(new Vector3(at.x + insideUnitSphere3.x * 0.06f, at.y + insideUnitSphere3.y * 0.06f, at.z + insideUnitSphere3.z * 0.06f), new Vector3(vector33.x * num7, vector33.y * num7, vector33.z * num7), num8, num9);
				if (local3 != 1) {
					local3--;
					continue;
				}
				break;
			}
		}

		public void Throw(GrahamVRSnowCannon from, int id, Vector3 at, Vector3 velocity, float radius, int mask, bool mine)
		{
			// Rebuilt from native code (token 0x060015F6, RVA 0x30D3A8C)
			Ball ball = null;
			foreach (Ball b in balls)
			{
				if (!b.flying)
				{
					ball = b;
					break;
				}
			}
			if (ball == null)
			{
				GameObject go = new GameObject("Snowball");
				go.transform.SetParent(transform, false);
				go.AddComponent<MeshFilter>().sharedMesh = look.ball;
				MeshRenderer renderer = go.AddComponent<MeshRenderer>();
				renderer.sharedMaterial = look.snow;
				renderer.shadowCastingMode = ShadowCastingMode.Off;
				ball = new Ball { t = go.transform };
				balls.Add(ball);
			}
			ball.from = from;
			ball.velocity = velocity;
			ball.radius = radius;
			ball.id = id;
			ball.mask = mask;
			ball.mine = mine;
			ball.byHand = false;
			lastBall = ball;
			ball.trail = 0f;
			ball.born = Time.time;
			ball.spin = UnityEngine.Random.onUnitSphere * 420f;
			ball.flying = true;
			ball.t.position = at;
			ball.t.rotation = UnityEngine.Random.rotation;
			ball.t.localScale = Vector3.one * radius;
			ball.t.gameObject.SetActive(true);
		}

		public void ThrowByHand(int id, Vector3 at, Vector3 velocity, float radius, bool mine)
		{
			// Rebuilt from native code (token 0x060015F7, RVA 0x30D82CC)
			Throw(null, id, at, velocity, radius, 0x11D3, mine);
			lastBall.byHand = true;
		}

		public bool TakeSnow(Vector3 hand, float reach)
		{
			// Rebuilt from native code (token 0x060015F8, RVA 0x30D8304)
			float num;
			Mound mound;
			Mound mound2;
			if (mounds.Length < 1) {
				mound2 = null;
			} else {
				var num2 = reach;
				Mound mound3 = null;
				var local = 0;
				var num3 = mounds.Length & 0xFFFFFFFF;
				while (true) {
					if (mounds[local] == null) {
						num = num2;
						mound = mound3;
					} else if (!mounds[local].active) {
						num = num2;
						mound = mound3;
					} else if (mounds[local].balls < 1) {
						num = num2;
						mound = mound3;
					} else {
						var position = mounds[local].t.position;
						var local2 = (Mathf.Abs(hand.y - position.y) + -0.12f < 0 ? 0 : Mathf.Abs(hand.y - position.y) + -0.12f) + (Mathf.Sqrt((hand.x - position.x) * (hand.x - position.x) + (hand.z - position.z) * (hand.z - position.z)) + mounds[local].size.x * -0.7f < 0 ? 0 : Mathf.Sqrt((hand.x - position.x) * (hand.x - position.x) + (hand.z - position.z) * (hand.z - position.z)) + mounds[local].size.x * -0.7f);
						if (!(local2 < num2)) {
							num = num2;
							mound = mound3;
						} else {
							num = local2;
							mound = mounds[local];
						}
					}
					if (local + 1 < (int)mounds.Length) {
						num2 = num;
						mound3 = mound;
						local++;
						num3 = mounds.Length;
						continue;
					}
					break;
				}
				if (mound != null) {
					var mound4 = mound;
					var local3 = 10;
					while (true) {
						var insideUnitSphere = UnityEngine.Random.insideUnitSphere;
						var insideUnitSphere2 = UnityEngine.Random.insideUnitSphere;
						var num4 = UnityEngine.Random.Range(0.012f, 0.025f);
						var num5 = UnityEngine.Random.Range(0.6f, 1.4f);
						Flake(new Vector3(hand.x + insideUnitSphere.x * 0.06f, hand.y + insideUnitSphere.y * 0.06f, hand.z + insideUnitSphere.z * 0.06f), new Vector3(insideUnitSphere2.x * 0.8f, insideUnitSphere2.y * 0.8f, insideUnitSphere2.z * 0.8f), num4, num5);
						if (local3 != 1) {
							local3--;
							continue;
						}
						break;
					}
					mound4.balls = mound4.balls - 1;
					var local4 = mound4.size.z * 0.82f;
					mound4.size.z = local4;
					var local5 = mound4.size.x * 0.82f;
					var local6 = mound4.size.y * 0.82f;
					var t = mound4.t;
					mound4.size.x = local5;
					mound4.size.y = local6;
					t.localScale = new Vector3(local5, local6, local4);
					if (mound4.balls > 0) {
						mound2 = mound4;
					} else {
						var time = Time.time;
						mound4.born = (mound4.born < time - mound4.stay ? mound4.born : time - mound4.stay);
						mound2 = mound4;
					}
				} else {
					mound2 = null;
				}
			}
			return mound2 != null;
		}

		public void Knock(Vector3 from, float speed, int by)
		{
			// Rebuilt from native code (token 0x060015F9, RVA 0x30D607C)
			float num;
			float num2;
			float num3;
			var center = GrahamVRLocalPlayer.Center;
			var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
			if (local < Mathf.Epsilon) {
				num = center.x - from.x;
				num2 = center.y - from.y;
				num3 = center.z - from.z;
			} else {
				var local2 = (center.z - from.z) * Vector3.up.z + ((center.x - from.x) * Vector3.up.x + (center.y - from.y) * Vector3.up.y);
				num = center.x - from.x - Vector3.up.x * local2 / local;
				num2 = center.y - from.y - Vector3.up.y * local2 / local;
				num3 = center.z - from.z - Vector3.up.z * local2 / local;
			}
			float x;
			float y;
			float z;
			if (!(num * num + num2 * num2 + num3 * num3 > 0.01f) || !(Mathf.Sqrt(num * num + num2 * num2 + num3 * num3) > 1e-05f)) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				x = num / Mathf.Sqrt(num * num + num2 * num2 + num3 * num3);
				y = num2 / Mathf.Sqrt(num * num + num2 * num2 + num3 * num3);
				z = num3 / Mathf.Sqrt(num * num + num2 * num2 + num3 * num3);
			}
			var local3 = x * speed + speed * 0.35f * Vector3.up.x;
			var local4 = y * speed + speed * 0.35f * Vector3.up.y;
			var local5 = z * speed + speed * 0.35f * Vector3.up.z;
			if (GrahamVRSandboxCombat.Instance == null) {
				GrahamVRLocalPlayer.Knock(new Vector3(local3, local4, local5));
				return;
			}
			GrahamVRSandboxCombat.Instance.ShoveBy(new Vector3(local3, local4, local5), by);
		}

		public void Shed(Vector3 at, Vector3 size)
		{
			// Rebuilt from native code (token 0x060015FA, RVA 0x30D85F8)
			float x;
			float y;
			float z;
			var local = 60;
			while (true) {
				var num = UnityEngine.Random.Range(-0.5f, 0.5f);
				var num2 = UnityEngine.Random.Range(-0.5f, 0.5f);
				var num3 = UnityEngine.Random.Range(-0.5f, 0.5f);
				if (!(Mathf.Sqrt(size.z * num3 * (size.z * num3) + (size.x * num * (size.x * num) + size.y * num2 * (size.y * num2))) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					var sqrtResult = Mathf.Sqrt(size.z * num3 * (size.z * num3) + (size.x * num * (size.x * num) + size.y * num2 * (size.y * num2)));
					var sqrtResult2 = Mathf.Sqrt(size.z * num3 * (size.z * num3) + (size.x * num * (size.x * num) + size.y * num2 * (size.y * num2)));
					var local2 = size.z * num3 / Mathf.Sqrt(size.z * num3 * (size.z * num3) + (size.x * num * (size.x * num) + size.y * num2 * (size.y * num2)));
					x = size.x * num / sqrtResult;
					y = size.y * num2 / sqrtResult2;
					z = local2;
				}
				var num4 = UnityEngine.Random.Range(1f, 4f);
				var local3 = z * num4 + Vector3.up.z * 1.5f;
				var local4 = x * num4 + Vector3.up.x * 1.5f;
				var local5 = y * num4 + Vector3.up.y * 1.5f;
				var num5 = UnityEngine.Random.Range(0.03f, 0.09f);
				var num6 = UnityEngine.Random.Range(0.6f, 1.2f);
				Lump(new Vector3(at.x + size.x * num, at.y + size.y * num2, at.z + size.z * num3), new Vector3(local4, local5, local3), num5, num6);
				if (local != 1) {
					local--;
					continue;
				}
				break;
			}
			var local6 = 40;
			while (true) {
				var insideUnitSphere = UnityEngine.Random.insideUnitSphere;
				var insideUnitSphere2 = UnityEngine.Random.insideUnitSphere;
				var num7 = UnityEngine.Random.Range(0.015f, 0.035f);
				var num8 = UnityEngine.Random.Range(1f, 2.5f);
				Flake(new Vector3(at.x + size.y * insideUnitSphere.x * 0.4f, at.y + size.y * insideUnitSphere.y * 0.4f, at.z + size.y * insideUnitSphere.z * 0.4f), new Vector3(insideUnitSphere2.x * 2.5f, insideUnitSphere2.y * 2.5f, insideUnitSphere2.z * 2.5f), num7, num8);
				if (local6 != 1) {
					local6--;
					continue;
				}
				break;
			}
			var local7 = 10;
			while (true) {
				var insideUnitSphere3 = UnityEngine.Random.insideUnitSphere;
				var insideUnitSphere4 = UnityEngine.Random.insideUnitSphere;
				var num9 = UnityEngine.Random.Range(0.3f, 0.55f);
				var num10 = UnityEngine.Random.Range(0.7f, 1.4f);
				Powder(new Vector3(at.x + size.y * insideUnitSphere3.x * 0.35f, at.y + size.y * insideUnitSphere3.y * 0.35f, at.z + size.y * insideUnitSphere3.z * 0.35f), new Vector3(insideUnitSphere4.x * 1.2f, insideUnitSphere4.y * 1.2f, insideUnitSphere4.z * 1.2f), num9, num10, 0.5f);
				if (local7 != 1) {
					local7--;
					continue;
				}
				break;
			}
		}

		public void Small(Vector3 point, Vector3 normal, int actor, int seed)
		{
			// Rebuilt from native code (token 0x060015FB, RVA 0x30D8A18)
			for (int i = 0; i < 5; i++)
			{
				Powder(point, Out(normal, 1f) * UnityEngine.Random.Range(0.4f, 1.8f), UnityEngine.Random.Range(0.12f, 0.24f), UnityEngine.Random.Range(0.5f, 1f), 0.45f);
			}
			for (int i = 0; i < 26; i++)
			{
				Flake(point, Out(normal, 1f) * UnityEngine.Random.Range(0.6f, 4f), UnityEngine.Random.Range(0.012f, 0.028f), UnityEngine.Random.Range(0.8f, 2f));
			}
			for (int i = 0; i < 10; i++)
			{
				Lump(point, Out(normal, 0.9f) * UnityEngine.Random.Range(1f, 3.5f), UnityEngine.Random.Range(0.012f, 0.03f), UnityEngine.Random.Range(0.4f, 0.8f));
			}
			if (actor > 0) return;
			GameObject target = null;
			foreach (Collider c in Physics.OverlapSphere(point, 0.3f, HandMask, QueryTriggerInteraction.Collide))
			{
				GrahamVRDamageable hit = GrahamDamage.Find(c);
				if (hit is Component component && (hit is GrahamVRMonsterGore || hit is GrahamVRSandboxNpc))
				{
					target = component.gameObject;
					break;
				}
			}
			if (target != null)
			{
				GrahamVRSnowedOn.Set(target, GrahamVRSnowedOn.On(target) + 0.08f, look);
			}
			if (!Probe(point + normal * 0.12f, -normal, 0.3f, HandMask, null, out RaycastHit ground)) return;
			System.Random random = new System.Random(seed);
			Stick(ground.point, ground.normal, Range(random, 0.12f, 0.17f), ground.collider.transform, ground.rigidbody != null, 0f, random);
		}

		public void Take(GrahamVRSnowCannon from, int id)
		{
			// Rebuilt from native code (token 0x060015FC, RVA 0x30D4C94)
			foreach (var current in balls) {
				if (!current.flying) {
					continue;
				}
				if (current.from != from || current.id != id) {
					continue;
				}
				GrahamVRSnowFX.End(current);
			}
		}

		private static void End(Ball b)
		{
			// Rebuilt from native code (token 0x060015FD, RVA 0x30D9918)
			b.flying = false;
			b.t.gameObject.SetActive(false);
		}

		private void Fly(Ball b, float dt)
		{
			// Rebuilt from native code (token 0x060015FE, RVA 0x30D9950)
			Vector3 from = b.t.position;
			b.velocity += Physics.gravity * dt;
			Vector3 step = b.velocity * dt;
			float length = step.magnitude;
			if (length < 0.0001f) return;
			Vector3 dir = step / length;
			int count = Physics.SphereCastNonAlloc(from, b.radius * 0.8f, dir, hits, length, b.mask, QueryTriggerInteraction.Ignore);
			bool hit = false;
			RaycastHit best = default;
			float nearest = length;
			for (int i = 0; i < count; i++)
			{
				RaycastHit h = hits[i];
				if (h.distance <= 0f || h.distance > nearest || h.collider == null) continue;
				if (b.from != null && h.collider.transform.IsChildOf(b.from.transform)) continue;
				if (IsLocalPlayer(h.collider)) continue;
				nearest = h.distance;
				best = h;
				hit = true;
			}
			int victim = 0;
			Vector3 at = best.point;
			Vector3 normal = best.normal;
			if (b.mine)
			{
				Vector3 on = Vector3.zero;
				if (PhotonNetwork.InRoom && GrahamVRNetworkManager.Manager != null)
				{
					foreach (GrahamVRNetworkPlayer player in GrahamVRNetworkManager.Manager.Players)
					{
						if (player == null || player.Head == null || player.photonView == null || player.photonView.IsMine) continue;
						if (!Crosses(from, dir, nearest, player.Head.position + Vector3.up * 0.05f, player.Head.position + Vector3.down * 0.85f, b.radius + 0.2f, out float along, out Vector3 point))
						{
							continue;
						}
						on = point;
						nearest = along;
						victim = player.photonView.OwnerActorNr;
						hit = true;
					}
				}
				if (hit && victim > 0)
				{
					at = from + dir * nearest;
					normal = Vector3.ProjectOnPlane(at - on, Vector3.up).normalized;
				}
			}
			if (hit)
			{
				End(b);
				if (!b.mine) return;
				if (normal.sqrMagnitude < 0.01f)
				{
					normal = -dir;
				}
				if (b.byHand)
				{
					hands.Landed(b.id, at, normal, victim);
				}
				else if (b.from == null)
				{
					Burst(at, normal, 0, UnityEngine.Random.Range(1, 1000000), b.mask, null, null);
				}
				else
				{
					b.from.Landed(b.id, at, normal, victim);
				}
				return;
			}
			b.t.position = from + step;
			b.t.Rotate(b.spin * dt, Space.World);
			b.trail += length;
			while (b.trail > 0.3f)
			{
				Vector3 p = b.t.position - dir * UnityEngine.Random.Range(0f, length) + UnityEngine.Random.insideUnitSphere * b.radius;
				Flake(p, b.velocity * 0.12f + UnityEngine.Random.insideUnitSphere * 0.5f, UnityEngine.Random.Range(0.01f, 0.022f), UnityEngine.Random.Range(0.8f, 1.8f));
				if (UnityEngine.Random.value < 0.3f)
				{
					Powder(p, b.velocity * 0.08f, UnityEngine.Random.Range(0.06f, 0.11f), UnityEngine.Random.Range(0.35f, 0.6f), 0.2f);
				}
				b.trail -= 0.3f;
			}
			if (Time.time - b.born > BallLife)
			{
				End(b);
			}
		}

		private static bool Crosses(Vector3 from, Vector3 dir, float length, Vector3 top, Vector3 bottom, float radius, out float along, out Vector3 on)
		{
			// Rebuilt from native code (token 0x060015FF, RVA 0x30DA7C0)
			along = 0f;
			on = top;
			var local = (Mathf.Ceil(length / 0.06f) != float.PositiveInfinity ? ((Mathf.CeilToInt(length / 0.06f) < 24 ? Mathf.CeilToInt(length / 0.06f) : 24) > 1 ? (Mathf.CeilToInt(length / 0.06f) < 24 ? Mathf.CeilToInt(length / 0.06f) : 24) : 1) : 1) + 1;
			var local2 = 1;
			var local3 = 0;
			bool flag;
			while (true) {
				var local4 = (float)local3 * length / (float)(Mathf.Ceil(length / 0.06f) != float.PositiveInfinity ? ((Mathf.CeilToInt(length / 0.06f) < 24 ? Mathf.CeilToInt(length / 0.06f) : 24) > 1 ? (Mathf.CeilToInt(length / 0.06f) < 24 ? Mathf.CeilToInt(length / 0.06f) : 24) : 1) : 1);
				along = local4;
				var local5 = (bottom.z - top.z) * (from.z + dir.z * local4 - top.z) + ((bottom.x - top.x) * (from.x + dir.x * local4 - top.x) + (bottom.y - top.y) * (from.y + dir.y * local4 - top.y));
				var local6 = (bottom.x - top.x) * ((local5 / ((bottom.z - top.z) * (bottom.z - top.z) + ((bottom.x - top.x) * (bottom.x - top.x) + (bottom.y - top.y) * (bottom.y - top.y)))) < 0 ? 0 : (local5 / ((bottom.z - top.z) * (bottom.z - top.z) + ((bottom.x - top.x) * (bottom.x - top.x) + (bottom.y - top.y) * (bottom.y - top.y))) > 1f ? 1f : local5 / ((bottom.z - top.z) * (bottom.z - top.z) + ((bottom.x - top.x) * (bottom.x - top.x) + (bottom.y - top.y) * (bottom.y - top.y)))));
				var local7 = (bottom.y - top.y) * ((local5 / ((bottom.z - top.z) * (bottom.z - top.z) + ((bottom.x - top.x) * (bottom.x - top.x) + (bottom.y - top.y) * (bottom.y - top.y)))) < 0 ? 0 : (local5 / ((bottom.z - top.z) * (bottom.z - top.z) + ((bottom.x - top.x) * (bottom.x - top.x) + (bottom.y - top.y) * (bottom.y - top.y))) > 1f ? 1f : local5 / ((bottom.z - top.z) * (bottom.z - top.z) + ((bottom.x - top.x) * (bottom.x - top.x) + (bottom.y - top.y) * (bottom.y - top.y)))));
				var local8 = (bottom.z - top.z) * ((local5 / ((bottom.z - top.z) * (bottom.z - top.z) + ((bottom.x - top.x) * (bottom.x - top.x) + (bottom.y - top.y) * (bottom.y - top.y)))) < 0 ? 0 : (local5 / ((bottom.z - top.z) * (bottom.z - top.z) + ((bottom.x - top.x) * (bottom.x - top.x) + (bottom.y - top.y) * (bottom.y - top.y))) > 1f ? 1f : local5 / ((bottom.z - top.z) * (bottom.z - top.z) + ((bottom.x - top.x) * (bottom.x - top.x) + (bottom.y - top.y) * (bottom.y - top.y)))));
				on = new Vector3(top.x + local6, top.y + local7, top.z + local8);
				if ((from.z + dir.z * local4 - (top.z + local8)) * (from.z + dir.z * local4 - (top.z + local8)) + ((from.x + dir.x * local4 - (top.x + local6)) * (from.x + dir.x * local4 - (top.x + local6)) + (from.y + dir.y * local4 - (top.y + local7)) * (from.y + dir.y * local4 - (top.y + local7))) < radius * radius) {
					flag = local2 != 0;
					break;
				}
				if (local != local3 + 1) {
					local2 = ((ulong)local3 < (ulong)((Mathf.Ceil(length / 0.06f) != float.PositiveInfinity ? ((Mathf.CeilToInt(length / 0.06f) < 24 ? Mathf.CeilToInt(length / 0.06f) : 24) > 1 ? (Mathf.CeilToInt(length / 0.06f) < 24 ? Mathf.CeilToInt(length / 0.06f) : 24) : 1) : 1)) ? 1 : 0);
					local3++;
					continue;
				}
				flag = (ulong)local3 < (ulong)((Mathf.Ceil(length / 0.06f) != float.PositiveInfinity ? ((Mathf.CeilToInt(length / 0.06f) < 24 ? Mathf.CeilToInt(length / 0.06f) : 24) > 1 ? (Mathf.CeilToInt(length / 0.06f) < 24 ? Mathf.CeilToInt(length / 0.06f) : 24) : 1) : 1));
				break;
			}
			return flag;
		}

		public void Burst(Vector3 point, Vector3 normal, int actor, int seed, int mask, Transform ignore, AudioClip clip)
		{
			// Rebuilt from native code (token 0x06001600, RVA 0x30D4E34)
			float num;
			var head = GrahamVRLocalPlayer.Head;
			var local = 1f;
			if (head == null) {
				num = 1f;
			} else {
				var position = head.position;
				if (!((position.z - point.z) * (position.z - point.z) + ((position.x - point.x) * (position.x - point.x) + (position.y - point.y) * (position.y - point.y)) < 1.44f)) {
					num = 1f;
				} else {
					local = 0.25f;
					num = 0.25f;
				}
			}
			float num2;
			float num3;
			if (!(!(num * 16f > 0))) {
				num3 = num * 16f;
				num2 = Mathf.Sqrt(num);
				var local2 = 1;
				while (true) {
					var insideUnitSphere = UnityEngine.Random.insideUnitSphere;
					var vector3 = GrahamVRSnowFX.Out(normal, 1f);
					var num4 = UnityEngine.Random.Range(0.6f, 4f);
					var num5 = UnityEngine.Random.Range(0.26f, 0.5f);
					var num6 = UnityEngine.Random.Range(1f, 2.2f);
					Powder(new Vector3(point.x + normal.x * 0.06f + insideUnitSphere.x * 0.1f, point.y + normal.y * 0.06f + insideUnitSphere.y * 0.1f, point.z + normal.z * 0.06f + insideUnitSphere.z * 0.1f), new Vector3(vector3.x * num4, vector3.y * num4, vector3.z * num4), num2 * num5, num2 * num6, 0.6f);
					if (num3 > (float)local2) {
						local2++;
						continue;
					}
					break;
				}
			}
			var local3 = local * 95f;
			if (!(!(local3 > 0))) {
				var local4 = 1;
				while (true) {
					var insideUnitSphere2 = UnityEngine.Random.insideUnitSphere;
					var vector32 = GrahamVRSnowFX.Out(normal, 1.1f);
					var num7 = UnityEngine.Random.Range(0.8f, 7f);
					var num8 = UnityEngine.Random.Range(0.015f, 0.04f);
					var num9 = UnityEngine.Random.Range(2f, 5.5f);
					Flake(new Vector3(point.x + normal.x * 0.06f + insideUnitSphere2.x * 0.12f, point.y + normal.y * 0.06f + insideUnitSphere2.y * 0.12f, point.z + normal.z * 0.06f + insideUnitSphere2.z * 0.12f), new Vector3(vector32.x * num7, vector32.y * num7, vector32.z * num7), num8, num9);
					if (local3 > (float)local4) {
						local4++;
						continue;
					}
					break;
				}
			}
			var local5 = local * 32f;
			if (!(!(local5 > 0))) {
				var local6 = 1;
				while (true) {
					var insideUnitSphere3 = UnityEngine.Random.insideUnitSphere;
					num3 = point.x + normal.x * 0.06f + insideUnitSphere3.x * 0.05f;
					var vector33 = GrahamVRSnowFX.Out(normal, 0.95f);
					var num10 = UnityEngine.Random.Range(1.5f, 5.5f);
					var num11 = UnityEngine.Random.Range(0.016f, 0.05f);
					var num12 = UnityEngine.Random.Range(0.5f, 1.1f);
					Lump(new Vector3(point.x + normal.x * 0.06f + insideUnitSphere3.x * 0.05f, point.y + normal.y * 0.06f + insideUnitSphere3.y * 0.05f, point.z + normal.z * 0.06f + insideUnitSphere3.z * 0.05f), new Vector3(vector33.x * num10, vector33.y * num10, vector33.z * num10), num11, num12);
					if (local5 > (float)local6) {
						local6++;
						continue;
					}
					break;
				}
			}
			if (clip != null) {
				Sound(clip, point);
			}
			var random = new System.Random(seed);
			if (actor > 0) return;
			if (Probe(new Vector3(point.x + normal.x * 0.12f, point.y + normal.y * 0.12f, point.z + normal.z * 0.12f), -normal, 0.35f, mask, ignore, out var raycastHit)) {
				Stick(raycastHit.point, raycastHit.normal, (float)random.NextDouble() * 0.099999994f + 0.36f, raycastHit.collider.transform, (raycastHit.rigidbody != null), 0, random);
				if (raycastHit.rigidbody == null) {
					if (!(!(raycastHit.normal.y > 0.6f))) {
						mounds[(int)((nextMound + 79) % 80)].balls = 4;
						mounds[(int)((nextMound + 79) % 80)].stay = 45f;
						mounds[(int)((nextMound + 79) % 80)].size.y = mounds[(int)((nextMound + 79) % 80)].size.y * 1.7f;
					}
				}
			}
			num3 = normal.z * 0.25f;
			num2 = normal.x * 0.25f;
			var local7 = 14;
			float x;
			float y;
			float z;
			while (true) {
				var vector34 = GrahamVRSnowFX.Unit(random);
				var local8 = (normal.z * 0.25f + vector34.z + Vector3.down.z * 0.45f) * (normal.z * 0.25f + vector34.z + Vector3.down.z * 0.45f) + ((normal.x * 0.25f + vector34.x + Vector3.down.x * 0.45f) * (normal.x * 0.25f + vector34.x + Vector3.down.x * 0.45f) + (normal.y * 0.25f + vector34.y + Vector3.down.y * 0.45f) * (normal.y * 0.25f + vector34.y + Vector3.down.y * 0.45f));
				if (!(Mathf.Sqrt(local8) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = (normal.x * 0.25f + vector34.x + Vector3.down.x * 0.45f) / Mathf.Sqrt(local8);
					y = (normal.y * 0.25f + vector34.y + Vector3.down.y * 0.45f) / Mathf.Sqrt(local8);
					z = (normal.z * 0.25f + vector34.z + Vector3.down.z * 0.45f) / Mathf.Sqrt(local8);
				}
				if (Probe(new Vector3(point.x + normal.x * 0.18f, point.y + normal.y * 0.18f, point.z + normal.z * 0.18f), new Vector3(x, y, z), 2.6f, mask, ignore, out raycastHit)) {
					Stick(raycastHit.point, raycastHit.normal, (float)random.NextDouble() * 0.13f + 0.07f, raycastHit.collider.transform, (raycastHit.rigidbody != null), raycastHit.distance / 7f, random);
				}
				if (local7 != 1) {
					local7--;
					continue;
				}
				break;
			}
		}

		private static float Range(System.Random r, float a, float b)
		{
			// Rebuilt from native code (token 0x06001601, RVA 0x30D92A8)
			return (b - a) * (float)r.NextDouble() + a;
		}

		private static Vector3 Unit(System.Random r)
		{
			// Rebuilt from native code (token 0x06001602, RVA 0x30DAF34)
			var num2 = r.NextDouble();
			var num3 = (float)r.NextDouble() * 6.2831855f + 0;
			var sinResult = Mathf.Sin(num3);
			float num = Mathf.Cos(num3);
			return new Vector3(Mathf.Sqrt(1f - ((float)num2 + (float)num2 + -1f) * ((float)num2 + (float)num2 + -1f)) * num, (float)num2 + (float)num2 + -1f, Mathf.Sqrt(1f - ((float)num2 + (float)num2 + -1f) * ((float)num2 + (float)num2 + -1f)) * sinResult);
		}

		private bool Probe(Vector3 from, Vector3 dir, float length, int mask, Transform ignore, out RaycastHit best)
		{
			// Rebuilt from native code (token 0x06001603, RVA 0x30D9044)
			best = default;
			int count = Physics.RaycastNonAlloc(from, dir, hits, length, mask, QueryTriggerInteraction.Ignore);
			bool found = false;
			for (int i = 0; i < count; i++)
			{
				if (hits[i].distance <= 0f) continue;
				if (found && hits[i].distance >= best.distance) continue;
				if (ignore != null && hits[i].collider.transform.IsChildOf(ignore)) continue;
				if (IsPerson(hits[i].collider)) continue;
				best = hits[i];
				found = true;
			}
			return found;
		}

		private void Stick(Vector3 at, Vector3 normal, float size, Transform on, bool sticks, float delay, System.Random rng)
		{
			// Rebuilt from native code (token 0x06001604, RVA 0x30D92E8)
			Mound mound;
			var mound2 = mounds[(int)nextMound];
			if (mound2 != null) {
				mound = mound2;
			} else {
				var gameObject = new GameObject("Snow Splat");
				gameObject.transform.SetParent(this.transform, false);
				var moundArray = mounds;
				var num = nextMound;
				var mound3 = new Mound { t = gameObject.transform, mesh = gameObject.AddComponent<MeshFilter>() };
				moundArray[num] = mound3;
				var meshRenderer = gameObject.AddComponent<MeshRenderer>();
				meshRenderer.sharedMaterial = look.snow;
				meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
				mound = mound3;
			}
			nextMound = (nextMound + 1) % 80;
			var mounds2 = look.mounds;
			mound.mesh.sharedMesh = mounds2[(int)rng.Next(mounds2.Length)];
			var t_2 = mound.t;
			var quaternion = Quaternion.FromToRotation(Vector3.up, normal);
			var quaternion2 = Quaternion.Euler(0f, (float)rng.NextDouble() * 360f + 0, 0f);
			t_2.rotation = new Quaternion(quaternion.y * quaternion2.z + (quaternion.w * quaternion2.x + quaternion.x * quaternion2.w) - quaternion.z * quaternion2.y, quaternion.z * quaternion2.x + (quaternion.w * quaternion2.y + quaternion.y * quaternion2.w) - quaternion.x * quaternion2.z, quaternion.x * quaternion2.y + (quaternion.w * quaternion2.z + quaternion.z * quaternion2.w) - quaternion.y * quaternion2.x, quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z);
			mound.t.position = at;
			var num2 = rng.NextDouble();
			var num3 = rng.NextDouble();
			mound.size.z = size;
			var t_3 = mound.t;
			mound.size.x = ((float)num2 * 0.35000002f + 0.85f) * size;
			mound.size.y = ((float)num3 * 0.34999996f + 0.8f) * size;
			t_3.localScale = Vector3.zero;
			mound.on = (sticks ? on : null);
			mound.sticks = sticks;
			if (sticks) {
				var quaternion3 = Quaternion.Inverse(on.rotation);
				var position = on.position;
				var vector3 = quaternion3 * new Vector3(at.x - position.x, at.y - position.y, at.z - position.z);
				mound.localPos = vector3;
				var quaternion4 = Quaternion.Inverse(on.rotation);
				var rotation = mound.t.rotation;
				mound.localRot = new Quaternion(rotation.x * quaternion4.w + rotation.w * quaternion4.x + rotation.z * quaternion4.y - rotation.y * quaternion4.z, rotation.y * quaternion4.w + quaternion4.y * rotation.w + quaternion4.z * rotation.x - quaternion4.x * rotation.z, rotation.z * quaternion4.w + quaternion4.z * rotation.w + quaternion4.x * rotation.y - quaternion4.y * rotation.x, rotation.w * quaternion4.w - quaternion4.x * rotation.x - quaternion4.y * rotation.y - quaternion4.z * rotation.z);
			}
			mound.stay = 16f;
			mound.balls = 0;
			mound.active = true;
			mound.born = Time.time + delay;
			mound.t.gameObject.SetActive(true);
		}

		private void Sound(AudioClip clip, Vector3 at)
		{
			// Rebuilt from native code (token 0x06001605, RVA 0x30DACAC)
			if (!(voices.Count > 4)) {
				var gameObject = new GameObject("Splat Sound");
				gameObject.transform.SetParent(this.transform, false);
				var audioSource = gameObject.AddComponent<AudioSource>();
				audioSource.playOnAwake = false;
				audioSource.spatialBlend = 1f;
				audioSource.rolloffMode = AudioRolloffMode.Linear;
				audioSource.minDistance = 1f;
				audioSource.maxDistance = 26f;
				audioSource.dopplerLevel = 0;
				voices.Add(audioSource);
			}
			var num = nextVoice;
			nextVoice = nextVoice + 1;
			var audioSource2 = voices[num - num / voices.Count * voices.Count];
			audioSource2.transform.position = at;
			audioSource2.pitch = UnityEngine.Random.Range(0.92f, 1.1f);
			audioSource2.PlayOneShot(clip, 0.9f);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06001606, RVA 0x30DAFD4)
			var deltaTime = Time.deltaTime;
			for (int local = 0; local < balls.Count; local++) {
				if (!balls[local].flying) {
					continue;
				}
				Fly(balls[local], System.Math.Min(deltaTime, 0.05f));
			}
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06001607, RVA 0x30DB0A0)
			for (int local = 0; local < 80; local++) {
				var mound = mounds[local];
				if (!(mound == null || !mound.active)) {
					var time = Time.time;
					var born = mound.born;
					if ((!mound.sticks || !(mound.on == null || !mound.on.gameObject.activeInHierarchy)) && !(time - born > (mound.stay + 5f))) {
						if (mound.sticks) {
							var position = mound.on.position;
							var vector3 = mound.on.rotation * mound.localPos;
							var rotation = mound.on.rotation;
							var local2 = rotation.w * mound.localRot.w - rotation.x * mound.localRot.x - rotation.y * mound.localRot.y - rotation.z * mound.localRot.z;
							var local3 = rotation.x * mound.localRot.y + (rotation.z * mound.localRot.w + rotation.w * mound.localRot.z) - rotation.y * mound.localRot.x;
							var local4 = rotation.z * mound.localRot.x + (rotation.y * mound.localRot.w + rotation.w * mound.localRot.y) - rotation.x * mound.localRot.z;
							var local5 = rotation.x * mound.localRot.w + rotation.w * mound.localRot.x + rotation.y * mound.localRot.z - rotation.z * mound.localRot.y;
							mound.t.SetPositionAndRotation(new Vector3(position.x + vector3.x, position.y + vector3.y, position.z + vector3.z), new Quaternion(local5, local4, local3, local2));
						}
						if (!((time - born < 0) || !((time - born < 0.2f) || !(!((((time - born - mound.stay) / 5f) < 0 ? 0 : ((time - born - mound.stay) / 5f > 1f ? 1f : (time - born - mound.stay) / 5f)) > 0))))) {
							var local6 = (((time - born - mound.stay) / 5f) < 0 ? 0 : ((time - born - mound.stay) / 5f > 1f ? 1f : (time - born - mound.stay) / 5f)) * (((time - born - mound.stay) / 5f) < 0 ? 0 : ((time - born - mound.stay) / 5f > 1f ? 1f : (time - born - mound.stay) / 5f));
							mound.t.localScale = new Vector3((((time - born) / 0.09f) < 0 ? 0 : ((time - born) / 0.09f > 1f ? 1f : (time - born) / 0.09f)) * (1f - local6) * mound.size.x, ((((time - born - mound.stay) / 5f) < 0 ? 0 : ((time - born - mound.stay) / 5f > 1f ? 1f : (time - born - mound.stay) / 5f)) * -0.6f + 1f) * ((((time - born) / 0.09f) < 0 ? 0 : ((time - born) / 0.09f > 1f ? 1f : (time - born) / 0.09f)) * (1f - local6) * mound.size.y), (((time - born) / 0.09f) < 0 ? 0 : ((time - born) / 0.09f > 1f ? 1f : (time - born) / 0.09f)) * (1f - local6) * mound.size.z);
						}
					} else {
						mound.active = false;
						mound.t.gameObject.SetActive(false);
					}
				}
			}
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06001608, RVA 0x30DB3B0)
			if (GrahamVRSnowFX.instance != this) return;
			GrahamVRSnowFX.instance = null;
		}

		public GrahamVRSnowFX()
		{
			// Rebuilt from native code (token 0x06001609, RVA 0x30DB464)
			balls = new List<Ball>();
			mounds = new Mound[80];
			hits = new UnityEngine.RaycastHit[24];
			voices = new List<AudioSource>();
		}
	}
}
