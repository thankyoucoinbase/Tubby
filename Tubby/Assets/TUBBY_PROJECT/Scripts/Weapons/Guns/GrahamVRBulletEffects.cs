using UnityEngine;

namespace GrahamVR.Company
{
	public static class GrahamVRBulletEffects
	{
		private class DecalFader : MonoBehaviour
		{
			public DecalFader()
			{
				// Rebuilt from native code (token 0x06001622, RVA 0x30DE79C): base constructor only
			}

			private void Update()
			{
				// Rebuilt from native code (token 0x06001621, RVA 0x30DE534)
				if (GrahamVRBulletEffects.decals == null) return;
				var time = Time.time;
				var local = 0;
				for (int local2 = 0; local2 < GrahamVRBulletEffects.decals.Length; local2++) {
					var transform = GrahamVRBulletEffects.decals[local2];
					if (!(transform == null || !transform.gameObject.activeSelf)) {
						if (!(time - GrahamVRBulletEffects.decalBorn[local2] > GrahamVRBulletEffects.DecalLifetime)) {
							if (!(!(((GrahamVRBulletEffects.DecalLifetime - (time - GrahamVRBulletEffects.decalBorn[local2])) < 0 ? 0 : (GrahamVRBulletEffects.DecalLifetime - (time - GrahamVRBulletEffects.decalBorn[local2]) > 1f ? 1f : GrahamVRBulletEffects.DecalLifetime - (time - GrahamVRBulletEffects.decalBorn[local2]))) < 1f))) {
								transform.localScale = new Vector3(((GrahamVRBulletEffects.DecalLifetime - (time - GrahamVRBulletEffects.decalBorn[local2])) < 0 ? 0 : (GrahamVRBulletEffects.DecalLifetime - (time - GrahamVRBulletEffects.decalBorn[local2]) > 1f ? 1f : GrahamVRBulletEffects.DecalLifetime - (time - GrahamVRBulletEffects.decalBorn[local2]))) * GrahamVRBulletEffects.decalScale[local / 12].x, ((GrahamVRBulletEffects.DecalLifetime - (time - GrahamVRBulletEffects.decalBorn[local2])) < 0 ? 0 : (GrahamVRBulletEffects.DecalLifetime - (time - GrahamVRBulletEffects.decalBorn[local2]) > 1f ? 1f : GrahamVRBulletEffects.DecalLifetime - (time - GrahamVRBulletEffects.decalBorn[local2]))) * GrahamVRBulletEffects.decalScale[local / 12].y, ((GrahamVRBulletEffects.DecalLifetime - (time - GrahamVRBulletEffects.decalBorn[local2])) < 0 ? 0 : (GrahamVRBulletEffects.DecalLifetime - (time - GrahamVRBulletEffects.decalBorn[local2]) > 1f ? 1f : GrahamVRBulletEffects.DecalLifetime - (time - GrahamVRBulletEffects.decalBorn[local2]))) * GrahamVRBulletEffects.decalScale[local / 12].z);
							}
						} else {
							transform.gameObject.SetActive(false);
							transform.SetParent(this.transform, false);
						}
					}
					local = local + 12;
				}
			}
		}

		private const int DecalCount = 64;

		private const int AudioCount = 6;

		private static GameObject root;

		private static Transform[] decals;

		private static MeshRenderer[] decalRenderers;

		private static int nextDecal;

		private static float[] decalBorn;

		private static Vector3[] decalScale;

		public static float DecalLifetime;

		private static AudioSource[] voices;

		private static int nextVoice;

		private static Mesh quad;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			// Rebuilt from native code (token 0x0600161B, RVA 0x30DD2E4)
			GrahamVRBulletEffects.root = null;
			GrahamVRBulletEffects.decals = null;
			GrahamVRBulletEffects.decalRenderers = null;
			GrahamVRBulletEffects.voices = null;
			GrahamVRBulletEffects.quad = null;
			GrahamVRBulletEffects.nextDecal = 0;
			GrahamVRBulletEffects.nextVoice = 0;
		}

		private static void EnsureRoot()
		{
			// Rebuilt from native code (token 0x0600161C, RVA 0x30DD3AC)
			if (root != null && decals != null) return;
			root = new GameObject("Bullet Effects");
			decals = new Transform[DecalCount];
			decalRenderers = new MeshRenderer[DecalCount];
			decalBorn = new float[DecalCount];
			decalScale = new Vector3[DecalCount];
			root.AddComponent<DecalFader>();
			voices = new AudioSource[AudioCount];
			for (var i = 0; i < AudioCount; i++) {
				var go = new GameObject("Impact Sound " + i);
				go.transform.SetParent(root.transform, false);
				var source = go.AddComponent<AudioSource>();
				source.playOnAwake = false;
				source.spatialBlend = 1f;
				source.dopplerLevel = 0f;
				source.rolloffMode = AudioRolloffMode.Logarithmic;
				source.minDistance = 2f;
				source.maxDistance = 40f;
				voices[i] = source;
			}
		}

