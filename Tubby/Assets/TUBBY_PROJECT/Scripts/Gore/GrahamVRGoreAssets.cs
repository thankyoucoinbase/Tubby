using UnityEngine;

namespace GrahamVR
{
	[CreateAssetMenu(menuName = "Tubby/Gore Assets", fileName = "GoreAssets")]
	public class GrahamVRGoreAssets : ScriptableObject
	{
		[Header("Materials")]
		public Material bloodParticle;

		public Material bloodMist;

		public Texture2D skinBlood;

		public Material bloodSplat;

		public Material bloodDecal;

		public Material meat;

		public Material poo;

		public Material bone;

		public Material intestine;

		[Header("Sounds")]
		public Mesh[] spineSlices;

		public Material spineMaterial;

		public Mesh[] organs;

		public Material organMaterial;

		public Mesh boneEnd;

		public Mesh[] lods;

		public Material cutCap;

		public Material strand;

		public Shader bloodField;

		public Shader lining;

		public AudioClip[] tear;

		public AudioClip[] bone_;

		public AudioClip[] squelch;

		public AudioClip[] blood;

		public AudioClip[] splat;

		public AudioClip[] guts;

		public AudioClip[] pull;

		public Mesh Lod(Mesh mesh, int level)
		{
			// Rebuilt from native code (token 0x06000027, RVA 0x2F40870)
			UnityEngine.Mesh mesh2;
			if (lods != null) {
				if (mesh == null) {
					mesh2 = null;
					return mesh2;
				}
				var meshArray = lods;
				if (!(meshArray.Length < 1)) {
					var local = 0;
					var num = meshArray.Length & 0xFFFFFFFF;
					while (true) {
						var mesh3 = meshArray[local];
						if (mesh3 != null) {
							if (mesh3.name == string.Concat("Lod", level.ToString(), "_", mesh.name)) {
								mesh2 = mesh3;
								return mesh2;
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
			}
			mesh2 = null;
			return mesh2;
		}

		public Mesh Organ(string name)
		{
			// Rebuilt from native code (token 0x06000028, RVA 0x2F40A04)
			UnityEngine.Mesh mesh;
			var meshArray = organs;
			if (!(meshArray == null || meshArray.Length < 1)) {
				var local = 0;
				var num = meshArray.Length & 0xFFFFFFFF;
				while (true) {
					var mesh2 = meshArray[local];
					if (mesh2 != null) {
						if (mesh2.name == string.Concat("Organ_", name)) {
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
	}
}
