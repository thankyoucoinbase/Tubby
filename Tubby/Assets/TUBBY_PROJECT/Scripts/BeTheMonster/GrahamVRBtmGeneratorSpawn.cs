using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.BTM
{
	public class GrahamVRBtmGeneratorSpawn : MonoBehaviour
	{
		public string mapId;

		public static readonly List<GrahamVRBtmGeneratorSpawn> All;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000D42, RVA 0x2FFEF7C)
			if (!GrahamVRBtmGeneratorSpawn.All.Contains(this)) {
				GrahamVRBtmGeneratorSpawn.All.Add(this);
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000D43, RVA 0x2FFF0A0)
			GrahamVRBtmGeneratorSpawn.All.Remove(this);
		}

		private void OnDrawGizmos()
		{
			// Rebuilt from native code (token 0x06000D44, RVA 0x2FFF120)
			Gizmos.matrix = this.transform.localToWorldMatrix;
			Gizmos.color = new Color(1f, 0.85f, 0.1f, 0.35f);
			Gizmos.DrawCube(new Vector3(0, 0.6f, 0), new Vector3(1.2f, 1.2f, 1.1f));
			Gizmos.color = new Color(1f, 0.85f, 0.1f, 1f);
			Gizmos.DrawWireCube(new Vector3(0, 0.6f, 0), new Vector3(1.2f, 1.2f, 1.1f));
		}

		public GrahamVRBtmGeneratorSpawn()
		{
			// Rebuilt from native code (token 0x06000D45, RVA 0x2FFF220)
			mapId = "facility";
		}

		static GrahamVRBtmGeneratorSpawn()
		{
			// Rebuilt from native code (token 0x06000D46, RVA 0x2FFF278)
			GrahamVRBtmGeneratorSpawn.All = new List<GrahamVRBtmGeneratorSpawn>();
		}
	}
}
