using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrahamVR
{
	[DefaultExecutionOrder(32000)]
	public class GrahamVRSceneLightmaps : MonoBehaviour
	{
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Hook()
		{
			// Rebuilt from native code (token 0x0600031E, RVA 0x3129DE0)
			SceneManager.sceneLoaded -= GrahamVRSceneLightmaps.OnLoaded;
			SceneManager.sceneLoaded += GrahamVRSceneLightmaps.OnLoaded;
		}

		private static void OnLoaded(Scene scene, LoadSceneMode mode)
		{
			// Rebuilt from native code (token 0x0600031F, RVA 0x3129EA8)
			if (mode == LoadSceneMode.Single) {
				var gameObject = new GameObject("Scene Lightmaps");
				SceneManager.MoveGameObjectToScene(gameObject, scene);
				gameObject.AddComponent<GrahamVRSceneLightmaps>();
			}
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x06000320, RVA 0x3129F80)
			ftLightmapsStorage ftLightmapsStorage2;
			var scene = this.gameObject.scene;
			var scene2 = scene;
			var inScene = ftLightmaps.FindInScene("!ftraceLightmaps", scene);
			if (!(bool)inScene) {
				ftLightmapsStorage2 = null;
			} else {
				ftLightmapsStorage2 = inScene.GetComponent<ftLightmapsStorage>();
			}
			int num;
			if ((bool)ftLightmapsStorage2) {
				var hashSet = new System.Collections.Generic.HashSet<Renderer>(ftLightmapsStorage2.bakedRenderers);
				var rootGameObjects = scene2.GetRootGameObjects();
				if (!(rootGameObjects.Length < 1)) {
					var local = 0;
					while (true) {
						var componentsInChildren = rootGameObjects[local].GetComponentsInChildren<Renderer>(true);
						if (componentsInChildren.Length < 1) {
							num = local;
						} else {
							var local2 = 0;
							var local3 = local;
							do {
								var renderer = componentsInChildren[(int)local2];
								if (!((renderer.lightmapIndex & (1L << 31)) != 0 || renderer.lightmapIndex > 0xFFFD)) {
									if (!hashSet.Contains(renderer)) {
										renderer.lightmapIndex = -1;
									}
								}
								local2++;
							} while (local2 < componentsInChildren.Length);
							num = local3;
						}
						if (num + 1 < rootGameObjects.Length) {
							local = num + 1;
							continue;
						}
						break;
					}
				}
				LightmapSettings.lightmaps = new LightmapData[0];
				ftLightmaps.RefreshScene(scene2, ftLightmapsStorage2, true, false, true);
			}
			Object.Destroy(this.gameObject);
		}
	}
}