		public static void Decal(Material material, Vector3 point, Vector3 normal, float size, Transform parent)
		{
			// Rebuilt from native code (token 0x0600161D, RVA 0x30DD7B0)
			var flag = material == null;
			if (size <= 0) return;
			if (flag) return;
			GrahamVRBulletEffects.EnsureRoot();
			var nextDecal2 = GrahamVRBulletEffects.nextDecal;
			GrahamVRBulletEffects.nextDecal = (nextDecal2 + 1) % 64;
			if (GrahamVRBulletEffects.decals[nextDecal2] == null) {
				var gameObject = new GameObject("Bullet Hole");
				gameObject.transform.SetParent(GrahamVRBulletEffects.root.transform, false);
				gameObject.AddComponent<MeshFilter>().sharedMesh = GrahamVRBulletEffects.Quad();
				var meshRenderer = gameObject.AddComponent<MeshRenderer>();
				meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
				meshRenderer.receiveShadows = false;
				meshRenderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
				meshRenderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
				GrahamVRBulletEffects.decals[nextDecal2] = gameObject.transform;
				GrahamVRBulletEffects.decalRenderers[nextDecal2] = meshRenderer;
			}
			var transform = GrahamVRBulletEffects.decals[nextDecal2];
			GrahamVRBulletEffects.decalRenderers[nextDecal2].sharedMaterial = material;
			transform.SetParent(GrahamVRBulletEffects.root.transform, false);
			var x_2 = Vector3.up.x;
			var y_2 = Vector3.up.y;
			var z_2 = Vector3.up.z;
			float num;
			float num2;
			float num3;
			if (!(Mathf.Abs(normal.z * z_2 + (normal.x * x_2 + normal.y * y_2)) > 0.95f)) {
				num = y_2;
				num2 = x_2;
				num3 = z_2;
			} else {
				num = Vector3.forward.y;
				num2 = Vector3.forward.x;
				num3 = Vector3.forward.z;
			}
			var quaternion = Quaternion.AngleAxis(UnityEngine.Random.Range(0, 360f), normal);
			var quaternion2 = Quaternion.LookRotation(-normal, new Vector3(num2, num, num3));
			transform.SetPositionAndRotation(new Vector3(point.x + normal.x * 0.004f, point.y + normal.y * 0.004f, point.z + normal.z * 0.004f), new Quaternion(quaternion.y * quaternion2.z + (quaternion.w * quaternion2.x + quaternion.x * quaternion2.w) - quaternion.z * quaternion2.y, quaternion.z * quaternion2.x + (quaternion.w * quaternion2.y + quaternion.y * quaternion2.w) - quaternion.x * quaternion2.z, quaternion.x * quaternion2.y + (quaternion.w * quaternion2.z + quaternion.z * quaternion2.w) - quaternion.y * quaternion2.x, quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z));
			var local2 = Vector3.one.z * size;
			var local3 = Vector3.one.x * size;
			var local4 = Vector3.one.y * size;
			var num4 = UnityEngine.Random.Range(0.85f, 1.15f);
			transform.localScale = new Vector3(local3 * num4, local4 * num4, local2 * num4);
			float x;
			float y;
			float z;
			if (parent != null) {
				var localScale = transform.localScale;
				transform.SetParent(parent, true);
				var lossyScale = parent.lossyScale;
				if (lossyScale.x == 0) {
					x = localScale.x;
				} else {
					x = localScale.x / Mathf.Abs(lossyScale.x);
				}
				if (lossyScale.y == 0) {
					y = localScale.y;
				} else {
					y = localScale.y / Mathf.Abs(lossyScale.y);
				}
				if (lossyScale.z == 0) {
					z = localScale.z;
				} else {
					z = localScale.z / Mathf.Abs(lossyScale.z);
				}
				transform.localScale = new Vector3(x, y, z);
			}
			GrahamVRBulletEffects.decalBorn[nextDecal2] = Time.time;
			var localScale2 = transform.localScale;
			var num5 = nextDecal2;
			GrahamVRBulletEffects.decalScale[num5].x = localScale2.x;
			GrahamVRBulletEffects.decalScale[num5].y = localScale2.y;
			GrahamVRBulletEffects.decalScale[num5].z = localScale2.z;
			transform.gameObject.SetActive(true);
		}

		public static void Sound(AudioClip clip, Vector3 point, float volume, float pitch)
		{
			// Rebuilt from native code (token 0x0600161E, RVA 0x30DE378)
			if (clip != null) {
				GrahamVRBulletEffects.EnsureRoot();
				var audioSource = GrahamVRBulletEffects.voices[GrahamVRBulletEffects.nextVoice];
				GrahamVRBulletEffects.nextVoice = (GrahamVRBulletEffects.nextVoice + 1) % 6;
				audioSource.transform.position = point;
				audioSource.pitch = pitch;
				audioSource.PlayOneShot(clip, volume);
			}
		}

		private static Mesh Quad()
		{
			// Rebuilt from native code (token 0x0600161F, RVA 0x30DDEF0)
			if (quad == null) {
				quad = new Mesh { name = "Bullet Hole Quad" };
				quad.vertices = new Vector3[] {
					new Vector3(-0.5f, -0.5f, 0f),
					new Vector3(0.5f, -0.5f, 0f),
					new Vector3(-0.5f, 0.5f, 0f),
					new Vector3(0.5f, 0.5f, 0f)
				};
				quad.uv = new Vector2[] {
					new Vector2(0f, 0f),
					new Vector2(1f, 0f),
					new Vector2(0f, 1f),
					new Vector2(1f, 1f)
				};
				quad.normals = new Vector3[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
				quad.colors32 = new Color32[] {
					new Color32(255, 255, 255, 255),
					new Color32(255, 255, 255, 255),
					new Color32(255, 255, 255, 255),
					new Color32(255, 255, 255, 255)
				};
				quad.triangles = new int[] { 0, 2, 1, 2, 3, 1 };
				quad.bounds = new Bounds(Vector3.zero, new Vector3(1f, 1f, 0.01f));
			}
			return quad;
		}

		static GrahamVRBulletEffects()
		{
			// Rebuilt from native code (token 0x06001620, RVA 0x30DE4E8)
			GrahamVRBulletEffects.DecalLifetime = 8f;
		}
	}
}
