using System.Collections.Generic;
using UnityEngine;

public class ftStorageAsset : ScriptableObject
{
	[SerializeField]
	public List<Texture2D> maps;

	[SerializeField]
	public List<Texture2D> masks;

	[SerializeField]
	public List<Texture2D> dirMaps;

	[SerializeField]
	public List<Texture2D> rnmMaps0;

	[SerializeField]
	public List<Texture2D> rnmMaps1;

	[SerializeField]
	public List<Texture2D> rnmMaps2;

	[SerializeField]
	public List<int> mapsMode;

	[SerializeField]
	public List<int> bakedIDs;

	[SerializeField]
	public List<Vector4> bakedScaleOffset;

	[SerializeField]
	public List<Mesh> bakedVertexColorMesh;

	[SerializeField]
	public List<int> bakedLightChannels;

	[SerializeField]
	public List<int> bakedIDsTerrain;

	[SerializeField]
	public List<Vector4> bakedScaleOffsetTerrain;

	[SerializeField]
	public List<string> assetList;

	[SerializeField]
	public List<int> uvOverlapAssetList;

	[SerializeField]
	public int[] idremap;

	public ftStorageAsset()
	{
		// Rebuilt from native code (token 0x06000046, RVA 0x319DE60)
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
	}
}
