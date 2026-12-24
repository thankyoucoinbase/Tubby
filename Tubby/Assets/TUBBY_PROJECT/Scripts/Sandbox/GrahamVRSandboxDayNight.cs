using UnityEngine;

namespace GrahamVR
{
	[ExecuteAlways]
	public class GrahamVRSandboxDayNight : MonoBehaviour
	{
		public float cycleMinutes;

		[Range(0.2f, 0.9f)]
		public float dayFraction;

		[Range(0f, 1f)]
		public float startTime;

		public Vector3 noonSunDirection;

		public Color nightWorld;

		public Color sunsetWorld;

		public Material tintMaterial;

		public Color dayAmbientEquator;

		public Color dayAmbientGround;

		[Range(0.5f, 4f)]
		public float skyExposure;

		public Color hazeColor;

		public Color nightSkyTint;

		public Color sunsetSkyTint;

		public Color sunsetGlow;

		public Color moonColor;

		public static readonly Vector3 BakedSunDirection;

		public static Color World;

		private static readonly int SunDirId;

		private static readonly int SunRightId;

		private static readonly int SunUpId;

		private static readonly int SunColorId;

		private static readonly int MoonDirId;

		private static readonly int MoonColorId;

		private static readonly int TintId;

		private static readonly int GlowId;

		private static readonly int StarsId;

		private static readonly int SkyExposureId;

		private static readonly int ColorId;

		private Renderer quad;

		private Material quadMaterial;

		private Camera eyes;

		private float nextApply;

		public float Time01 { get; private set; }

