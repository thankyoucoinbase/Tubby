using UnityEngine;

namespace GrahamVR
{
	public static class GrahamDamage
	{
		public static GrahamVRDamageable Find(Collider c)
		{
			// Rebuilt from native code (token 0x06000204, RVA 0x3107D98)
			GrahamVRDamageable grahamVRDamageable;
			if (c == null) {
				grahamVRDamageable = null;
				return grahamVRDamageable;
			}
			var grahamDamageLink = c.GetComponentInParent<GrahamDamageLink>();
			if (grahamDamageLink != null) {
				if (grahamDamageLink.target != null) {
					return grahamDamageLink.target as GrahamVRDamageable;
				}
			}
			var componentsInParent = c.GetComponentsInParent<MonoBehaviour>();
			if (!(componentsInParent.Length < 1)) {
				var local = 0;
				var num = componentsInParent.Length & 0xFFFFFFFF;
				while (true) {
					var grahamVRDamageable2 = componentsInParent[local] as GrahamVRDamageable;
					if (grahamVRDamageable2 != null) {
						grahamVRDamageable = grahamVRDamageable2;
						return grahamVRDamageable;
					}
					if (local + 1 < (int)componentsInParent.Length) {
						local++;
						num = componentsInParent.Length;
						continue;
					}
					break;
				}
			}
			grahamVRDamageable = null;
			return grahamVRDamageable;
		}
	}
}
