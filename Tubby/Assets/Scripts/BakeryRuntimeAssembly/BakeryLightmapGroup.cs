using UnityEngine;

[CreateAssetMenu(menuName = "Bakery lightmap group")]
public class BakeryLightmapGroup : ScriptableObject
{
	public enum ftLMGroupMode
	{
		OriginalUV = 0,
		PackAtlas = 1,
		Vertex = 2
	}

	public enum RenderMode
	{
		FullLighting = 0,
		Indirect = 1,
		Shadowmask = 2,
		Subtractive = 3,
		AmbientOcclusionOnly = 4,
		Auto = 1000
	}

	public enum RenderDirMode
	{
		None = 0,
		BakedNormalMaps = 1,
		DominantDirection = 2,
		RNM = 3,
		SH = 4,
		ProbeSH = 5,
		MonoSH = 6,
		ProbeSHL2 = 7,
		Auto = 1000
	}

	public enum AtlasPacker
	{
		Default = 0,
		xatlas = 1,
		Auto = 1000
	}

	public enum HoleFilling
	{
		Auto = 0,
		Yes = 1,
		No = 2
	}

	[SerializeField]
	[Range(1f, 8192f)]
	public int resolution;

	[SerializeField]
	public int bitmask;

	[SerializeField]
	public int id;

	public int sortingID;

	[SerializeField]
	public bool isImplicit;

	[SerializeField]
	public float area;

	[SerializeField]
	public int totalVertexCount;

	[SerializeField]
	public int vertexCounter;

	[SerializeField]
	public int sceneLodLevel;

	[SerializeField]
	public bool autoResolution;

	[SerializeField]
	public string sceneName;

	[SerializeField]
	public int tag;

	[SerializeField]
	public bool containsTerrains;

	[SerializeField]
	public bool probes;

	[SerializeField]
	public ftLMGroupMode mode;

	[SerializeField]
	public RenderMode renderMode;

	[SerializeField]
	public RenderDirMode renderDirMode;

	[SerializeField]
	public AtlasPacker atlasPacker;

	[SerializeField]
	public HoleFilling holeFilling;

	[SerializeField]
	public int vertexSamplingDensity;

	[SerializeField]
	public bool computeSSS;

	[SerializeField]
	public int sssSamples;

	[SerializeField]
	public float sssDensity;

	[SerializeField]
	public Color sssColor;

	[SerializeField]
	public float sssScale;

	[SerializeField]
	public float fakeShadowBias;

	[SerializeField]
	public bool transparentSelfShadow;

	[SerializeField]
	public bool flipNormal;

	[SerializeField]
	public string parentName;

	[SerializeField]
	public string overridePath;

	[SerializeField]
	public bool fixPos3D;

	[SerializeField]
	public bool disableFixPos;

	[SerializeField]
	public Vector3 voxelSize;

	public int passedFilter;

	public BakeryLightmapGroupPlain GetPlainStruct()
	{
		// Rebuilt from native code (token 0x06000006, RVA 0x3198258)
		BakeryLightmapGroupPlain str;
		str.name = name;
		str.id = id;
		str.resolution = resolution;
		str.vertexBake = mode == ftLMGroupMode.Vertex;
		str.isImplicit = isImplicit;
		str.renderMode = (int)renderMode;
		str.renderDirMode = (int)renderDirMode;
		str.atlasPacker = (int)atlasPacker;
		str.holeFilling = (int)holeFilling;
		str.computeSSS = computeSSS;
		str.sssSamples = sssSamples;
		str.sssDensity = sssDensity;
		str.sssR = sssColor.r * sssScale;
		str.sssG = sssColor.g * sssScale;
		str.sssB = sssColor.b * sssScale;
		str.containsTerrains = containsTerrains;
		str.probes = probes;
		str.fakeShadowBias = fakeShadowBias;
		str.transparentSelfShadow = transparentSelfShadow;
		str.flipNormal = flipNormal;
		str.parentName = parentName;
		str.sceneLodLevel = sceneLodLevel;
		str.autoResolution = autoResolution;
		str.vertexSamplingDensity = vertexSamplingDensity;
		return str;
	}

	public BakeryLightmapGroup()
	{
		// Rebuilt from native code (token 0x06000007, RVA 0x319835C)
		overridePath = "";
		resolution = 0x200; bitmask = 1; id = -1; sortingID = -1;
		sceneLodLevel = -1;
		sssDensity = 10f; sssColor.r = 1f; sssColor.g = 1f; sssColor.b = 1f;
		tag = -1;
		mode = BakeryLightmapGroup.ftLMGroupMode.PackAtlas; renderMode = BakeryLightmapGroup.RenderMode.Auto; renderDirMode = BakeryLightmapGroup.RenderDirMode.Auto; atlasPacker = BakeryLightmapGroup.AtlasPacker.Auto;
		sssSamples = 16;
		sssColor.a = 1f; sssScale = 1f;
		voxelSize = Vector3.one;
	}
}