		public Vector3 DirectionAtAngle(float degrees)
		{
			// Rebuilt from native code (token 0x060003D8, RVA 0x31423A8)
			float x;
			float y;
			float z;
			if (!(Mathf.Sqrt(noonSunDirection.z * noonSunDirection.z + (noonSunDirection.x * noonSunDirection.x + noonSunDirection.y * noonSunDirection.y)) > 1e-05f)) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				x = noonSunDirection.x / Mathf.Sqrt(noonSunDirection.z * noonSunDirection.z + (noonSunDirection.x * noonSunDirection.x + noonSunDirection.y * noonSunDirection.y));
				y = noonSunDirection.y / Mathf.Sqrt(noonSunDirection.z * noonSunDirection.z + (noonSunDirection.x * noonSunDirection.x + noonSunDirection.y * noonSunDirection.y));
				z = noonSunDirection.z / Mathf.Sqrt(noonSunDirection.z * noonSunDirection.z + (noonSunDirection.x * noonSunDirection.x + noonSunDirection.y * noonSunDirection.y));
			}
			var local = (z * Vector3.up.y - y * Vector3.up.z) * (z * Vector3.up.y - y * Vector3.up.z);
			var local2 = (x * Vector3.up.z - z * Vector3.up.x) * (x * Vector3.up.z - z * Vector3.up.x);
			var local3 = (Vector3.up.x * y - x * Vector3.up.y) * (Vector3.up.x * y - x * Vector3.up.y);
			float x_2;
			float y_2;
			float z_2;
			if (!(Mathf.Sqrt(local3 + (local + local2)) > 1e-05f)) {
				x_2 = Vector3.zero.x;
				y_2 = Vector3.zero.y;
				z_2 = Vector3.zero.z;
			} else {
				x_2 = (z * Vector3.up.y - y * Vector3.up.z) / Mathf.Sqrt(local3 + (local + local2));
				y_2 = (x * Vector3.up.z - z * Vector3.up.x) / Mathf.Sqrt(local3 + (local + local2));
				z_2 = (Vector3.up.x * y - x * Vector3.up.y) / Mathf.Sqrt(local3 + (local + local2));
			}
			var num2 = degrees * 0.017453292f;
			var sinResult = Mathf.Sin(num2);
			float num = Mathf.Cos(num2);
			var num3 = x_2 * sinResult;
			var num4 = y_2 * sinResult;
			var num5 = sinResult * z_2;
			var num6 = num * z;
			var num7 = x * num;
			var num8 = y * num;
			var local4 = (num6 + num5) * (num6 + num5) + ((num7 + num3) * (num7 + num3) + (num8 + num4) * (num8 + num4));
			float x_3;
			float y_3;
			float z_3;
			if (!(Mathf.Sqrt(local4) > 1e-05f)) {
				x_3 = Vector3.zero.x;
				y_3 = Vector3.zero.y;
				z_3 = Vector3.zero.z;
			} else {
				x_3 = (num7 + num3) / Mathf.Sqrt(local4);
				y_3 = (num8 + num4) / Mathf.Sqrt(local4);
				z_3 = (num6 + num5) / Mathf.Sqrt(local4);
			}
			return new Vector3(x_3, y_3, z_3);
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060003D9, RVA 0x3142650)
			BakedLight();
			Apply(startTime);
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x060003DA, RVA 0x314311C)
			GrahamVRSandboxDayNight.World = new Color(1f, 1f, 1f, 1f);
			if (quad != null) {
				if (!UnityEngine.Application.isPlaying) {
					Object.DestroyImmediate(quad.gameObject);
				} else {
					Object.Destroy(quad.gameObject);
				}
			}
			if (quadMaterial == null) return;
			if (!UnityEngine.Application.isPlaying) {
				Object.DestroyImmediate(quadMaterial); return;
			}
			Destroy(quadMaterial);
		}

		private void BakedLight()
		{
			// Rebuilt from native code (token 0x060003DB, RVA 0x314266C)
			RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
			RenderSettings.ambientSkyColor = dayAmbientEquator;
			RenderSettings.ambientEquatorColor = dayAmbientEquator;
			RenderSettings.ambientGroundColor = dayAmbientGround;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060003DC, RVA 0x31432F4)
			if (!UnityEngine.Application.isPlaying) return;
			Follow();
			if (Time.unscaledTime < nextApply) return;
			nextApply = Time.unscaledTime + 0.1f;
			double timeAsDouble;
			if (!Photon.Pun.PhotonNetwork.InRoom) {
				timeAsDouble = Time.timeAsDouble;
			} else {
				timeAsDouble = Photon.Pun.PhotonNetwork.Time;
			}
			Apply((float)(timeAsDouble / (double)(cycleMinutes * 60f < 10f ? 10f : cycleMinutes * 60f) + (double)startTime - System.Math.Floor(timeAsDouble / (double)(cycleMinutes * 60f < 10f ? 10f : cycleMinutes * 60f) + (double)startTime)));
		}

		private void Follow()
		{
			// Rebuilt from native code (token 0x060003DD, RVA 0x3143454)
			if (eyes == null) {
				eyes = Camera.main;
			}
			if (eyes == null) return;
			if (tintMaterial == null) return;
			if (quad == null) {
				var primitive = GameObject.CreatePrimitive(PrimitiveType.Quad);
				primitive.name = "Sandbox Night Tint";
				Object.Destroy(primitive.GetComponent<Collider>());
				quad = primitive.GetComponent<Renderer>();
				quadMaterial = new Material(tintMaterial);
				quad.sharedMaterial = quadMaterial;
				quad.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
				quad.receiveShadows = false;
				quad.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
				quad.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
				nextApply = 0f;
			}
			if (quad.transform.parent == eyes.transform) return;
			var nearClipPlane = eyes.nearClipPlane;
			quad.transform.SetParent(eyes.transform, false);
			quad.transform.localPosition = new Vector3((nearClipPlane + 0.02f) * Vector3.forward.x, (nearClipPlane + 0.02f) * Vector3.forward.y, (nearClipPlane + 0.02f) * Vector3.forward.z);
			quad.transform.localRotation = Quaternion.identity;
			quad.transform.localScale = new Vector3((nearClipPlane + 0.02f) * 8f * Vector3.one.x, (nearClipPlane + 0.02f) * 8f * Vector3.one.y, (nearClipPlane + 0.02f) * 8f * Vector3.one.z);
		}

		public void Apply(float t)
		{
			// Rebuilt from native code (token 0x060003DE, RVA 0x31426B4)
			Time01 = t;
			var local = ((dayFraction > t ? t / dayFraction : (t - dayFraction) / (1f - dayFraction)) > 1f ? 1f : (dayFraction > t ? t / dayFraction : (t - dayFraction) / (1f - dayFraction))) * 180f;
			var vector3 = DirectionAtAngle((dayFraction > t ? -90f : 90f) + ((dayFraction > t ? t / dayFraction : (t - dayFraction) / (1f - dayFraction)) < 0 ? -0f : local));
			var local2 = ((((vector3.y + 0.1f) / 0.35f) < 0 ? 0 : ((vector3.y + 0.1f) / 0.35f > 1f ? 1f : (vector3.y + 0.1f) / 0.35f)) < 0 ? 0 : (((vector3.y + 0.1f) / 0.35f) < 0 ? 0 : ((vector3.y + 0.1f) / 0.35f > 1f ? 1f : (vector3.y + 0.1f) / 0.35f))) * (((((vector3.y + 0.1f) / 0.35f) < 0 ? 0 : ((vector3.y + 0.1f) / 0.35f > 1f ? 1f : (vector3.y + 0.1f) / 0.35f)) < 0 ? 0 : (((vector3.y + 0.1f) / 0.35f) < 0 ? 0 : ((vector3.y + 0.1f) / 0.35f > 1f ? 1f : (vector3.y + 0.1f) / 0.35f))) * (((((vector3.y + 0.1f) / 0.35f) < 0 ? 0 : ((vector3.y + 0.1f) / 0.35f > 1f ? 1f : (vector3.y + 0.1f) / 0.35f)) < 0 ? 0 : (((vector3.y + 0.1f) / 0.35f) < 0 ? 0 : ((vector3.y + 0.1f) / 0.35f > 1f ? 1f : (vector3.y + 0.1f) / 0.35f))) + ((((vector3.y + 0.1f) / 0.35f) < 0 ? 0 : ((vector3.y + 0.1f) / 0.35f > 1f ? 1f : (vector3.y + 0.1f) / 0.35f)) < 0 ? 0 : (((vector3.y + 0.1f) / 0.35f) < 0 ? 0 : ((vector3.y + 0.1f) / 0.35f > 1f ? 1f : (vector3.y + 0.1f) / 0.35f)))));
			var local3 = ((((vector3.y + 0.1f) / 0.35f) < 0 ? 0 : ((vector3.y + 0.1f) / 0.35f > 1f ? 1f : (vector3.y + 0.1f) / 0.35f)) < 0 ? 0 : (((vector3.y + 0.1f) / 0.35f) < 0 ? 0 : ((vector3.y + 0.1f) / 0.35f > 1f ? 1f : (vector3.y + 0.1f) / 0.35f))) * (((((vector3.y + 0.1f) / 0.35f) < 0 ? 0 : ((vector3.y + 0.1f) / 0.35f > 1f ? 1f : (vector3.y + 0.1f) / 0.35f)) < 0 ? 0 : (((vector3.y + 0.1f) / 0.35f) < 0 ? 0 : ((vector3.y + 0.1f) / 0.35f > 1f ? 1f : (vector3.y + 0.1f) / 0.35f))) * 3f);
			var local4 = ((Mathf.Abs(vector3.y + -0.02f) / -0.3f + 1f) < 0 ? 0 : (Mathf.Abs(vector3.y + -0.02f) / -0.3f + 1f > 1f ? 1f : Mathf.Abs(vector3.y + -0.02f) / -0.3f + 1f)) * ((Mathf.Abs(vector3.y + -0.02f) / -0.3f + 1f) < 0 ? 0 : (Mathf.Abs(vector3.y + -0.02f) / -0.3f + 1f > 1f ? 1f : Mathf.Abs(vector3.y + -0.02f) / -0.3f + 1f));
			var local5 = (1f - nightWorld.r) * ((local3 - local2 + (1f - (local3 - local2)) * 0) < 0 ? 0 : (local3 - local2 + (1f - (local3 - local2)) * 0 > 1f ? 1f : local3 - local2 + (1f - (local3 - local2)) * 0));
			var local6 = (1f - nightWorld.g) * ((local3 - local2 + (1f - (local3 - local2)) * 0) < 0 ? 0 : (local3 - local2 + (1f - (local3 - local2)) * 0 > 1f ? 1f : local3 - local2 + (1f - (local3 - local2)) * 0));
			var local7 = (1f - nightWorld.b) * ((local3 - local2 + (1f - (local3 - local2)) * 0) < 0 ? 0 : (local3 - local2 + (1f - (local3 - local2)) * 0 > 1f ? 1f : local3 - local2 + (1f - (local3 - local2)) * 0));
			var local8 = (1f - nightWorld.a) * ((local3 - local2 + (1f - (local3 - local2)) * 0) < 0 ? 0 : (local3 - local2 + (1f - (local3 - local2)) * 0 > 1f ? 1f : local3 - local2 + (1f - (local3 - local2)) * 0));
			GrahamVRSandboxDayNight.World = new Color(((sunsetWorld.r + -1f) * (local4 > 1f ? 1f : local4) + 1f) * (nightWorld.r + local5), ((sunsetWorld.g + -1f) * (local4 > 1f ? 1f : local4) + 1f) * (nightWorld.g + local6), ((sunsetWorld.b + -1f) * (local4 > 1f ? 1f : local4) + 1f) * (nightWorld.b + local7), ((sunsetWorld.a + -1f) * (local4 > 1f ? 1f : local4) + 1f) * (nightWorld.a + local8));
			GrahamVRSandboxDayNight.World.a = 1f;
			if (quadMaterial != null) {
				quadMaterial.SetColor(GrahamVRSandboxDayNight.ColorId, GrahamVRSandboxDayNight.World);
			}
			bool num;
			if (quad != null) {
				if (GrahamVRSandboxDayNight.World.r < 0.99f || !(!(GrahamVRSandboxDayNight.World.g < 0.99f))) {
					num = true;
				} else {
					num = GrahamVRSandboxDayNight.World.b < 0.99f;
				}
				quad.enabled = num;
			}
			var num8 = Mathf.GammaToLinearSpace(nightSkyTint.r);
			var num9 = Mathf.GammaToLinearSpace(nightSkyTint.g);
			var num10 = Mathf.GammaToLinearSpace(nightSkyTint.b);
			var num11 = Mathf.GammaToLinearSpace(sunsetSkyTint.r);
			var num12 = Mathf.GammaToLinearSpace(sunsetSkyTint.g);
			var num13 = Mathf.GammaToLinearSpace(sunsetSkyTint.b);
			var num14 = Mathf.GammaToLinearSpace(sunsetGlow.r);
			var num15 = Mathf.GammaToLinearSpace(sunsetGlow.g);
			var num16 = Mathf.GammaToLinearSpace(sunsetGlow.b);
			float num2;
			float num3;
			float num4;
			if (!((vector3.y * Vector3.up.x - vector3.x * Vector3.up.y) * (vector3.y * Vector3.up.x - vector3.x * Vector3.up.y) + ((vector3.z * Vector3.up.y - vector3.y * Vector3.up.z) * (vector3.z * Vector3.up.y - vector3.y * Vector3.up.z) + (vector3.x * Vector3.up.z - vector3.z * Vector3.up.x) * (vector3.x * Vector3.up.z - vector3.z * Vector3.up.x)) < 1e-04f)) {
				num2 = vector3.y * Vector3.up.x - vector3.x * Vector3.up.y;
				num3 = vector3.x * Vector3.up.z - vector3.z * Vector3.up.x;
				num4 = vector3.z * Vector3.up.y - vector3.y * Vector3.up.z;
			} else {
				num2 = Vector3.right.z;
				num3 = Vector3.right.y;
				num4 = Vector3.right.x;
			}
			var local9 = ((local3 - local2 + (1f - (local3 - local2)) * 0) < 0 ? 0 : (local3 - local2 + (1f - (local3 - local2)) * 0 > 1f ? 1f : local3 - local2 + (1f - (local3 - local2)) * 0));
			float x;
			float y;
			float z;
			if (!(Mathf.Sqrt(num2 * num2 + (num4 * num4 + num3 * num3)) > 1e-05f)) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				x = num4 / Mathf.Sqrt(num2 * num2 + (num4 * num4 + num3 * num3));
				y = num3 / Mathf.Sqrt(num2 * num2 + (num4 * num4 + num3 * num3));
				z = num2 / Mathf.Sqrt(num2 * num2 + (num4 * num4 + num3 * num3));
			}
			Shader.SetGlobalVector(GrahamVRSandboxDayNight.SunDirId, new Vector4(vector3.x, vector3.y, vector3.z, 0));
			Shader.SetGlobalVector(GrahamVRSandboxDayNight.SunRightId, new Vector4(x, y, z, 0));
			Shader.SetGlobalVector(GrahamVRSandboxDayNight.SunUpId, new Vector4(vector3.y * z - vector3.z * y, vector3.z * x - vector3.x * z, vector3.x * y - vector3.y * x, 0));
			Shader.SetGlobalVector(GrahamVRSandboxDayNight.SunColorId, Vector4.zero);
			Shader.SetGlobalVector(GrahamVRSandboxDayNight.MoonDirId, new Vector4(-vector3.x, -vector3.y, -vector3.z, 0));
			var num17 = Mathf.GammaToLinearSpace(moonColor.r);
			var num18 = Mathf.GammaToLinearSpace(moonColor.g);
			var num19 = Mathf.GammaToLinearSpace(moonColor.b);
			var local10 = ((((0.05f - vector3.y) / 0.13f) < 0 ? 0 : ((0.05f - vector3.y) / 0.13f > 1f ? 1f : (0.05f - vector3.y) / 0.13f)) < 0 ? 0 : (((0.05f - vector3.y) / 0.13f) < 0 ? 0 : ((0.05f - vector3.y) / 0.13f > 1f ? 1f : (0.05f - vector3.y) / 0.13f))) * (((((0.05f - vector3.y) / 0.13f) < 0 ? 0 : ((0.05f - vector3.y) / 0.13f > 1f ? 1f : (0.05f - vector3.y) / 0.13f)) < 0 ? 0 : (((0.05f - vector3.y) / 0.13f) < 0 ? 0 : ((0.05f - vector3.y) / 0.13f > 1f ? 1f : (0.05f - vector3.y) / 0.13f))) * (((((0.05f - vector3.y) / 0.13f) < 0 ? 0 : ((0.05f - vector3.y) / 0.13f > 1f ? 1f : (0.05f - vector3.y) / 0.13f)) < 0 ? 0 : (((0.05f - vector3.y) / 0.13f) < 0 ? 0 : ((0.05f - vector3.y) / 0.13f > 1f ? 1f : (0.05f - vector3.y) / 0.13f))) + ((((0.05f - vector3.y) / 0.13f) < 0 ? 0 : ((0.05f - vector3.y) / 0.13f > 1f ? 1f : (0.05f - vector3.y) / 0.13f)) < 0 ? 0 : (((0.05f - vector3.y) / 0.13f) < 0 ? 0 : ((0.05f - vector3.y) / 0.13f > 1f ? 1f : (0.05f - vector3.y) / 0.13f)))));
			var local11 = ((((0.05f - vector3.y) / 0.13f) < 0 ? 0 : ((0.05f - vector3.y) / 0.13f > 1f ? 1f : (0.05f - vector3.y) / 0.13f)) < 0 ? 0 : (((0.05f - vector3.y) / 0.13f) < 0 ? 0 : ((0.05f - vector3.y) / 0.13f > 1f ? 1f : (0.05f - vector3.y) / 0.13f))) * (((((0.05f - vector3.y) / 0.13f) < 0 ? 0 : ((0.05f - vector3.y) / 0.13f > 1f ? 1f : (0.05f - vector3.y) / 0.13f)) < 0 ? 0 : (((0.05f - vector3.y) / 0.13f) < 0 ? 0 : ((0.05f - vector3.y) / 0.13f > 1f ? 1f : (0.05f - vector3.y) / 0.13f))) * 3f);
			Shader.SetGlobalVector(GrahamVRSandboxDayNight.MoonColorId, new Vector4(num17, num18, num19, local11 - local10 + (1f - (local11 - local10)) * 0));
			Shader.SetGlobalVector(GrahamVRSandboxDayNight.TintId, new Vector4((num8 + (1f - num8) * local9) * ((num11 + -1f) * (local4 > 1f ? 1f : local4) + 1f), (num9 + (1f - num9) * local9) * ((num12 + -1f) * (local4 > 1f ? 1f : local4) + 1f), (num10 + local9 * (1f - num10)) * ((local4 > 1f ? 1f : local4) * (num13 + -1f) + 1f), 1f));
			Shader.SetGlobalVector(GrahamVRSandboxDayNight.GlowId, new Vector4(local4 * 0.55f * num14, local4 * 0.55f * num15, local4 * 0.55f * num16, 1f));
			var local12 = ((((vector3.y + 0.18f) / 0.24000001f) < 0 ? 0 : ((vector3.y + 0.18f) / 0.24000001f > 1f ? 1f : (vector3.y + 0.18f) / 0.24000001f)) < 0 ? 0 : (((vector3.y + 0.18f) / 0.24000001f) < 0 ? 0 : ((vector3.y + 0.18f) / 0.24000001f > 1f ? 1f : (vector3.y + 0.18f) / 0.24000001f))) * (((((vector3.y + 0.18f) / 0.24000001f) < 0 ? 0 : ((vector3.y + 0.18f) / 0.24000001f > 1f ? 1f : (vector3.y + 0.18f) / 0.24000001f)) < 0 ? 0 : (((vector3.y + 0.18f) / 0.24000001f) < 0 ? 0 : ((vector3.y + 0.18f) / 0.24000001f > 1f ? 1f : (vector3.y + 0.18f) / 0.24000001f))) * (((((vector3.y + 0.18f) / 0.24000001f) < 0 ? 0 : ((vector3.y + 0.18f) / 0.24000001f > 1f ? 1f : (vector3.y + 0.18f) / 0.24000001f)) < 0 ? 0 : (((vector3.y + 0.18f) / 0.24000001f) < 0 ? 0 : ((vector3.y + 0.18f) / 0.24000001f > 1f ? 1f : (vector3.y + 0.18f) / 0.24000001f))) + ((((vector3.y + 0.18f) / 0.24000001f) < 0 ? 0 : ((vector3.y + 0.18f) / 0.24000001f > 1f ? 1f : (vector3.y + 0.18f) / 0.24000001f)) < 0 ? 0 : (((vector3.y + 0.18f) / 0.24000001f) < 0 ? 0 : ((vector3.y + 0.18f) / 0.24000001f > 1f ? 1f : (vector3.y + 0.18f) / 0.24000001f)))));
			var local13 = ((((vector3.y + 0.18f) / 0.24000001f) < 0 ? 0 : ((vector3.y + 0.18f) / 0.24000001f > 1f ? 1f : (vector3.y + 0.18f) / 0.24000001f)) < 0 ? 0 : (((vector3.y + 0.18f) / 0.24000001f) < 0 ? 0 : ((vector3.y + 0.18f) / 0.24000001f > 1f ? 1f : (vector3.y + 0.18f) / 0.24000001f))) * (((((vector3.y + 0.18f) / 0.24000001f) < 0 ? 0 : ((vector3.y + 0.18f) / 0.24000001f > 1f ? 1f : (vector3.y + 0.18f) / 0.24000001f)) < 0 ? 0 : (((vector3.y + 0.18f) / 0.24000001f) < 0 ? 0 : ((vector3.y + 0.18f) / 0.24000001f > 1f ? 1f : (vector3.y + 0.18f) / 0.24000001f))) * 3f);
			Shader.SetGlobalFloat(GrahamVRSandboxDayNight.StarsId, 1f - (local13 - local12 + (1f - (local13 - local12)) * 0));
			Shader.SetGlobalFloat(GrahamVRSandboxDayNight.SkyExposureId, skyExposure);
			var num20 = Mathf.GammaToLinearSpace(hazeColor.r);
			var num21 = Mathf.GammaToLinearSpace(hazeColor.g);
			var num22 = Mathf.GammaToLinearSpace(hazeColor.b);
			var num23 = skyExposure;
			float num5;
			float num6;
			float num7;
			if (quad != null || !UnityEngine.Application.isPlaying) {
				var num24 = Mathf.GammaToLinearSpace(GrahamVRSandboxDayNight.World.r);
				var num25 = Mathf.GammaToLinearSpace(GrahamVRSandboxDayNight.World.g);
				num5 = Mathf.GammaToLinearSpace(GrahamVRSandboxDayNight.World.b);
				num6 = num24;
				num7 = num25;
			} else {
				num5 = 1f;
				num6 = 1f;
				num7 = 1f;
			}
			RenderSettings.fogColor = new Color(Mathf.LinearToGammaSpace((local4 * 0.55f * num14 * 0.45f + (num8 + (1f - num8) * local9) * ((num11 + -1f) * (local4 > 1f ? 1f : local4) + 1f) * num20) * num23 / (num6 < 0.05f ? 0.05f : num6)), Mathf.LinearToGammaSpace((local4 * 0.55f * num15 * 0.45f + (num9 + (1f - num9) * local9) * ((num12 + -1f) * (local4 > 1f ? 1f : local4) + 1f) * num21) * num23 / (num7 < 0.05f ? 0.05f : num7)), Mathf.LinearToGammaSpace(num23 * (local4 * 0.55f * num16 * 0.45f + (num10 + local9 * (1f - num10)) * ((local4 > 1f ? 1f : local4) * (num13 + -1f) + 1f) * num22) / (num5 < 0.05f ? 0.05f : num5)), 1f);
		}

		public GrahamVRSandboxDayNight()
		{
			// Rebuilt from native code (token 0x060003DF, RVA 0x31438C4)
			cycleMinutes = 15f; dayFraction = 0.65f; startTime = 0.2f; noonSunDirection = new Vector3(-0.198f, 0.643f, 0.74f); nightWorld = new Color(0.6f, 0.67f, 0.86f, 1f);
			sunsetWorld = new Color(1f, 0.84f, 0.74f, 1f);
			dayAmbientEquator = new Color(0.52f, 0.58f, 0.67f, 1f); dayAmbientGround = new Color(0.6f, 0.64f, 0.68f, 1f);
			skyExposure = 2f; hazeColor = new Color(0.83f, 0.89f, 0.95f, 1f); nightSkyTint = new Color(0.1f, 0.13f, 0.24f, 1f);
			sunsetSkyTint = new Color(1f, 0.8f, 0.66f, 1f); sunsetGlow.r = 1f; sunsetGlow.g = 0.42f; sunsetGlow.b = 0.13f;
			moonColor.a = 1f;
			sunsetGlow.a = 1f; moonColor.r = 0.85f; moonColor.g = 0.9f; moonColor.b = 1f;
		}

		static GrahamVRSandboxDayNight()
		{
			// Rebuilt from native code (token 0x060003E0, RVA 0x3143948)
			GrahamVRSandboxDayNight.BakedSunDirection = new Vector3(-0.5f, 0.66f, -0.56f);
			GrahamVRSandboxDayNight.World = new Color(1f, 1f, 1f, 1f);
			GrahamVRSandboxDayNight.SunDirId = Shader.PropertyToID("_GVRSkySunDir");
			GrahamVRSandboxDayNight.SunRightId = Shader.PropertyToID("_GVRSkySunRight");
			GrahamVRSandboxDayNight.SunUpId = Shader.PropertyToID("_GVRSkySunUp");
			GrahamVRSandboxDayNight.SunColorId = Shader.PropertyToID("_GVRSkySunColor");
			GrahamVRSandboxDayNight.MoonDirId = Shader.PropertyToID("_GVRSkyMoonDir");
			GrahamVRSandboxDayNight.MoonColorId = Shader.PropertyToID("_GVRSkyMoonColor");
			GrahamVRSandboxDayNight.TintId = Shader.PropertyToID("_GVRSkyTint");
			GrahamVRSandboxDayNight.GlowId = Shader.PropertyToID("_GVRSkyHorizonGlow");
			GrahamVRSandboxDayNight.StarsId = Shader.PropertyToID("_GVRSkyStars");
			GrahamVRSandboxDayNight.SkyExposureId = Shader.PropertyToID("_GVRSkyExposure");
			GrahamVRSandboxDayNight.ColorId = Shader.PropertyToID("_Color");
		}
	}
}
