using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GrahamVR
{
	public static class GrahamVRGoreFX
	{
		public static GrahamVRGoreAssets A;

		private static float lastSoundTime;

		private static int soundsThisFrame;

		private static AnimationCurve falloff;

		private static Mesh bakeTmp;

		private static readonly List<Vector3> bakeV;

		private static readonly List<Vector3> bakeN;

		private static int lastSoundFrame;

		public static void Near(AudioSource src, float min, float max)
		{
			// Rebuilt from native code (token 0x06000058, RVA 0x2F4B314)
			if (falloff == null)
			{
				var keys = new Keyframe[12];
				for (int i = 0; i < keys.Length; i++)
				{
					float t = i / (keys.Length - 1f);
					keys[i] = new Keyframe(t, Mathf.Max(0f, (1f - t * t * t) * (1f / (1f + t * t * 14f))));
				}
				keys[keys.Length - 1].value = 0f;
				falloff = new AnimationCurve(keys);
				for (int i = 0; i < keys.Length; i++)
				{
					falloff.SmoothTangents(i, 0f);
				}
			}
			src.spatialBlend = 1f;
			src.spread = 0f;
			src.minDistance = min;
			src.maxDistance = max;
			src.rolloffMode = AudioRolloffMode.Custom;
			src.SetCustomCurve(AudioSourceCurveType.CustomRolloff, falloff);
		}

		public static bool SkinPoint(IList<SkinnedMeshRenderer> skins, Vector3 point, float maxDist, out Vector3 pos, out Vector3 normal, out Transform bone)
		{
			// Rebuilt from native code (token 0x06000059, RVA 0x2F4B5BC)
			pos = point;
			normal = Vector3.up;
			bone = null;
			if (bakeTmp == null)
			{
				bakeTmp = new Mesh { name = "Gore bake" };
			}
			float best = maxDist * maxDist;
			bool found = false;
			foreach (var skin in skins)
			{
				if (skin == null || !skin.enabled || !skin.gameObject.activeInHierarchy || skin.sharedMesh == null)
				{
					continue;
				}
				if (skin.bounds.SqrDistance(point) > best)
				{
					continue;
				}
				skin.BakeMesh(bakeTmp, true);
				bakeTmp.GetVertices(bakeV);
				bakeTmp.GetNormals(bakeN);
				Vector3 origin = skin.transform.position;
				Quaternion rotation = skin.transform.rotation;
				Vector3 local = Quaternion.Inverse(rotation) * (point - origin);
				int index = -1;
				for (int i = 0; i < bakeV.Count; i++)
				{
					float d = (bakeV[i] - local).sqrMagnitude;
					if (d < best)
					{
						best = d;
						index = i;
					}
				}
				if (index < 0)
				{
					continue;
				}
				pos = origin + rotation * bakeV[index];
				normal = bakeN.Count == bakeV.Count ? (rotation * bakeN[index]).normalized : (pos - skin.bounds.center).normalized;
				bone = skin.rootBone;
				found = true;
				if (!skin.sharedMesh.isReadable)
				{
					continue;
				}
				var weights = skin.sharedMesh.boneWeights;
				var bones = skin.bones;
				if (weights != null && index < weights.Length && weights[index].boneIndex0 < bones.Length && bones[weights[index].boneIndex0] != null)
				{
					bone = bones[weights[index].boneIndex0];
				}
			}
			return found;
		}

		public static Transform BulletHole(Transform bone, Vector3 pos, Vector3 normal, float radius, int seed)
		{
			// Rebuilt from native code (token 0x0600005A, RVA 0x2F4C158)
			Transform transform;
			if (bone == null) {
				transform = null;
			} else {
				var gameObject = new GameObject("Bullet Hole").transform;
				gameObject.SetParent(bone, false);
				var quaternion = Quaternion.LookRotation(normal);
				gameObject.SetPositionAndRotation(new Vector3(pos.x - normal.x * (radius * 0.25f), pos.y - normal.y * (radius * 0.25f), pos.z - normal.z * (radius * 0.25f)), quaternion);
				if (GrahamVRGoreInsides.Stump(gameObject, System.Math.Max(radius, 0.021f), seed, false, 0.6f) == null) {
					GrahamVRGoreFX.Wound3D(gameObject, radius, false);
				}
				GrahamVRGoreFX.Burst(pos, normal, 9, 0.7f, null);
				GrahamVRGoreFX.Spurt(gameObject, UnityEngine.Random.Range(1.2f, 2.6f), 0.45f);
				transform = gameObject;
			}
			return transform;
		}

		public static void Sound(AudioClip[] set, Vector3 at, float volume = 1f, float pitchVar = 0.08f, float maxDistance = 14f)
		{
			// Rebuilt from native code (token 0x0600005B, RVA 0x2F48008)
			if (set == null) return;
			if (set.Length == 0) return;
			if (!(Time.frameCount == GrahamVRGoreFX.lastSoundFrame)) {
				GrahamVRGoreFX.lastSoundFrame = Time.frameCount;
				GrahamVRGoreFX.soundsThisFrame = 0;
			}
			var local = GrahamVRGoreFX.soundsThisFrame + 1;
			GrahamVRGoreFX.soundsThisFrame = GrahamVRGoreFX.soundsThisFrame + 1;
			if (local > 6) return;
			var audioClip = set[(int)UnityEngine.Random.Range(0, set.Length)];
			if (audioClip != null) {
				var gameObject = new GameObject("Gore Sound");
				gameObject.transform.position = at;
				var audioSource = gameObject.AddComponent<AudioSource>();
				audioSource.clip = audioClip;
				audioSource.spatialBlend = 1f;
				audioSource.volume = volume;
				audioSource.pitch = UnityEngine.Random.Range(1f - pitchVar, pitchVar + 1f);
				GrahamVRGoreFX.Near(audioSource, 0.6f, maxDistance);
				audioSource.dopplerLevel = 0;
				audioSource.Play();
				var length = audioClip.length;
				var pitch = audioSource.pitch;
				Object.Destroy(gameObject, length / pitch + 0.1f);
			}
		}

		private static ParticleSystem MakeBlood(string name, Transform parent, Vector3 pos, Quaternion rot)
		{
			// Rebuilt from native code (token 0x0600005C, RVA 0x2F4C418)
			var go = new GameObject(name);
			go.transform.SetParent(parent, false);
			go.transform.SetPositionAndRotation(pos, rot);
			var ps = go.AddComponent<ParticleSystem>();
			ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
			var main = ps.main;
			main.playOnAwake = false;
			main.loop = true;
			main.duration = 10f;
			main.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 2.4f);
			main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.4f);
			main.startSize = new ParticleSystem.MinMaxCurve(0.004f, 0.01f);
			main.startColor = Color.white;
			main.gravityModifier = 1f;
			main.simulationSpace = ParticleSystemSimulationSpace.World;
			main.maxParticles = 600;
			var emission = ps.emission;
			emission.rateOverTime = 0f;
			var shape = ps.shape;
			shape.enabled = false;
			var collision = ps.collision;
			collision.enabled = true;
			collision.type = ParticleSystemCollisionType.World;
			collision.mode = ParticleSystemCollisionMode.Collision3D;
			collision.quality = ParticleSystemCollisionQuality.Medium;
			collision.dampen = 0.8f;
			collision.bounce = 0.05f;
			collision.lifetimeLoss = 1f;
			collision.sendCollisionMessages = true;
			collision.radiusScale = 0.5f;
			var renderer = go.GetComponent<ParticleSystemRenderer>();
			renderer.sharedMaterial = A != null ? A.bloodParticle : null;
			renderer.renderMode = ParticleSystemRenderMode.Stretch;
			renderer.velocityScale = 0.019f;
			renderer.lengthScale = 1.5f;
			renderer.cameraVelocityScale = 0f;
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			renderer.receiveShadows = false;
			go.AddComponent<GrahamGoreBloodHits>();
			ps.Play();
			return ps;
		}

		private static ParticleSystem MakeMist(Transform parent, Vector3 pos, Quaternion rot)
		{
			// Rebuilt from native code (token 0x0600005D, RVA 0x2F4C994)
			var go = new GameObject("Blood Mist");
			go.transform.SetParent(parent, false);
			go.transform.SetPositionAndRotation(pos, rot);
			var ps = go.AddComponent<ParticleSystem>();
			ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
			var main = ps.main;
			main.playOnAwake = false;
			main.loop = false;
			main.duration = 1f;
			main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.7f);
			main.startSpeed = new ParticleSystem.MinMaxCurve(0.4f, 1.6f);
			main.startSize = new ParticleSystem.MinMaxCurve(0.02f, 0.06f);
			main.startColor = new Color(0.3f, 0.3f, 0.3f, 0.3f);
			main.gravityModifier = 0.25f;
			main.simulationSpace = ParticleSystemSimulationSpace.World;
			main.maxParticles = 140;
			var emission = ps.emission;
			emission.rateOverTime = 0f;
			var shape = ps.shape;
			shape.shapeType = ParticleSystemShapeType.Cone;
			shape.angle = 35f;
			shape.radius = 0.02f;
			var colorOverLifetime = ps.colorOverLifetime;
			colorOverLifetime.enabled = true;
			var gradient = new Gradient();
			gradient.SetKeys(new GradientColorKey[]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(Color.white, 1f)
			}, new GradientAlphaKey[]
			{
				new GradientAlphaKey(1f, 0f),
				new GradientAlphaKey(0f, 1f)
			});
			colorOverLifetime.color = gradient;
			var sizeOverLifetime = ps.sizeOverLifetime;
			sizeOverLifetime.enabled = true;
			sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 1.4f));
			var renderer = go.GetComponent<ParticleSystemRenderer>();
			renderer.sharedMaterial = A != null ? A.bloodMist : null;
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			ps.Play();
			return ps;
		}

		public static ParticleSystem DripSystem(Transform parent)
		{
			// Rebuilt from native code (token 0x0600005E, RVA 0x2F4D030)
			float z;
			float x;
			float y;
			if (parent == null) {
				z = Vector3.zero.z;
				x = Vector3.zero.x;
				y = Vector3.zero.y;
			} else {
				var position = parent.position;
				z = position.z;
				x = position.x;
				y = position.y;
			}
			return GrahamVRGoreFX.MakeBlood("Blood Drips", parent, new Vector3(x, y, z), Quaternion.identity);
		}

		public static void Drip(ParticleSystem ps, Vector3 at, int count, float speed)
		{
			// Rebuilt from native code (token 0x0600005F, RVA 0x2F4D1B4)
			if (ps == null)
			{
				return;
			}
			var emit = new ParticleSystem.EmitParams();
			for (int i = 0; i < count; i++)
			{
				emit.position = at;
				Vector3 dir = Vector3.down + Random.insideUnitSphere * 0.6f;
				emit.velocity = dir * Random.Range(0.1f, 1f) * speed;
				emit.startSize = Random.Range(0.003f, 0.007f);
				ps.Emit(emit, 1);
			}
		}

		public static void Fling(ParticleSystem ps, Vector3 at, Vector3 velocity, int count, float spread)
		{
			// Rebuilt from native code (token 0x06000060, RVA 0x2F4D3A4)
			if (ps == null)
			{
				return;
			}
			var emit = new ParticleSystem.EmitParams();
			for (int i = 0; i < count; i++)
			{
				emit.position = at + Random.insideUnitSphere * 0.008f;
				float k = Random.Range(0.5f, 1f);
				emit.velocity = velocity * k + Random.insideUnitSphere * (velocity.magnitude * spread + 0.15f);
				emit.startSize = Random.Range(0.0035f, 0.008f);
				ps.Emit(emit, 1);
			}
		}

		public static void Burst(Vector3 at, Vector3 dir, int drops = 40, float speed = 1f, Transform container = null)
		{
			// Rebuilt from native code (token 0x06000061, RVA 0x2F49E40)
			Vector3 d = dir.sqrMagnitude < 1e-6f ? Vector3.up : dir.normalized;
			var blood = MakeBlood("Blood Burst", container, at, Quaternion.identity);
			var emit = new ParticleSystem.EmitParams();
			int n = Mathf.RoundToInt(drops * 1.6f);
			for (int i = 0; i < n; i++)
			{
				bool jet = (i & 3) == 0;
				Vector3 v = (d + Random.insideUnitSphere * (jet ? 0.12f : 0.6f)).normalized;
				float r = Random.value;
				float s = jet ? Mathf.Lerp(2.2f, 5f, r) : Mathf.Lerp(0.5f, 3.6f, r * r);
				emit.velocity = v * speed * s;
				emit.position = at + d * 0.015f + Random.insideUnitSphere * 0.012f + emit.velocity * (Random.value * 0.02f);
				emit.startSize = Random.Range(0.0025f, 0.0065f) * (Random.value < 0.08f ? 1.7f : 1f);
				blood.Emit(emit, 1);
			}
			Object.Destroy(blood.gameObject, 3f);
			var mist = MakeMist(container, at, Quaternion.LookRotation(d));
			mist.Emit(Mathf.Clamp(drops / 6, 5, 30));
			Object.Destroy(mist.gameObject, 2f);
		}

		public static void Spurt(Transform at, float seconds, float strength = 1f)
		{
			// Rebuilt from native code (token 0x06000062, RVA 0x2F4A558)
			if (at == null) return;
			var blood = GrahamVRGoreFX.MakeBlood("Blood Spurt", at, at.position, at.rotation);
			var grahamGoreSpurt = blood.gameObject.AddComponent<GrahamGoreSpurt>();
			grahamGoreSpurt.ps = blood;
			grahamGoreSpurt.seconds = seconds; grahamGoreSpurt.strength = strength;
		}

		public static bool Floor(Vector3 from, out RaycastHit hit)
		{
			// Rebuilt from native code (token 0x06000063, RVA 0x2F4D5BC)
			hit = default;
			var hits = Physics.RaycastAll(from + Vector3.up * 0.05f, Vector3.down, 2.5f, -1, QueryTriggerInteraction.Ignore);
			float best = float.MaxValue;
			bool found = false;
			foreach (var h in hits)
			{
				if (h.rigidbody != null)
				{
					continue;
				}
				if (h.distance < best)
				{
					best = h.distance;
					hit = h;
					found = true;
				}
			}
			return found;
		}

		public static void Wound3D(Transform at, float radius, bool bone)
		{
			// Rebuilt from native code (token 0x06000064, RVA 0x2F49858)
			if (at == null) return;
			if (GrahamVRGoreFX.A != null) {
				var gameObject = new GameObject("Wound 3D");
				gameObject.transform.SetParent(at, false);
				gameObject.transform.localPosition = new Vector3(Vector3.back.x * radius * 0.08f, Vector3.back.y * radius * 0.08f, Vector3.back.z * radius * 0.08f);
				gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0, 360f));
				var lossyScale = at.lossyScale;
				gameObject.transform.localScale = new Vector3(Vector3.one.x * radius / System.Math.Max(lossyScale.x, 1e-04f), Vector3.one.y * radius / System.Math.Max(lossyScale.x, 1e-04f), Vector3.one.z * radius / System.Math.Max(lossyScale.x, 1e-04f));
				var meshFilter = gameObject.AddComponent<MeshFilter>();
				var num = UnityEngine.Random.Range(0, 4);
				if (!bone) {
					meshFilter.sharedMesh = GrahamVRGoreMeshes.WoundPlug(num, false);
				} else {
					meshFilter.sharedMesh = GrahamVRGoreMeshes.WoundPlug(num, (GrahamVRGoreFX.A.boneEnd == null));
					GrahamVRGoreFX.BoneEnd(gameObject.transform);
				}
				var meshRenderer = gameObject.AddComponent<MeshRenderer>();
				meshRenderer.sharedMaterials = new Material[] { GrahamVRGoreFX.A.meat, GrahamVRGoreFX.A.bone };
				var materialPropertyBlock = new MaterialPropertyBlock();
				materialPropertyBlock.SetColor("_Color", new Color(1f, 0.55f, 0.55f, 1f));
				meshRenderer.SetPropertyBlock(materialPropertyBlock, 0);
				var materialPropertyBlock2 = new MaterialPropertyBlock();
				materialPropertyBlock2.SetColor("_Color", new Color(0.9f, 0.55f, 0.5f, 1f));
				meshRenderer.SetPropertyBlock(materialPropertyBlock2, 1);
			}
		}

		public static void Pool(Transform at, float seconds)
		{
			// Rebuilt from native code (token 0x06000065, RVA 0x2F4A6E0)
			if (at == null) return;
			at.gameObject.AddComponent<GrahamGoreBloodPool>().seconds = seconds;
		}

		public static void Decal(Vector3 point, Vector3 normal, float size, bool big = false, Vector3 velocity = default(Vector3))
		{
			// Rebuilt from native code (token 0x06000066, RVA 0x2F4DA94)
			if (!big) {
				GrahamVRGoreBlood.Splat(point, normal, size, velocity); return;
			}
			GrahamVRGoreBlood.Pool(point, normal, size * 0.5f);
		}

		public static void LightPhysics(Rigidbody rb)
		{
			// Rebuilt from native code (token 0x06000067, RVA 0x2F4DC1C)
			if (rb != null) {
				rb.solverIterations = 6;
				rb.solverVelocityIterations = 1;
			}
		}

		public static GameObject Chunk(Mesh mesh, Material mat, Vector3 at, Vector3 velocity, float size, Transform container, Color? tint = null, float mass = 0.05f, bool capsule = false)
		{
			// Rebuilt from native code (token 0x06000068, RVA 0x2F4DCB0)
			var go = new GameObject("Gore Chunk");
			go.transform.SetParent(container, false);
			go.transform.SetPositionAndRotation(at, Random.rotation);
			go.transform.localScale = Vector3.one * size;
			go.AddComponent<MeshFilter>().sharedMesh = mesh;
			var renderer = go.AddComponent<MeshRenderer>();
			renderer.sharedMaterial = mat;
			if (tint.HasValue)
			{
				var block = new MaterialPropertyBlock();
				block.SetColor("_Color", tint.Value);
				renderer.SetPropertyBlock(block);
			}
			if (capsule)
			{
				var col = go.AddComponent<CapsuleCollider>();
				col.direction = 1;
				col.radius = 0.2f;
				col.height = 1f;
			}
			else
			{
				go.AddComponent<SphereCollider>().radius = 0.45f;
			}
			var rb = go.AddComponent<Rigidbody>();
			rb.mass = mass;
			rb.linearDamping = 0.2f;
			rb.angularDamping = 0.5f;
			rb.interpolation = RigidbodyInterpolation.Interpolate;
			rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
			rb.linearVelocity = velocity;
			rb.angularVelocity = Random.insideUnitSphere * 8f;
			LightPhysics(rb);
			var grab = go.AddComponent<GrahamVRGrabData>();
			grab.canGrab = true;
			grab.allowTwoHanded = true;
			go.AddComponent<GrahamGoreDebris>();
			return go;
		}

		public static void BoneStub(Transform at, Vector3 point, float radius)
		{
			// Rebuilt from native code (token 0x06000069, RVA 0x2F4E120)
			if (at == null) return;
			if (GrahamVRGoreFX.A == null) return;
			if (GrahamVRGoreFX.A.boneEnd == null) return;
			if (GrahamVRGoreFX.A.spineMaterial == null) return;
			var gameObject = new GameObject("Bone End");
			gameObject.transform.SetParent(at, false);
			var transform = gameObject.transform;
			var rotation = at.rotation;
			var quaternion = Quaternion.Euler(UnityEngine.Random.Range(-5f, 5f), UnityEngine.Random.Range(-5f, 5f), UnityEngine.Random.Range(0, 360f));
			transform.SetPositionAndRotation(point, new Quaternion(rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y, rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z, rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x, rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z));
			var lossyScale = at.lossyScale;
			gameObject.transform.localScale = new Vector3(Vector3.one.x * (radius / 0.33f) / System.Math.Max(lossyScale.x, 1e-04f), Vector3.one.y * (radius / 0.33f) / System.Math.Max(lossyScale.x, 1e-04f), radius / 0.33f * Vector3.one.z / System.Math.Max(lossyScale.x, 1e-04f));
			GrahamVRGoreFX.Model(gameObject, GrahamVRGoreFX.A.boneEnd, GrahamVRGoreFX.A.spineMaterial);
			var materialPropertyBlock = new MaterialPropertyBlock();
			materialPropertyBlock.SetColor("_Color", new Color(0.95f, 0.5f, 0.42f, 1f));
			var componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
			for (int local = 0; local < componentsInChildren.Length; local++) {
				componentsInChildren[local].SetPropertyBlock(materialPropertyBlock);
			}
		}

		private static void BoneEnd(Transform parent)
		{
			// Rebuilt from native code (token 0x0600006A, RVA 0x2F4D804)
			if (GrahamVRGoreFX.A.boneEnd == null) return;
			if (GrahamVRGoreFX.A.spineMaterial != null) {
				var gameObject = new GameObject("Bone End");
				gameObject.transform.SetParent(parent, false);
				gameObject.transform.localRotation = Quaternion.Euler(UnityEngine.Random.Range(-8f, 8f), UnityEngine.Random.Range(-8f, 8f), UnityEngine.Random.Range(0, 360f));
				gameObject.transform.localScale = new Vector3(Vector3.one.x * 0.9f, Vector3.one.y * 0.9f, Vector3.one.z * 0.9f);
				GrahamVRGoreFX.Model(gameObject, GrahamVRGoreFX.A.boneEnd, GrahamVRGoreFX.A.spineMaterial);
			}
		}

		public static MeshRenderer Model(GameObject go, Mesh mesh, Material material)
		{
			// Rebuilt from native code (token 0x0600006B, RVA 0x2F4E5CC)
			go.AddComponent<MeshFilter>().sharedMesh = mesh;
			var renderer = go.AddComponent<MeshRenderer>();
			renderer.sharedMaterial = material;
			Mesh lod1 = A != null ? A.Lod(mesh, 1) : null;
			Mesh lod2 = A != null ? A.Lod(mesh, 2) : null;
			if (lod1 == null || lod2 == null)
			{
				return renderer;
			}
			var renderers = new Renderer[3];
			renderers[0] = renderer;
			for (int i = 1; i < 3; i++)
			{
				var lod = new GameObject("LOD" + i);
				lod.transform.SetParent(go.transform, false);
				lod.AddComponent<MeshFilter>().sharedMesh = i == 1 ? lod1 : lod2;
				var lodRenderer = lod.AddComponent<MeshRenderer>();
				lodRenderer.sharedMaterial = material;
				lodRenderer.shadowCastingMode = ShadowCastingMode.Off;
				renderers[i] = lodRenderer;
			}
			var group = go.AddComponent<LODGroup>();
			group.SetLODs(new LOD[]
			{
				new LOD(0.1f, new Renderer[] { renderers[0] }),
				new LOD(0.035f, new Renderer[] { renderers[1] }),
				new LOD(0.004f, new Renderer[] { renderers[2] })
			});
			group.RecalculateBounds();
			return renderer;
		}

		public static Rigidbody Organ(string name, Vector3 at, Quaternion rot, float scale, Vector3 velocity, Transform container, Rigidbody hang = null, float beat = 0f)
		{
			// Rebuilt from native code (token 0x0600006C, RVA 0x2F4EBE0)
			Mesh mesh = A != null ? A.Organ(name) : null;
			if (mesh == null || A.organMaterial == null)
			{
				return null;
			}
			var go = new GameObject("Organ " + name);
			go.transform.SetParent(container, false);
			go.transform.SetPositionAndRotation(at, rot);
			go.transform.localScale = Vector3.one * scale;
			Model(go, mesh, A.organMaterial);
			var box = go.AddComponent<BoxCollider>();
			box.size = mesh.bounds.size * 0.7f;
			box.center = mesh.bounds.center;
			var rb = go.AddComponent<Rigidbody>();
			rb.mass = 0.25f;
			rb.linearDamping = 0.3f;
			rb.angularDamping = 1.5f;
			rb.interpolation = RigidbodyInterpolation.Interpolate;
			rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
			rb.linearVelocity = velocity;
			LightPhysics(rb);
			var grab = go.AddComponent<GrahamVRGrabData>();
			grab.canGrab = true;
			grab.allowTwoHanded = true;
			go.AddComponent<GrahamGoreDebris>();
			go.AddComponent<GrahamGoreOrgan>().beat = beat;
			if (hang != null)
			{
				foreach (var col in hang.GetComponentsInChildren<Collider>())
				{
					Physics.IgnoreCollision(box, col);
				}
				var spring = go.AddComponent<SpringJoint>();
				spring.connectedBody = hang;
				spring.spring = 60f;
				spring.damper = 4f;
				spring.maxDistance = scale * 0.03f;
				spring.breakForce = 14f;
			}
			Pool(go.transform, 8f);
			return rb;
		}

		public static void Meat(Vector3 at, Vector3 dir, int count, Transform container)
		{
			// Rebuilt from native code (token 0x0600006D, RVA 0x2F4A78C)

		}

		public static void Poo(Vector3 at, Vector3 dir, int count, Transform container)
		{
			// Rebuilt from native code (token 0x0600006E, RVA 0x2F4F200)

		}

		public static void Strands(Transform a, Transform b, int count, Transform container, float radius = 0.035f, int ribbons = 0)
		{
			// Rebuilt from native code (token 0x0600006F, RVA 0x2F4A790)
			GrahamVRGoreStrings.Make(a, b, ribbons + count, radius);
		}

		static GrahamVRGoreFX()
		{
			// Rebuilt from native code (token 0x06000070, RVA 0x2F4F204)
			GrahamVRGoreFX.bakeV = new List<Vector3>();
			GrahamVRGoreFX.bakeN = new List<Vector3>();
		}
	}
}
