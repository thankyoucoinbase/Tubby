using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.Company
{
	public class GrahamVRMenuSnow : MonoBehaviour
	{
		[SerializeField]
		private List<RectTransform> flakes;

		[SerializeField]
		private List<float> speeds;

		[SerializeField]
		private List<float> spins;

		[SerializeField]
		private List<Image> lights;

		[SerializeField]
		private List<Color> lightColours;

		[SerializeField]
		private List<RectTransform> spinners;

		[SerializeField]
		private List<float> spinnerSpeeds;

		public float sway;

		public float twinkleSpeed;

		private const float AnimationRate = 24f;

		private const float AnimateWithin = 8f;

		private RectTransform area;

		private float pending;

		public void Add(RectTransform flake, float speed, float spin = 0f)
		{
			// Rebuilt from native code (token 0x060014E5, RVA 0x30BC4F4)
			flakes.Add(flake);
			speeds.Add(speed);
			spins.Add(spin);
		}

		public void AddLight(Image bulb)
		{
			// Rebuilt from native code (token 0x060014E6, RVA 0x30BC67C)
			lights.Add(bulb);
			var list = lightColours;
			var color = bulb.color;
			list.Add(color);
		}

		public void AddSpinner(RectTransform piece, float degreesPerSecond)
		{
			// Rebuilt from native code (token 0x060014E7, RVA 0x30BC7B4)
			spinners.Add(piece);
			spinnerSpeeds.Add(degreesPerSecond);
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x060014E8, RVA 0x30BC8E0)
			area = (RectTransform)this.transform;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060014E9, RVA 0x30BC968)
			float num = default;
			float num2 = default;
			var unscaledDeltaTime = Time.unscaledDeltaTime;
			var local = pending + unscaledDeltaTime;
			pending = pending + unscaledDeltaTime;
			if (local < 0.041666668f) return;
			var main = Camera.main;
			if (!(main == null)) {
				var position = main.transform.position;
				var position2 = this.transform.position;
				if (!((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)) > 64f)) {
					var rect = area.rect;
					var num3 = pending;
					pending = 0f;
					var unscaledTime = Time.unscaledTime;
					for (int local2 = 0; local2 < flakes.Count; local2++) {
						var rectTransform = flakes[local2];
						if (!(rectTransform == null)) {
							var anchoredPosition = rectTransform.anchoredPosition;
							var num4 = speeds[local2];
							var num5 = Mathf.Sin(unscaledTime * 0.8f + (float)local2 * 1.7f);
							if (!(anchoredPosition.y - num3 * num4 < -4f)) {
								num = anchoredPosition.x + num3 * (num5 * sway); num2 = anchoredPosition.y - num3 * num4;
							} else {
								var local3 = (float)(local2 + 1) * 37f + (anchoredPosition.x + num3 * (num5 * sway)) - rect.width * Mathf.Floor(((float)(local2 + 1) * 37f + (anchoredPosition.x + num3 * (num5 * sway))) / rect.width);
								num = (local3 < 0 ? 0 : (local3 > rect.width ? rect.width : local3));
								num2 = rect.height + 4f;
							}
							rectTransform.anchoredPosition = new Vector2(num, num2);
							if (!(local2 >= spins.Count || spins[local2] == 0)) {
								rectTransform.Rotate(0, 0, num3 * spins[local2]);
							}
						}
					}
					for (int local4 = 0; local4 < spinners.Count; local4++) {
						if (spinners[local4] != null) {
							spinners[local4].Rotate(0, 0, num3 * spinnerSpeeds[local4]);
						}
					}
					for (int local5 = 0; local5 < lights.Count; local5++) {
						var image = lights[local5];
						if (!(image == null)) {
							var color = lightColours[local5];
							var num6 = Mathf.Sin((float)local5 * 1.3f + unscaledTime * twinkleSpeed);
							image.color = new Color(color.r, color.g, color.b, color.a * (num6 * 0.45f + 0.55f));
						}
					}
					return;
				}
			}
			pending = 0f;
		}

		public GrahamVRMenuSnow()
		{
			// Rebuilt from native code (token 0x060014EA, RVA 0x30BCE64)
			flakes = new List<RectTransform>();
			speeds = new List<float>();
			spins = new List<float>();
			lights = new List<UnityEngine.UI.Image>();
			lightColours = new List<Color>();
			spinners = new List<RectTransform>();
			spinnerSpeeds = new List<float>();
			sway = 4f; twinkleSpeed = 3f;
		}
	}
}
