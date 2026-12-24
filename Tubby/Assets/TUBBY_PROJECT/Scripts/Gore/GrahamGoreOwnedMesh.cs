using UnityEngine;

namespace GrahamVR
{
	public class GrahamGoreOwnedMesh : MonoBehaviour
	{
		public Mesh mesh;

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000087, RVA 0x2F51844)
			if (mesh == null) return;
			Destroy(mesh);
		}
	}
}
