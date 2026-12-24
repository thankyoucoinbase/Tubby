using UnityEngine;
using UnityEngine.AI;

namespace GrahamVR.Bots
{
	[ExecuteAlways]
	[DefaultExecutionOrder(-10000)]
	public class GrahamVRMonsterNavMesh : MonoBehaviour
	{
		public NavMeshData navMesh;

		private NavMeshDataInstance instance;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000840, RVA 0x2F959F4)
			if (navMesh != null) {
				if (instance.valid) return;
				instance = NavMesh.AddNavMeshData(navMesh, this.transform.position, this.transform.rotation);
				return;
			}
			Debug.LogWarning("[MonsterNavMesh] No NavMesh asset set - the monsters won't move.", this);
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000841, RVA 0x2F95B54)
			if (!instance.valid) return;
			instance.Remove();
		}

		public GrahamVRMonsterNavMesh()
		{
			// Rebuilt from native code (token 0x06000842, RVA 0x2F95B84): base constructor only
		}
	}
}
