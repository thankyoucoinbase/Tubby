using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class ftLightmapsStorage : MonoBehaviour
{
	public const bool externalStorage = false;

	public List<Renderer> bakedRenderers;

	public List<Renderer> nonBakedRenderers;

	public List<Light> bakedLights;

	public List<Terrain> bakedRenderersTerrain;

	public List<Texture2D> maps;

	public List<Texture2D> masks;

	public List<Texture2D> dirMaps;

	public List<Texture2D> rnmMaps0;

	public List<Texture2D> rnmMaps1;

	public List<Texture2D> rnmMaps2;

	public List<int> mapsMode;

	public List<int> bakedIDs;

	public List<Vector4> bakedScaleOffset;

	public List<Mesh> bakedVertexColorMesh;

	public List<int> bakedLightChannels;

	public List<int> bakedIDsTerrain;

	public List<Vector4> bakedScaleOffsetTerrain;

	public List<string> assetList;

	public List<int> uvOverlapAssetList;

	public int[] idremap;

	public bool usesRealtimeGI;

	public Texture2D emptyDirectionTex;

	public bool anyVolumes;

	public bool compressedVolumes;

	public bool multiVolumes;

	public bool tripleSH;

	public bool applyViaLightingDataAsset;

	public bool refreshOnAwakeAndStart;

	public void Awake()
	{
		// Rebuilt from native code (token 0x06000041, RVA 0x319D78C)
		if (!refreshOnAwakeAndStart) return;
		ftLightmaps.RefreshScene(this.gameObject.scene, this, false, true, false);
	}

	public void Start()
	{
		// Rebuilt from native code (token 0x06000042, RVA 0x319D828)
		if (!refreshOnAwakeAndStart) return;
		ftLightmaps.RefreshScene(this.gameObject.scene, this, false, false, false);
		ftLightmaps.RefreshScene2(this.gameObject.scene, this, false);
	}

	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x06000043, RVA 0x319D8E8)
		ftLightmaps.UnloadScene(this);
	}

	public ftLightmapsStorage()
	{
		// Rebuilt from native code (token 0x06000044, RVA 0x319D93C)
		bakedRenderers = new List<Renderer>();
		nonBakedRenderers = new List<Renderer>();
		bakedLights = new List<Light>();
		bakedRenderersTerrain = new List<Terrain>();
		maps = new List<Texture2D>();
		masks = new List<Texture2D>();
		dirMaps = new List<Texture2D>();
		rnmMaps0 = new List<Texture2D>();
		rnmMaps1 = new List<Texture2D>();
		rnmMaps2 = new List<Texture2D>();
		mapsMode = new List<int>();
		bakedIDs = new List<int>();
		bakedScaleOffset = new List<Vector4>();
		bakedVertexColorMesh = new List<UnityEngine.Mesh>();
		bakedLightChannels = new List<int>();
		bakedIDsTerrain = new List<int>();
		bakedScaleOffsetTerrain = new List<Vector4>();
		assetList = new List<string>();
		uvOverlapAssetList = new List<int>();
		refreshOnAwakeAndStart = true;
	}
}
