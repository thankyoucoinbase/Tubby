using System;
using Unity.XR.Oculus;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR.Admin
{
	public sealed class GrahamVRAdminStats
	{
		public const int HistorySize = 120;

		public readonly float[] FrameMs;

		private int next;

		private float windowTime;

		private int windowFrames;

		private float windowWorst;

		private float nextTargetRead;

		public int Count { get; private set; }

		public float Fps { get; private set; }

		public float AverageMs { get; private set; }

		public float WorstMs { get; private set; }

		public float TargetFps { get; private set; }

		public int Oldest
		{
			get
			{
				// Rebuilt from native code (token 0x060010FF, RVA 0x30531D4)
				if (Count >= 120) {
					return next;
				}
				return 0;
			}
		}

		public void Sample(float deltaTime)
		{
			// Rebuilt from native code (token 0x06001101, RVA 0x304CCE4)
			var local = next + 1;
			var num2 = Count;
			FrameMs[next] = deltaTime * 1000f;
			next = local % 120;
			if (!(num2 > 119)) {
				Count = num2 + 1;
			}
			var local2 = windowFrames + 1;
			windowFrames = local2;
			var local3 = windowTime + deltaTime;
			windowTime = local3;
			float num;
			if (!(deltaTime * 1000f > windowWorst)) {
				num = windowWorst;
			} else {
				windowWorst = deltaTime * 1000f;
				num = deltaTime * 1000f;
			}
			if (!(!(local3 >= 0.5f))) {
				windowTime = 0f;
				windowFrames = 0;
				windowWorst = 0f;
				Fps = (float)local2 / local3;
				AverageMs = local3 * 1000f / (float)local2;
				WorstMs = num;
			}
			if (!(Time.unscaledTime >= nextTargetRead)) return;
			nextTargetRead = Time.unscaledTime + 2f;
			TargetFps = GrahamVRAdminStats.ReadTargetFps();
		}

		public Color FpsColor(GrahamVRAdminStyle style)
		{
			// Rebuilt from native code (token 0x06001102, RVA 0x3044374)
			float b;
			float a;
			float r;
			float g;
			if (Fps >= TargetFps * 0.95f) {
				b = style.good.b;
				a = style.good.a;
				r = style.good.r;
				g = style.good.g;
			} else if (Fps >= TargetFps * 0.8f) {
				b = style.warning.b;
				a = style.warning.a;
				r = style.warning.r;
				g = style.warning.g;
			} else {
				b = style.error.b;
				a = style.error.a;
				r = style.error.r;
				g = style.error.g;
			}
			return new Color(r, g, b, a);
		}

		private static float ReadTargetFps()
		{
			// Rebuilt from native code (token 0x06001103, RVA 0x30531F0)
			if (XRSettings.isDeviceActive)
			{
				try
				{
					if (Performance.TryGetDisplayRefreshRate(out float rate) && rate > 1f)
					{
						return rate;
					}
				}
				catch (Exception)
				{
				}
			}
			double refreshRate = Screen.currentResolution.refreshRateRatio.value;
			return refreshRate > 1.0 ? (float)refreshRate : 60f;
		}

		public GrahamVRAdminStats()
		{
			// Rebuilt from native code (token 0x06001100, RVA 0x304ACE4)
			FrameMs = new float[120];
			TargetFps = 72f;
		}
	}
}
