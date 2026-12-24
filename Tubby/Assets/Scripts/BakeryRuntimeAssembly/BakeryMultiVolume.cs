using System.Runtime.InteropServices;
using UnityEngine;

[ExecuteInEditMode]
public class BakeryMultiVolume : MonoBehaviour
{
	private struct CachedTransform
	{
		public Vector4 wminmax;

		public Vector3 min;

		public Vector3 invSize;

		public Vector3 max;

		public Vector2 ry;
	}

	[StructLayout((LayoutKind)2)]
	private struct FloatInt
	{
		[FieldOffset(0)]
		public float f;

		[FieldOffset(0)]
		public int i;
	}

	public bool dynamicUpdate;

	public int maxActiveVolumes;

	[Space(10f)]
	public Texture3D bakedTexture0;

	public Texture3D bakedTexture1;

	public Texture3D bakedTexture2;

	public Texture3D bakedTexture3;

	public Texture3D bakedMask;

	public BakeryVolume[] volumes;

	private Transform[] volumesT;

	public Vector3[] boundsMin;

	public Vector3[] boundsMax;

	private float gridMinX;

	private float gridMinY;

	private float gridMinZ;

	private float gridMaxX;

	private float gridMaxY;

	private float gridMaxZ;

	private int[] implicitGridX;

	private int[] implicitGridZ;

	private Vector4[] implicitGridXv;

	private Vector4[] implicitGridZv;

	private Vector4[] uvwBounds;

	private Vector4[] bounds;

	private int numVolumes;

	private int[] isVolumeUpToDate;

	private int pMultiVolume0;

	private int pMultiVolume1;

	private int pMultiVolume2;

	private int pMultiVolume3;

	private int pMultiVolumeMask;

	private int pMultiVolumeCount;

	private int pMultiVolumeBounds;

	private int pMultiVolumeUVWBounds;

	private int pMultiVolumeGridBounds;

	private int pMultiVolumeGridX;

	private int pMultiVolumeGridZ;

	private bool init;

	private const int maxGridDimension = 16;

	private const int gridWidth = 16;

	private const int gridHeight = 16;

	private CachedTransform[] cached;

	private CachedTransform vdata;

	private FloatInt[] fi;

	public void OnEnable()
	{
		// Rebuilt from native code (token 0x0600000A, RVA 0x3198454)
		SetGlobalParams();
	}

	public int GetVolumeIndex(BakeryVolume vol)
	{
		// Rebuilt from native code (token 0x0600000B, RVA 0x31990D4)
		return System.Array.IndexOf<BakeryVolume>(volumes, vol);
	}

	public void MarkVolumeDirty(int volumeIndex)
	{
		// Rebuilt from native code (token 0x0600000C, RVA 0x319912C)
		isVolumeUpToDate[(int)(volumeIndex >> 5)] = isVolumeUpToDate[(int)(volumeIndex >> 5)] & ~(1 << volumeIndex);
	}

	public void RefreshFull()
	{
		// Rebuilt from native code (token 0x0600000D, RVA 0x3199170)
		init = false;
	}

