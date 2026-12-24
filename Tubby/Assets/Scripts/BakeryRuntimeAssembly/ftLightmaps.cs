using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class ftLightmaps
{
	private struct LightmapAdditionalData
	{
		public Texture2D rnm0;

		public Texture2D rnm1;

		public Texture2D rnm2;

		public int mode;
	}

	private static List<int> lightmapRefCount;

	private static List<LightmapAdditionalData> globalMapsAdditional;

	private static int directionalMode;

	static ftLightmaps()
	{
		// Rebuilt from native code (token 0x06000037, RVA 0x319AE98)
		ftLightmaps.directionalMode = -1;
		SceneManager.activeSceneChanged -= ftLightmaps.OnSceneChangedPlay;
		SceneManager.activeSceneChanged += ftLightmaps.OnSceneChangedPlay;
	}

	private static void SetDirectionalMode()
	{
		// Rebuilt from native code (token 0x06000038, RVA 0x319AF84)
		if (ftLightmaps.directionalMode < 0) return;
		LightmapSettings.lightmapsMode = (LightmapsMode)(ftLightmaps.directionalMode == 1 ? 1 : 0);
	}

	private static void OnSceneChangedPlay(Scene prev, Scene next)
	{
		// Rebuilt from native code (token 0x06000039, RVA 0x319B010)
		ftLightmaps.SetDirectionalMode();
	}

	public static void RefreshFull()
	{
		// Rebuilt from native code (token 0x0600003A, RVA 0x319B05C)
		var activeScene = SceneManager.GetActiveScene();
		var sceneCount = SceneManager.sceneCount;
		if (!(sceneCount < 1)) {
			var local = 0;
			do {
				var sceneAt = SceneManager.GetSceneAt(local);
				if (sceneAt.isLoaded) {
					if (!sceneAt.isSubScene) {
						SceneManager.SetActiveScene(sceneAt);
						if ((bool)ftLightmaps.FindInScene("!ftraceLightmaps", sceneAt)) {
							LightmapSettings.lightmaps = new LightmapData[0];
						}
					}
				}
				local++;
			} while (sceneCount != local);
			for (int local2 = 0; local2 < sceneCount; local2++) {
				var sceneAt2 = SceneManager.GetSceneAt(local2);
				if (!sceneAt2.isSubScene) {
					ftLightmaps.RefreshScene(sceneAt2, null, true, false, true);
				}
			}
		}
		SceneManager.SetActiveScene(activeScene);
	}

	public static GameObject FindInScene(string nm, Scene scn)
	{
		// Rebuilt from native code (token 0x0600003B, RVA 0x319B298)
		GameObject[] objs = scn.GetRootGameObjects();
		for (int i = 0; i < objs.Length; i++)
		{
			if (objs[i].name == nm)
			{
				return objs[i];
			}
			Transform obj = objs[i].transform.Find(nm);
			if (obj != null)
			{
				return obj.gameObject;
			}
		}
		return null;
	}

	public static Texture2D GetEmptyDirectionTex(ftLightmapsStorage storage)
	{
		// Rebuilt from native code (token 0x0600003C, RVA 0x319D21C)
		return storage.emptyDirectionTex;
	}

	public static void RefreshScene(Scene scene, ftLightmapsStorage storage = null, bool updateNonBaked = false, bool incrementRefcount = false, bool forceManual = true)
	{
		// Rebuilt from native code (token 0x0600003D, RVA 0x319B3D4)
		int sceneCount = SceneManager.sceneCount;
		if (globalMapsAdditional == null)
		{
			globalMapsAdditional = new List<LightmapAdditionalData>();
		}
		List<LightmapData> existingLmaps = new List<LightmapData>();
		List<LightmapAdditionalData> existingLmapsAdditional = new List<LightmapAdditionalData>();
		LightmapData[] existingLmapsArray = LightmapSettings.lightmaps;
		List<LightmapAdditionalData> existingLmapsAdditionalArray = globalMapsAdditional;
		if (storage == null)
		{
			if (!scene.isLoaded)
			{
				return;
			}
			SceneManager.SetActiveScene(scene);
			GameObject go = FindInScene("!ftraceLightmaps", scene);
			if (go == null)
			{
				return;
			}
			storage = go.GetComponent<ftLightmapsStorage>();
			if (storage == null)
			{
				return;
			}
		}
		bool usesLightingDataAsset = storage.rnmMaps0 == null || storage.rnmMaps0.Count < 1 || storage.tripleSH ? !storage.applyViaLightingDataAsset : true;
		bool updateLightmapIndices = usesLightingDataAsset | forceManual;
		if (updateLightmapIndices && (storage.idremap == null || storage.idremap.Length != storage.maps.Count))
		{
			storage.idremap = new int[storage.maps.Count];
		}
		directionalMode = storage.dirMaps.Count != 0 ? 1 : 0;
		SetDirectionalMode();
		if (updateLightmapIndices)
		{
			bool patchedDirection = false;
			if (directionalMode == 1)
			{
				for (int i = 0; i < existingLmapsArray.Length; i++)
				{
					if (existingLmapsArray[i].lightmapDir == null)
					{
						LightmapData lm = existingLmapsArray[i];
						lm.lightmapDir = GetEmptyDirectionTex(storage);
						existingLmapsArray[i] = lm;
						patchedDirection = true;
					}
				}
			}
			bool lmsAreSame = storage.maps.Count == existingLmapsArray.Length;
			if (lmsAreSame)
			{
				for (int i = 0; i < storage.maps.Count; i++)
				{
					if (existingLmapsArray[i].lightmapColor != storage.maps[i])
					{
						lmsAreSame = false;
						break;
					}
					if (storage.rnmMaps0.Count > i && (existingLmapsAdditionalArray.Count <= i || existingLmapsAdditionalArray[i].rnm0 != storage.rnmMaps0[i]))
					{
						lmsAreSame = false;
						break;
					}
				}
			}
			if (lmsAreSame)
			{
				for (int i = 0; i < storage.maps.Count; i++)
				{
					storage.idremap[i] = i;
				}
				if (patchedDirection)
				{
					LightmapSettings.lightmaps = existingLmapsArray;
				}
			}
			else
			{
				if (sceneCount >= 1)
				{
					for (int i = 0; i < existingLmapsArray.Length; i++)
					{
						// Drop empty lightmaps at the start and end only; the ones in between keep their IDs
						if ((existingLmapsArray[i] == null || (existingLmapsArray[i].lightmapColor == null && existingLmapsArray[i].shadowMask == null)) && (i == 0 || i == existingLmapsArray.Length - 1))
						{
							continue;
						}
						existingLmaps.Add(existingLmapsArray[i]);
						if (i < existingLmapsAdditionalArray.Count)
						{
							existingLmapsAdditional.Add(existingLmapsAdditionalArray[i]);
						}
					}
				}
				for (int i = 0; i < storage.maps.Count; i++)
				{
					Texture2D texlm = storage.maps[i];
					Texture2D texmask = null;
					Texture2D texdir = null;
					Texture2D texrnm0 = null;
					Texture2D texrnm1 = null;
					Texture2D texrnm2 = null;
					int mapMode = 0;
					if (i < storage.masks.Count)
					{
						texmask = storage.masks[i];
					}
					if (i < storage.dirMaps.Count)
					{
						texdir = storage.dirMaps[i];
					}
					if (i < storage.rnmMaps0.Count)
					{
						texrnm0 = storage.rnmMaps0[i];
						texrnm1 = storage.rnmMaps1[i];
						texrnm2 = storage.rnmMaps2[i];
						mapMode = storage.mapsMode[i];
					}
					bool found = false;
					int firstEmpty = -1;
					for (int j = 0; j < existingLmaps.Count; j++)
					{
						if (existingLmaps[j].lightmapColor == texlm && existingLmaps[j].shadowMask == texmask)
						{
							storage.idremap[i] = j;
							found = true;
							// The additional maps list is lost on script reload: recover it
							if (texrnm0 != null && (existingLmapsAdditional.Count <= j || existingLmapsAdditional[j].rnm0 == null))
							{
								while (existingLmapsAdditional.Count <= j)
								{
									existingLmapsAdditional.Add(default(LightmapAdditionalData));
								}
								LightmapAdditionalData l = default(LightmapAdditionalData);
								l.rnm0 = texrnm0;
								l.rnm1 = texrnm1;
								l.rnm2 = texrnm2;
								l.mode = mapMode;
								existingLmapsAdditional[j] = l;
							}
							break;
						}
						if (firstEmpty < 0 && existingLmaps[j].lightmapColor == null && existingLmaps[j].shadowMask == null)
						{
							storage.idremap[i] = firstEmpty = j;
						}
					}
					if (found)
					{
						continue;
					}
					LightmapData lm = firstEmpty >= 0 ? existingLmaps[firstEmpty] : new LightmapData();
					lm.lightmapColor = texlm;
					if (i < storage.masks.Count)
					{
						lm.shadowMask = texmask;
					}
					if (i < storage.dirMaps.Count && texdir != null)
					{
						lm.lightmapDir = texdir;
					}
					else if (directionalMode == 1)
					{
						lm.lightmapDir = GetEmptyDirectionTex(storage);
					}
					if (firstEmpty < 0)
					{
						existingLmaps.Add(lm);
					}
					else
					{
						existingLmaps[firstEmpty] = lm;
					}
					if (i < storage.rnmMaps0.Count)
					{
						LightmapAdditionalData l = default(LightmapAdditionalData);
						l.rnm0 = texrnm0;
						l.rnm1 = texrnm1;
						l.rnm2 = texrnm2;
						l.mode = mapMode;
						if (firstEmpty < 0)
						{
							while (existingLmapsAdditional.Count < existingLmaps.Count - 1)
							{
								existingLmapsAdditional.Add(default(LightmapAdditionalData));
							}
							existingLmapsAdditional.Add(l);
						}
						else
						{
							while (existingLmapsAdditional.Count < firstEmpty + 1)
							{
								existingLmapsAdditional.Add(default(LightmapAdditionalData));
							}
							existingLmapsAdditional[firstEmpty] = l;
						}
					}
				}
				LightmapSettings.lightmaps = existingLmaps.ToArray();
				globalMapsAdditional = existingLmapsAdditional;
			}
		}
		if (RenderSettings.ambientMode == AmbientMode.Skybox)
		{
			SphericalHarmonicsL2 probe = RenderSettings.ambientProbe;
			int isEmpty = -1;
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 9; j++)
				{
					// Unset probes are near zero or inf/nan
					if (Mathf.Abs(probe[i, j]) > 1000f || Mathf.Abs(probe[i, j]) < 1e-06f)
					{
						isEmpty = 1;
						break;
					}
					if (probe[i, j] != 0f)
					{
						isEmpty = 0;
						break;
					}
				}
				if (isEmpty >= 0)
				{
					break;
				}
			}
			if (isEmpty != 0)
			{
				if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.WebGPU)
				{
					Debug.LogError("Unity doesn't support DynamicGI.UpdateEnvironment() on WebGPU.");
				}
				else
				{
					DynamicGI.UpdateEnvironment();
				}
			}
		}
		for (int i = 0; i < storage.bakedRenderers.Count; i++)
		{
			Renderer r = storage.bakedRenderers[i];
			if (r == null)
			{
				continue;
			}
			int id = storage.bakedIDs[i];
			Mesh vmesh = null;
			if (i < storage.bakedVertexColorMesh.Count)
			{
				vmesh = storage.bakedVertexColorMesh[i];
			}
			if (vmesh != null)
			{
				MeshRenderer r2 = r as MeshRenderer;
				if (r2 == null)
				{
					Debug.LogError("Unity cannot use additionalVertexStreams on non-MeshRenderer");
					continue;
				}
				r2.additionalVertexStreams = vmesh;
				r2.lightmapIndex = 0xFFFF;
				MaterialPropertyBlock prop = new MaterialPropertyBlock();
				prop.SetFloat("bakeryLightmapMode", 1f);
				r2.SetPropertyBlock(prop);
				continue;
			}
			if (!updateLightmapIndices)
			{
				continue;
			}
			int globalID = id < 0 || id >= storage.idremap.Length ? id : storage.idremap[id];
			r.lightmapIndex = globalID;
			if (!r.isPartOfStaticBatch)
			{
				// Static batches already have the scale/offset baked in
				r.lightmapScaleOffset = id < 0 ? new Vector4(1f, 1f, 0f, 0f) : storage.bakedScaleOffset[i];
			}
			if (r.lightmapIndex >= 0 && globalID < globalMapsAdditional.Count)
			{
				LightmapAdditionalData lmap = globalMapsAdditional[globalID];
				if (lmap.rnm0 != null)
				{
					MaterialPropertyBlock prop = new MaterialPropertyBlock();
					prop.SetTexture("_RNM0", lmap.rnm0);
					prop.SetTexture("_RNM1", lmap.rnm1);
					prop.SetTexture("_RNM2", lmap.rnm2);
					prop.SetFloat("bakeryLightmapMode", lmap.mode);
					r.SetPropertyBlock(prop);
				}
			}
		}
		if (updateLightmapIndices && updateNonBaked)
		{
			for (int i = 0; i < storage.nonBakedRenderers.Count; i++)
			{
				Renderer r = storage.nonBakedRenderers[i];
				if (r == null || r.isPartOfStaticBatch)
				{
					continue;
				}
				r.lightmapIndex = 0xFFFE;
			}
		}
		if (!updateLightmapIndices)
		{
			return;
		}
		for (int i = 0; i < storage.bakedRenderersTerrain.Count; i++)
		{
			Terrain r = storage.bakedRenderersTerrain[i];
			if (r == null)
			{
				continue;
			}
			int id = storage.bakedIDsTerrain[i];
			r.lightmapIndex = id < 0 || id >= storage.idremap.Length ? id : storage.idremap[id];
			r.lightmapScaleOffset = id < 0 ? new Vector4(1f, 1f, 0f, 0f) : storage.bakedScaleOffsetTerrain[i];
			if (r.lightmapIndex >= 0 && r.lightmapIndex < globalMapsAdditional.Count)
			{
				LightmapAdditionalData lmap = globalMapsAdditional[r.lightmapIndex];
				if (lmap.rnm0 != null)
				{
					MaterialPropertyBlock prop = new MaterialPropertyBlock();
					prop.SetTexture("_RNM0", lmap.rnm0);
					prop.SetTexture("_RNM1", lmap.rnm1);
					prop.SetTexture("_RNM2", lmap.rnm2);
					prop.SetFloat("bakeryLightmapMode", lmap.mode);
					r.SetSplatMaterialPropertyBlock(prop);
				}
			}
		}
		for (int i = 0; i < storage.bakedLights.Count; i++)
		{
			if (storage.bakedLights[i] == null)
			{
				continue;
			}
			int channel = storage.bakedLightChannels[i];
			LightBakingOutput output = default(LightBakingOutput);
			output.isBaked = true;
			if (channel < 0)
			{
				output.lightmapBakeType = LightmapBakeType.Baked;
			}
			else
			{
				output.lightmapBakeType = LightmapBakeType.Mixed;
				output.mixedLightingMode = channel > 99 ? MixedLightingMode.Subtractive : MixedLightingMode.Shadowmask;
				output.occlusionMaskChannel = channel > 99 ? channel - 100 : channel;
				output.probeOcclusionLightIndex = storage.bakedLights[i].bakingOutput.probeOcclusionLightIndex;
			}
			storage.bakedLights[i].bakingOutput = output;
		}
		if (!incrementRefcount)
		{
			return;
		}
		if (lightmapRefCount == null)
		{
			lightmapRefCount = new List<int>();
		}
		for (int i = 0; i < storage.idremap.Length; i++)
		{
			int currentID = storage.idremap[i];
			while (lightmapRefCount.Count <= currentID)
			{
				lightmapRefCount.Add(0);
			}
			if (lightmapRefCount[currentID] < 0)
			{
				lightmapRefCount[currentID] = 0;
			}
			lightmapRefCount[currentID]++;
		}
	}

	public static void UnloadScene(ftLightmapsStorage storage)
	{
		// Rebuilt from native code (token 0x0600003E, RVA 0x319D230)
		if (lightmapRefCount == null || storage.idremap == null)
		{
			return;
		}
		LightmapData[] existingLmaps = null;
		List<LightmapAdditionalData> existingLmapsAdditional = null;
		for (int i = 0; i < storage.idremap.Length; i++)
		{
			int currentID = storage.idremap[i];
			// The first lightmap is never unloaded so Unity keeps its lightmap encoding settings
			if (currentID == 0 || lightmapRefCount.Count <= currentID)
			{
				continue;
			}
			lightmapRefCount[currentID]--;
			if (lightmapRefCount[currentID] != 0)
			{
				continue;
			}
			if (existingLmaps == null)
			{
				existingLmaps = LightmapSettings.lightmaps;
			}
			if (existingLmaps.Length > currentID)
			{
				existingLmaps[currentID].lightmapColor = null;
				existingLmaps[currentID].lightmapDir = null;
				existingLmaps[currentID].shadowMask = null;
				if (existingLmapsAdditional == null)
				{
					existingLmapsAdditional = globalMapsAdditional;
				}
				if (existingLmapsAdditional != null && existingLmapsAdditional.Count > currentID)
				{
					existingLmapsAdditional[currentID] = default(LightmapAdditionalData);
				}
			}
		}
		if (existingLmaps != null)
		{
			LightmapSettings.lightmaps = existingLmaps;
		}
	}

	public static void RefreshScene2(Scene scene, ftLightmapsStorage storage, bool forceManual = false)
	{
		// Rebuilt from native code (token 0x0600003F, RVA 0x319D4C0)
		bool flag = default;
		int num = default;
		int num2 = default;
		if (storage.rnmMaps0 == null || storage.rnmMaps0.Count < 1 || storage.tripleSH) {
			flag = !storage.applyViaLightingDataAsset;
		} else {
			flag = true;
		}
		if (flag | forceManual) {
			for (int local = 0; local < storage.bakedRenderers.Count; local++) {
				var renderer = storage.bakedRenderers[local];
				if (!(renderer == null)) {
					var num3 = storage.bakedIDs[local];
					if ((num3 & (1L << 31)) != 0) {
						num = num3;
					} else if (num3 >= storage.idremap.Length) {
						num = num3;
					} else {
						num = storage.idremap[(uint)num3];
					}
					renderer.lightmapIndex = num;
				}
			}
			for (int local2 = 0; local2 < storage.bakedRenderersTerrain.Count; local2++) {
				var terrain = storage.bakedRenderersTerrain[local2];
				if (!(terrain == null)) {
					var num4 = storage.bakedIDsTerrain[local2];
					if ((num4 & (1L << 31)) != 0) {
						num2 = num4;
					} else if (num4 >= storage.idremap.Length) {
						num2 = num4;
					} else {
						num2 = storage.idremap[(uint)num4];
					}
					terrain.lightmapIndex = num2;
				}
			}
		}
		if (!storage.anyVolumes) return;
		if (!storage.compressedVolumes) {
			Shader.DisableKeyword("BAKERY_COMPRESSED_VOLUME");
		} else {
			Shader.EnableKeyword("BAKERY_COMPRESSED_VOLUME");
		}
		if (!storage.multiVolumes) {
			Shader.DisableKeyword("BAKERY_MULTIVOLUME"); return;
		}
		Shader.EnableKeyword("BAKERY_MULTIVOLUME");
	}
}
