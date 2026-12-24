using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRScreenFade : MonoBehaviour
	{
		public static float OutTime;

		public static float InTime;

		public static int SettleFrames;

		private static GrahamVRScreenFade instance;

		private Renderer rend;

		private Material mat;

		private float alpha;

		private Coroutine running;

		private static GrahamVRScreenFade Instance
		{
			get
			{
				// Rebuilt from native code (token 0x06000AFE, RVA 0x2FC586C)
				if (!(bool)GrahamVRScreenFade.instance) {
					var gameObject = new GameObject("Graham Screen Fade");
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
					GrahamVRScreenFade.instance = gameObject.AddComponent<GrahamVRScreenFade>();
					GrahamVRScreenFade.instance.Build();
				}
				return GrahamVRScreenFade.instance;
			}
		}

		public static float Alpha
		{
			get
			{
				// Rebuilt from native code (token 0x06000AFF, RVA 0x2FC5CB4)
				float alpha2;
				if (!(bool)GrahamVRScreenFade.instance) {
					alpha2 = 0;
				} else {
					alpha2 = GrahamVRScreenFade.instance.alpha;
				}
				return alpha2;
			}
		}

		public static Coroutine Out(float time = -1f)
		{
			// Rebuilt from native code (token 0x06000B00, RVA 0x2FC5D70)
			float num;
			if (!(time < 0)) {
				num = time;
			} else {
				num = GrahamVRScreenFade.OutTime;
			}
			return GrahamVRScreenFade.Instance.Run(1f, num, 0);
		}

		public static Coroutine InAfterLoad(float time = -1f)
		{
			// Rebuilt from native code (token 0x06000B01, RVA 0x2FC5E88)
			float num;
			if (!(time < 0)) {
				num = time;
			} else {
				num = GrahamVRScreenFade.InTime;
			}
			return GrahamVRScreenFade.Instance.Run(0, num, GrahamVRScreenFade.SettleFrames);
		}

		public static void Black()
		{
			// Rebuilt from native code (token 0x06000B02, RVA 0x2FC5F40)
			GrahamVRScreenFade.Instance.Set(1f);
		}

		private void Build()
		{
			// Rebuilt from native code (token 0x06000B03, RVA 0x2FC59E0)
			this.gameObject.AddComponent<MeshFilter>().sharedMesh = UnityEngine.Resources.GetBuiltinResource<UnityEngine.Mesh>("Sphere.fbx");
			rend = this.gameObject.AddComponent<MeshRenderer>();
			var material2 = UnityEngine.Resources.Load<Material>("GrahamScreenFade");
			Material material;
			if (!(bool)material2) {
				material = new Material(Shader.Find("GrahamVR/ScreenFade"));
			} else {
				material = new Material(material2);
			}
			mat = material;
			rend.sharedMaterial = mat;
			rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
			rend.receiveShadows = false;
			rend.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
			rend.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
			this.transform.localScale = new Vector3(Vector3.one.x * 0.6f, Vector3.one.y * 0.6f, Vector3.one.z * 0.6f);
			Set(0);
		}

		private Coroutine Run(float to, float time, int waitFrames)
		{
			// Rebuilt from native code (token 0x06000B04, RVA 0x2FC5E0C)
			if (running != null) {
				StopCoroutine(running);
			}
			running = StartCoroutine(Fade(to, time, waitFrames));
			return running;
		}

		private IEnumerator Fade(float to, float time, int waitFrames)
		{
			// Rebuilt from native code (token 0x06000B05, RVA 0x2FC6084)
			for (int i = 0; i < waitFrames; i++)
			{
				yield return null;
			}
			float from = alpha;
			float t = 0f;
			while (t < 1f)
			{
				float dt = Time.unscaledDeltaTime;
				t += (to > from ? dt : Mathf.Min(dt, 1f / 30f)) / Mathf.Max(time, 0.01f);
				Set(Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t))));
				yield return null;
			}
			Set(to);
			running = null;
		}

		private void Set(float a)
		{
			// Rebuilt from native code (token 0x06000B06, RVA 0x2FC5F9C)
			alpha = a;
			if ((bool)mat) {
				mat.color = new Color(0, 0, 0, a);
			}
			if (!(bool)rend) return;
			rend.enabled = a > 0.001f;
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000B07, RVA 0x2FC613C)
			Follow();
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000B08, RVA 0x2FC62C4)
			UnityEngine.Application.onBeforeRender += Follow;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000B09, RVA 0x2FC6368)
			UnityEngine.Application.onBeforeRender -= Follow;
		}

		private void Follow()
		{
			// Rebuilt from native code (token 0x06000B0A, RVA 0x2FC6140)
			if (!(bool)rend) return;
			if (!rend.enabled) return;
			var main = Camera.main;
			Camera camera;
			if ((bool)main) {
				camera = main;
			} else {
				var allCameras = Camera.allCameras;
				if (allCameras.Length < 1) {
					camera = main;
				} else {
					var local = 0;
					while (true) {
						var camera2 = allCameras[local];
						if (camera2.stereoTargetEye != StereoTargetEyeMask.None) {
							camera = camera2;
							break;
						}
						if (local + 1 < allCameras.Length) {
							local++;
							continue;
						}
						camera = main;
						break;
					}
				}
			}
			if (!(bool)camera) return;
			this.transform.position = camera.transform.position;
		}

		static GrahamVRScreenFade()
		{
			// Rebuilt from native code (token 0x06000B0C, RVA 0x2FC6414)
			GrahamVRScreenFade.OutTime = 0.22f; GrahamVRScreenFade.InTime = 0.35f;
			GrahamVRScreenFade.SettleFrames = 6;
		}
	}
}