	public void SetGlobalParams()
	{
		// Rebuilt from native code (token 0x0600000E, RVA 0x3198458)
		if (volumes == null)
		{
			return;
		}
		if (init && cached == null)
		{
			init = false;
		}
		if (!init)
		{
			pMultiVolume0 = Shader.PropertyToID("_MultiVolume0");
			pMultiVolume1 = Shader.PropertyToID("_MultiVolume1");
			pMultiVolume2 = Shader.PropertyToID("_MultiVolume2");
			pMultiVolume3 = Shader.PropertyToID("_MultiVolume3");
			pMultiVolumeMask = Shader.PropertyToID("_MultiVolumeMask");
			pMultiVolumeCount = Shader.PropertyToID("_MultiVolumeCount");
			pMultiVolumeBounds = Shader.PropertyToID("_MultiVolumeBounds");
			pMultiVolumeUVWBounds = Shader.PropertyToID("_MultiVolumeUVWBounds");
			pMultiVolumeGridBounds = Shader.PropertyToID("_MultiVolumeGridBounds");
			pMultiVolumeGridX = Shader.PropertyToID("_MultiVolumeGridX");
			pMultiVolumeGridZ = Shader.PropertyToID("_MultiVolumeGridZ");
			bounds = new Vector4[maxActiveVolumes * 2];
			isVolumeUpToDate = new int[maxActiveVolumes / 32 + 1];
			uvwBounds = new Vector4[maxActiveVolumes * 2];
			numVolumes = volumes.Length;
			volumesT = new Transform[volumes.Length];
			for (int i = 0; i < numVolumes; i++)
			{
				Vector3 min = boundsMin[i];
				Vector3 max = boundsMax[i];
				uvwBounds[i * 2] = new Vector4(min.x, min.y, min.z, 1f);
				uvwBounds[i * 2 + 1] = new Vector4(max.x - min.x, max.y - min.y, max.z - min.z, 1f);
				volumesT[i] = volumes[i].transform;
			}
			cached = new CachedTransform[numVolumes];
			vdata = default(CachedTransform);
			implicitGridX = new int[gridWidth];
			implicitGridZ = new int[gridHeight];
			implicitGridXv = new Vector4[gridWidth / 4];
			implicitGridZv = new Vector4[gridHeight / 4];
			fi = new FloatInt[4];
			init = true;
		}
		gridMinX = float.MaxValue;
		gridMinZ = float.MaxValue;
		gridMaxX = float.MinValue;
		gridMaxZ = float.MinValue;
		for (int i = 0; i < numVolumes; i++)
		{
			if ((isVolumeUpToDate[i >> 5] & (1 << i)) == 0)
			{
				BakeryVolume vol = volumes[i];
				vdata.min = vol.GetMin();
				vdata.invSize = vol.GetInvSize();
				vdata.max = vol.GetMax();
				vdata.ry = vol.GetRotationY();
				vdata.wminmax = vol.GetWorldXZMinMax();
				cached[i] = vdata;
				isVolumeUpToDate[i >> 5] |= 1 << i;
			}
			else
			{
				vdata = cached[i];
			}
			if (vdata.wminmax.x < gridMinX)
			{
				gridMinX = vdata.wminmax.x;
			}
			if (vdata.wminmax.y < gridMinZ)
			{
				gridMinZ = vdata.wminmax.y;
			}
			if (vdata.wminmax.z > gridMaxX)
			{
				gridMaxX = vdata.wminmax.z;
			}
			if (vdata.wminmax.w > gridMaxZ)
			{
				gridMaxZ = vdata.wminmax.w;
			}
			bounds[i * 2] = new Vector4(-vdata.min.x, -vdata.min.y, -vdata.min.z, vdata.ry.x);
			bounds[i * 2 + 1] = new Vector4(vdata.invSize.x, vdata.invSize.y, vdata.invSize.z, vdata.ry.y);
		}
		for (int i = 0; i < gridWidth; i++)
		{
			implicitGridX[i] = 0;
		}
		for (int i = 0; i < gridHeight; i++)
		{
			implicitGridZ[i] = 0;
		}
		float scaleX = gridWidth / (gridMaxX - gridMinX);
		float scaleZ = gridHeight / (gridMaxZ - gridMinZ);
		for (int i = 0; i < numVolumes; i++)
		{
			vdata = cached[i];
			int minX = Mathf.Min((int)((vdata.wminmax.x - gridMinX) * scaleX), gridWidth - 1);
			int maxX = Mathf.Min((int)((vdata.wminmax.z - gridMinX) * scaleX), gridWidth - 1);
			int minZ = Mathf.Min((int)(scaleZ * (vdata.wminmax.y - gridMinZ)), gridHeight - 1);
			int maxZ = Mathf.Min((int)(scaleZ * (vdata.wminmax.w - gridMinZ)), gridHeight - 1);
			for (int x = minX; x <= maxX; x++)
			{
				implicitGridX[x] |= 1 << i;
			}
			for (int z = minZ; z <= maxZ; z++)
			{
				implicitGridZ[z] |= 1 << i;
			}
		}
		// Each Vector4 carries four int bitmasks reinterpreted as floats
		for (int i = 0; i < gridWidth / 4; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				fi[j].i = implicitGridX[i * 4 + j];
			}
			implicitGridXv[i] = new Vector4(fi[0].f, fi[1].f, fi[2].f, fi[3].f);
		}
		for (int i = 0; i < gridHeight / 4; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				fi[j].i = implicitGridZ[i * 4 + j];
			}
			implicitGridZv[i] = new Vector4(fi[0].f, fi[1].f, fi[2].f, fi[3].f);
		}
		Shader.SetGlobalTexture(pMultiVolume0, bakedTexture0);
		Shader.SetGlobalTexture(pMultiVolume1, bakedTexture1);
		Shader.SetGlobalTexture(pMultiVolume2, bakedTexture2);
		if (bakedTexture3 != null)
		{
			Shader.SetGlobalTexture(pMultiVolume3, bakedTexture3);
		}
		if (bakedMask != null)
		{
			Shader.SetGlobalTexture(pMultiVolumeMask, bakedMask);
		}
		Shader.SetGlobalFloat(pMultiVolumeCount, numVolumes);
		Shader.SetGlobalVectorArray(pMultiVolumeBounds, bounds);
		Shader.SetGlobalVectorArray(pMultiVolumeUVWBounds, uvwBounds);
		float invX = 1f / (gridMaxX - gridMinX);
		float invZ = 1f / (gridMaxZ - gridMinZ);
		Shader.SetGlobalVector(pMultiVolumeGridBounds, new Vector4(invX, invZ, -gridMinX * invX, -gridMinZ * invZ));
		Shader.SetGlobalVectorArray(pMultiVolumeGridX, implicitGridXv);
		Shader.SetGlobalVectorArray(pMultiVolumeGridZ, implicitGridZv);
	}

	private void Update()
	{
		// Rebuilt from native code (token 0x0600000F, RVA 0x31994A0)
		if (!dynamicUpdate)
		{
			return;
		}
		bool changed = false;
		for (int i = 0; i < numVolumes; i++)
		{
			if (volumesT[i].hasChanged)
			{
				volumes[i].bounds.center = volumesT[i].position;
				MarkVolumeDirty(i);
				changed = true;
			}
		}
		if (changed)
		{
			SetGlobalParams();
		}
	}

	private void OnDrawGizmosSelected()
	{
		// Rebuilt from native code (token 0x06000010, RVA 0x3199630)
		Gizmos.color = new Color(1f, 1f, 1f, 1f);
		Gizmos.DrawWireCube(new Vector3((gridMinX + gridMaxX) * 0.5f, (gridMinY + gridMaxY) * 0.5f, (gridMinZ + gridMaxZ) * 0.5f), new Vector3(gridMaxX - gridMinX, gridMaxY - gridMinY, gridMaxZ - gridMinZ));
	}

	public BakeryMultiVolume()
	{
		// Rebuilt from native code (token 0x06000011, RVA 0x3199690)
		maxActiveVolumes = 64;
		gridMinY = -10f;
		gridMaxY = 10f;
	}
}
