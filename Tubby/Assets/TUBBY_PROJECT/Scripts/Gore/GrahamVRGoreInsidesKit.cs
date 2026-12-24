using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRGoreInsidesKit : ScriptableObject
	{
		public Mesh[] meshes;

		public Material flesh;

		public Material wall;

		public Matrix4x4 axis;

		public Mesh Get(string name)
		{
			// Rebuilt from native code (token 0x060000E1, RVA 0x2F60614)
			UnityEngine.Mesh mesh;
			var meshArray = meshes;
			if (!(meshArray.Length < 1)) {
				var local = 0;
				var num = meshArray.Length & 0xFFFFFFFF;
				while (true) {
					var mesh2 = meshArray[local];
					if (mesh2 != null) {
						if (mesh2.name == name) {
							mesh = mesh2;
							return mesh;
						}
					}
					if (local + 1 < (int)meshArray.Length) {
						local++;
						num = meshArray.Length;
						continue;
					}
					break;
				}
			}
			mesh = null;
			return mesh;
		}

		public GrahamVRGoreInsidesKit()
		{
			// Rebuilt from native code (token 0x060000E2, RVA 0x2F6149C)
			meshes = new UnityEngine.Mesh[0];
			axis = Matrix4x4.identity;
		}
	}
}
