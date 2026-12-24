using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	internal static class WorldPointer
	{
		public static bool Raycast(GrahamVRAdminPanel panel, float maxDistance, bool triggers, out RaycastHit hit)
		{
			// Rebuilt from native code (token 0x060012C4, RVA 0x308D2D8)
			hit = default;
			if (!panel.HasPointer || panel.PointerOverPanel) return false;
			Ray ray = panel.PointerRay;
			Transform root = panel.Rig != null && panel.Rig.Refresh() ? panel.Rig.Root : null;
			for (int i = 0; i < 4; i++)
			{
				if (!Physics.Raycast(ray, out hit, maxDistance, -1, triggers ? QueryTriggerInteraction.Collide : QueryTriggerInteraction.Ignore)) return false;
				if (root == null || !hit.collider.transform.IsChildOf(root)) return true;
				ray.origin = hit.point + ray.direction * 0.01f;
				maxDistance -= hit.distance;
			}
			return false;
		}

		public static void Cross(GrahamVRAdminDebugDraw lines, Vector3 p, float size, Color32 color)
		{
			// Rebuilt from native code (token 0x060012C5, RVA 0x308D4E4)
			lines.Line(new Vector3(p.x - Vector3.right.x * size, p.y - Vector3.right.y * size, p.z - Vector3.right.z * size), new Vector3(p.x + Vector3.right.x * size, p.y + Vector3.right.y * size, p.z + Vector3.right.z * size), color);
			lines.Line(new Vector3(p.x - Vector3.up.x * size, p.y - Vector3.up.y * size, p.z - Vector3.up.z * size), new Vector3(p.x + Vector3.up.x * size, p.y + Vector3.up.y * size, p.z + Vector3.up.z * size), color);
			lines.Line(new Vector3(p.x - Vector3.forward.x * size, p.y - Vector3.forward.y * size, p.z - Vector3.forward.z * size), new Vector3(p.x + Vector3.forward.x * size, p.y + Vector3.forward.y * size, p.z + Vector3.forward.z * size), color);
		}
	}
}
