using UnityEngine;

namespace GrahamVR
{
	public interface GrahamVRSandboxMelee
	{
		bool Touches(Vector3 hand, out Vector3 point);

		void Punched(float damage, Vector3 point, Vector3 dir);

		Transform Limb(int part);

		void Rip(int part, Vector3 dir, int hand);
	}
}
