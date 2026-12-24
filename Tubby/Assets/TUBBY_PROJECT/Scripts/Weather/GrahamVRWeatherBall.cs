using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR.Networking
{
	[RequireComponent(typeof(Collider))]
	public class GrahamVRWeatherBall : MonoBehaviour
	{
		public GrahamWeather.Kind Weather;

		[Header("Visuals")]
		public Renderer TargetRenderer;

		public Color OnColor;

		public Color OffColor;

		public TMP_Text Label;

		[Header("Press")]
		public float Cooldown;

		public AudioSource Audio;

		public AudioClip PressSound;

		private float nextPress;

		private float squish;

		private Vector3 baseScale;

		private MaterialPropertyBlock mpb;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000C67, RVA 0x2FDEE18)
			GetComponent<Collider>().isTrigger = true;
			if (TargetRenderer == null) {
				TargetRenderer = GetComponent<Renderer>();
			}
			baseScale = this.transform.localScale;
			mpb = new MaterialPropertyBlock();
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000C68, RVA 0x2FDEF3C)
			GrahamWeather.OnChanged += Refresh;
			Refresh();
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000C69, RVA 0x2FDF23C)
			GrahamWeather.OnChanged -= Refresh;
		}

		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x06000C6A, RVA 0x2FDF2DC)
			if (!other.CompareTag("HandTag")) return;
			if (!(Time.unscaledTime < nextPress)) {
				squish = 1f;
				nextPress = Time.unscaledTime + Cooldown;
				GrahamVRUISound.Play(this.transform.position);
				GrahamVRWeatherBall.Buzz();
				GrahamWeather.Toggle(Weather);
			}
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000C6B, RVA 0x2FDF598)
			if (squish <= 0) return;
			var unscaledDeltaTime = Time.unscaledDeltaTime;
			squish = (!(Mathf.Abs(0 - squish) <= unscaledDeltaTime * 4f) ? squish + (!(0 - squish >= 0) ? -(unscaledDeltaTime * 4f) : unscaledDeltaTime * 4f) : 0);
			var transform = this.transform;
			var num = Mathf.Sin(squish * -3.1415927f);
			transform.localScale = new Vector3(baseScale.x * (num * 0.15f + 1f), baseScale.y * (num * 0.15f + 1f), baseScale.z * (num * 0.15f + 1f));
		}

		private void Refresh()
		{
			// Rebuilt from native code (token 0x06000C6C, RVA 0x2FDEFE4)
			ref float grahamVRWeatherBall = ref OffColor.b;
			ref float grahamVRWeatherBall2 = ref OffColor.a;
			ref float grahamVRWeatherBall3 = ref OffColor.g;
			var isOn = GrahamWeather.IsOn(Weather);
			float r;
			if (TargetRenderer != null) {
				if (!isOn) {
					grahamVRWeatherBall = ref OffColor.b;
					grahamVRWeatherBall2 = ref OffColor.a;
					r = OffColor.r;
					grahamVRWeatherBall3 = ref OffColor.g;
				} else {
					grahamVRWeatherBall = ref OnColor.b;
					grahamVRWeatherBall2 = ref OnColor.a;
					r = OnColor.r;
					grahamVRWeatherBall3 = ref OnColor.g;
				}
				var local = r;
				var local2 = grahamVRWeatherBall3;
				var local3 = grahamVRWeatherBall;
				var local4 = grahamVRWeatherBall2;
				TargetRenderer.GetPropertyBlock(mpb);
				mpb.SetColor("_Color", new Color(local, local2, local3, local4));
				mpb.SetColor("_BaseColor", new Color(local, local2, local3, local4));
				TargetRenderer.SetPropertyBlock(mpb);
			}
			if (Label == null) return;
			var tmP_Text = Label;
			var text = (((GrahamWeather.Kind)Weather).ToString()).ToUpper();
			tmP_Text.text = text + (isOn ? ": ON" : ": OFF");
		}

		private static void Buzz()
		{
			// Rebuilt from native code (token 0x06000C6D, RVA 0x2FDF3C8)
			List<InputDevice> devices = new List<InputDevice>();
			InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller, devices);
			foreach (InputDevice device in devices)
			{
				if (device.TryGetHapticCapabilities(out HapticCapabilities capabilities) && capabilities.supportsImpulse)
				{
					device.SendHapticImpulse(0u, 0.35f, 0.06f);
				}
			}
		}

		public GrahamVRWeatherBall()
		{
			// Rebuilt from native code (token 0x06000C6E, RVA 0x2FDF668)
			Cooldown = 0.5f;
			OnColor = new Color(0.35f, 0.75f, 1f, 1f); OffColor = new Color(0.35f, 0.35f, 0.35f, 1f);
		}
	}
}
