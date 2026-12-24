using UnityEngine;

namespace Photon.Pun.Demo.SlotRacer.Utils
{
	public static class Bezier
	{
		public static Vector3 GetPoint(Vector3 p0, Vector3 p1, Vector3 p2, float t)
		{
			// Rebuilt from native code (token 0x0600021F, RVA 0x577A178)
			return new Vector3(p2.x * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * (t < 0 ? 0 : (t > 1f ? 1f : t))) + (p0.x * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * (1f - (t < 0 ? 0 : (t > 1f ? 1f : t)))) + p1.x * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * (1f - (t < 0 ? 0 : (t > 1f ? 1f : t)) + (1f - (t < 0 ? 0 : (t > 1f ? 1f : t)))))), p2.y * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * (t < 0 ? 0 : (t > 1f ? 1f : t))) + (p0.y * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * (1f - (t < 0 ? 0 : (t > 1f ? 1f : t)))) + p1.y * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * (1f - (t < 0 ? 0 : (t > 1f ? 1f : t)) + (1f - (t < 0 ? 0 : (t > 1f ? 1f : t)))))), p2.z * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * (t < 0 ? 0 : (t > 1f ? 1f : t))) + (p0.z * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * (1f - (t < 0 ? 0 : (t > 1f ? 1f : t)))) + p1.z * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * (1f - (t < 0 ? 0 : (t > 1f ? 1f : t)) + (1f - (t < 0 ? 0 : (t > 1f ? 1f : t)))))));
		}

		public static Vector3 GetFirstDerivative(Vector3 p0, Vector3 p1, Vector3 p2, float t)
		{
			// Rebuilt from native code (token 0x06000220, RVA 0x577A1F0)
			return new Vector3((p2.x - p1.x) * (t + t) + (p1.x - p0.x) * (1f - t + (1f - t)), (p2.y - p1.y) * (t + t) + (p1.y - p0.y) * (1f - t + (1f - t)), (p2.z - p1.z) * (t + t) + (p1.z - p0.z) * (1f - t + (1f - t)));
		}

		public static Vector3 GetPoint(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
		{
			// Rebuilt from native code (token 0x06000221, RVA 0x577A24C)
			return new Vector3(p3.x * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * (t < 0 ? 0 : (t > 1f ? 1f : t)))) + (p2.x * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * 3f))) + (p0.x * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * (1f - (t < 0 ? 0 : (t > 1f ? 1f : t))))) + p1.x * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * 3f))))), p3.y * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * (t < 0 ? 0 : (t > 1f ? 1f : t)))) + (p2.y * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * 3f))) + (p0.y * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * (1f - (t < 0 ? 0 : (t > 1f ? 1f : t))))) + p1.y * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * 3f))))), p3.z * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * (t < 0 ? 0 : (t > 1f ? 1f : t)))) + (p2.z * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * 3f))) + (p0.z * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * (1f - (t < 0 ? 0 : (t > 1f ? 1f : t))))) + p1.z * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * 3f))))));
		}

		public static Vector3 GetFirstDerivative(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
		{
			// Rebuilt from native code (token 0x06000222, RVA 0x577A2FC)
			return new Vector3((p3.x - p2.x) * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * 3f)) + ((p1.x - p0.x) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * 3f)) + (p2.x - p1.x) * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * 6f))), (p3.y - p2.y) * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * 3f)) + ((p1.y - p0.y) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * 3f)) + (p2.y - p1.y) * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * 6f))), (p3.z - p2.z) * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * 3f)) + ((p1.z - p0.z) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * 3f)) + (p2.z - p1.z) * ((t < 0 ? 0 : (t > 1f ? 1f : t)) * ((1f - (t < 0 ? 0 : (t > 1f ? 1f : t))) * 6f))));
		}
	}
}
