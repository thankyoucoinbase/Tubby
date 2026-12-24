using UnityEngine;

[HelpURL("https://geom.io/bakery/wiki/index.php?title=Manual#Bakery_Volume")]
[ExecuteInEditMode]
public class BakeryVolume : MonoBehaviour
{
	public enum Encoding
	{
		Half4 = 0,
		RGBA8 = 1,
		RGBA8Mono = 2
	}

	public enum ShadowmaskEncoding
	{
		RGBA8 = 0,
		A8 = 1
	}

	public bool enableBaking;

	public Bounds bounds;

	public bool adaptiveRes;

	public float voxelsPerUnit;

	public int resolutionX;

	public int resolutionY;

	public int resolutionZ;

	public Encoding encoding;

	public ShadowmaskEncoding shadowmaskEncoding;

	public bool firstLightIsAlwaysAlpha;

	public bool denoise;

	public bool isGlobal;

	public Texture3D bakedTexture0;

	public Texture3D bakedTexture1;

	public Texture3D bakedTexture2;

	public Texture3D bakedTexture3;

	public Texture3D bakedMask;

	public bool supportRotationAfterBake;

	public bool rotateAroundY;

	public bool _rotateAroundXYZ;

	public int multiVolumePriority;

	public static BakeryVolume globalVolume;

	public static bool showAll;

	private Transform tform;

	public Vector3 GetMin()
	{
		// Rebuilt from native code (token 0x0600001B, RVA 0x3199178)
		float num;
		float num2;
		float num3;
		if (!rotateAroundY) {
			num = bounds.center.x - bounds.extents.x;
			num2 = bounds.center.y - bounds.extents.y;
			num3 = bounds.center.z - bounds.extents.z;
		} else {
			var rotationY = GetRotationY();
			num = bounds.center.x + (rotationY.y * (bounds.center.x - bounds.extents.x - bounds.center.x) + rotationY.x * (bounds.center.z - bounds.extents.z - bounds.center.z));
			num2 = bounds.center.y + (bounds.center.y - bounds.extents.y - bounds.center.y);
			num3 = bounds.center.z + (rotationY.y * (bounds.center.z - bounds.extents.z - bounds.center.z) - rotationY.x * (bounds.center.x - bounds.extents.x - bounds.center.x));
		}
		return new Vector3(num, num2, num3);
	}

	public Vector3 GetMax()
	{
		// Rebuilt from native code (token 0x0600001C, RVA 0x3199224)
		float num;
		float num2;
		float num3;
		if (!rotateAroundY) {
			num = bounds.center.x + bounds.extents.x;
			num2 = bounds.center.y + bounds.extents.y;
			num3 = bounds.center.z + bounds.extents.z;
		} else {
			var rotationY = GetRotationY();
			num = bounds.center.x + (rotationY.y * (bounds.center.x + bounds.extents.x - bounds.center.x) + rotationY.x * (bounds.center.z + bounds.extents.z - bounds.center.z));
			num2 = bounds.center.y + (bounds.center.y + bounds.extents.y - bounds.center.y);
			num3 = bounds.center.z + (rotationY.y * (bounds.center.z + bounds.extents.z - bounds.center.z) - rotationY.x * (bounds.center.x + bounds.extents.x - bounds.center.x));
		}
		return new Vector3(num, num2, num3);
	}

	private Vector3 TransformPoint(Vector3 p, Vector3 center, Vector2 sc)
	{
		// Rebuilt from native code (token 0x0600001D, RVA 0x3199984)
		return new Vector3(center.x + ((p.x - center.x) * sc.y + (p.z - center.z) * sc.x), center.y + (p.y - center.y), center.z + ((p.z - center.z) * sc.y - sc.x * (p.x - center.x)));
	}

	public Vector4 GetWorldXZMinMax()
	{
		// Rebuilt from native code (token 0x0600001E, RVA 0x319937C)
		float num;
		float num2;
		float num3;
		float num4;
		if (!rotateAroundY) {
			num = bounds.center.x - bounds.extents.x;
			num2 = bounds.center.z - bounds.extents.z;
			num3 = bounds.center.x + bounds.extents.x;
			num4 = bounds.center.z + bounds.extents.z;
		} else {
			var rotationY = GetRotationY();
			var local = bounds.center.z + (rotationY.y * (bounds.center.z - bounds.extents.z - bounds.center.z) - rotationY.x * (bounds.center.x - bounds.extents.x - bounds.center.x));
			var local2 = bounds.center.z + (rotationY.y * (bounds.center.z - bounds.extents.z - bounds.center.z) - rotationY.x * (bounds.center.x + bounds.extents.x - bounds.center.x));
			var local3 = bounds.center.x + (rotationY.y * (bounds.center.x - bounds.extents.x - bounds.center.x) + rotationY.x * (bounds.center.z - bounds.extents.z - bounds.center.z));
			var local4 = bounds.center.x + (rotationY.y * (bounds.center.x + bounds.extents.x - bounds.center.x) + rotationY.x * (bounds.center.z - bounds.extents.z - bounds.center.z));
			var local5 = bounds.center.x + (rotationY.y * (bounds.center.x + bounds.extents.x - bounds.center.x) + rotationY.x * (bounds.center.z + bounds.extents.z - bounds.center.z));
			var local6 = bounds.center.x + (rotationY.y * (bounds.center.x - bounds.extents.x - bounds.center.x) + rotationY.x * (bounds.center.z + bounds.extents.z - bounds.center.z));
			var local7 = bounds.center.z + (rotationY.y * (bounds.center.z + bounds.extents.z - bounds.center.z) - rotationY.x * (bounds.center.x + bounds.extents.x - bounds.center.x));
			var local8 = bounds.center.z + (rotationY.y * (bounds.center.z + bounds.extents.z - bounds.center.z) - rotationY.x * (bounds.center.x - bounds.extents.x - bounds.center.x));
			num = (((local3 < local4 ? local3 : local4) < local5 ? (local3 < local4 ? local3 : local4) : local5) < local6 ? ((local3 < local4 ? local3 : local4) < local5 ? (local3 < local4 ? local3 : local4) : local5) : local6);
			num2 = (((local < local2 ? local : local2) < local7 ? (local < local2 ? local : local2) : local7) < local8 ? ((local < local2 ? local : local2) < local7 ? (local < local2 ? local : local2) : local7) : local8);
			num3 = (((local3 > local4 ? local3 : local4) > local5 ? (local3 > local4 ? local3 : local4) : local5) > local6 ? ((local3 > local4 ? local3 : local4) > local5 ? (local3 > local4 ? local3 : local4) : local5) : local6);
			num4 = (((local > local2 ? local : local2) > local7 ? (local > local2 ? local : local2) : local7) > local8 ? ((local > local2 ? local : local2) > local7 ? (local > local2 ? local : local2) : local7) : local8);
		}
		return new Vector4(num, num2, num3, num4);
	}

	public Vector3 GetMaxXMinZ()
	{
		// Rebuilt from native code (token 0x0600001F, RVA 0x31999B8)
		float num;
		float num2;
		float num3;
		if (!rotateAroundY) {
			num = bounds.center.x + bounds.extents.x;
			num2 = bounds.center.y + bounds.extents.y;
			num3 = bounds.center.z + bounds.extents.z;
		} else {
			var rotationY = GetRotationY();
			num = bounds.center.x + (rotationY.y * (bounds.center.x + bounds.extents.x - bounds.center.x) + rotationY.x * (bounds.center.z - bounds.extents.z - bounds.center.z));
			num2 = bounds.center.y + (0 - bounds.center.y);
			num3 = bounds.center.z + (rotationY.y * (bounds.center.z - bounds.extents.z - bounds.center.z) - rotationY.x * (bounds.center.x + bounds.extents.x - bounds.center.x));
		}
		return new Vector3(num, num2, num3);
	}

	public Vector3 GetInvSize()
	{
		// Rebuilt from native code (token 0x06000020, RVA 0x31991FC)
		return new Vector3(1f / (bounds.extents.x + bounds.extents.x), 1f / (bounds.extents.y + bounds.extents.y), 1f / (bounds.extents.z + bounds.extents.z));
	}

	public Matrix4x4 GetMatrix()
	{
		// Rebuilt from native code (token 0x06000021, RVA 0x3199A3C)
		if (tform == null)
		{
			tform = transform;
		}
		return Matrix4x4.TRS(tform.position, tform.rotation, Vector3.one).inverse;
	}

	public Vector2 GetRotationY()
	{
		// Rebuilt from native code (token 0x06000022, RVA 0x31992A8)
		float num;
		float num2;
		float num3;
		if (!rotateAroundY) {
			num = 0;
			num2 = 1f;
		} else {
			if (tform == null) {
				tform = this.transform;
			}
			var num4 = tform.eulerAngles.y * 0.017453292f;
			var sinResult = Mathf.Sin(num4);
			num3 = Mathf.Cos(num4);
			num = sinResult;
			num2 = num3;
		}
		return new Vector2(num, num2);
	}

	public void SetGlobalParams()
	{
		// Rebuilt from native code (token 0x06000023, RVA 0x3199BDC)
		Shader.SetGlobalTexture("_Volume0", bakedTexture0);
		Shader.SetGlobalTexture("_Volume1", bakedTexture1);
		Shader.SetGlobalTexture("_Volume2", bakedTexture2);
		if (bakedTexture3 != null) {
			Shader.SetGlobalTexture("_Volume3", bakedTexture3);
		}
		Shader.SetGlobalTexture("_VolumeMask", bakedMask);
		var min = GetMin();
		Shader.SetGlobalVector("_GlobalVolumeMin", new Vector4(min.x, min.y, min.z, 0));
		Shader.SetGlobalVector("_GlobalVolumeInvSize", new Vector4(1f / (bounds.extents.x + bounds.extents.x), 1f / (bounds.extents.y + bounds.extents.y), 1f / (bounds.extents.z + bounds.extents.z), 0));
		if (supportRotationAfterBake) {
			Shader.SetGlobalMatrix("_GlobalVolumeMatrix", GetMatrix());
		}
		if (rotateAroundY) {
			var rotationY = GetRotationY();
			Shader.SetGlobalVector("_GlobalVolumeRY", new Vector4(rotationY.x, rotationY.y, 0, 0));
		}
		if (bakedTexture0 == null) return;
		Shader.SetGlobalVector("_GlobalVolumeVoxelSize", new Vector4(1f / (float)bakedTexture0.width, 1f / (float)bakedTexture0.height, 1f / (float)bakedTexture0.depth, 0));
	}

	public void UpdateBounds()
	{
		// Rebuilt from native code (token 0x06000024, RVA 0x3199EA8)
		var position = this.transform.position;
		var x = bounds.extents.x;
		var y = bounds.extents.y;
		{ var __copy3_2 = bounds.center; __copy3_2.x = position.x; bounds.center = __copy3_2; } { var __copy3_32 = bounds.center; __copy3_32.y = position.y; bounds.center = __copy3_32; }
		var local = bounds.extents.z + bounds.extents.z;
		{ var __copy5_2 = bounds.center; __copy5_2.z = position.z; bounds.center = __copy5_2; }
		{ var __copy6_2 = bounds.extents; __copy6_2.x = (x + x) * 0.5f; bounds.extents = __copy6_2; } { var __copy6_39 = bounds.extents; __copy6_39.y = (y + y) * 0.5f; bounds.extents = __copy6_39; }
		{ var __copy7_2 = bounds.extents; __copy7_2.z = local * 0.5f; bounds.extents = __copy7_2; }
	}

	public void OnEnable()
	{
		// Rebuilt from native code (token 0x06000025, RVA 0x3199F00)
		if (!isGlobal) return;
		BakeryVolume.globalVolume = this;
		SetGlobalParams();
	}

	private void OnDrawGizmos()
	{
		// Rebuilt from native code (token 0x06000026, RVA 0x3199F74)
		if (!BakeryVolume.showAll) return;
		Gizmos.color = new Color(1f, 1f, 1f, 0.35f);
		var transform = this.transform;
		if (rotateAroundY) {
			var quaternion = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
			var vector3 = quaternion * -transform.position;
			var position = transform.position;
			Gizmos.matrix = Matrix4x4.TRS(new Vector3(vector3.x + position.x, vector3.y + position.y, vector3.z + position.z), quaternion, Vector3.one);
		}
		Gizmos.DrawWireCube(transform.position, new Vector3(bounds.extents.x + bounds.extents.x, bounds.extents.y + bounds.extents.y, bounds.extents.z + bounds.extents.z));
	}

	public BakeryVolume()
	{
		// Rebuilt from native code (token 0x06000027, RVA 0x319A168)
		enableBaking = true;
		var z = Vector3.one.z;
		var x = Vector3.one.x;
		var y = Vector3.one.y;
		var z_2 = Vector3.zero.z;
		{ var __copy5_2 = bounds.center; __copy5_2.x = Vector3.zero.x; bounds.center = __copy5_2; } { var __copy5_48 = bounds.center; __copy5_48.y = Vector3.zero.y; bounds.center = __copy5_48; }
		adaptiveRes = true;
		voxelsPerUnit = 0.5f;
		{ var __copy8_2 = bounds.center; __copy8_2.z = z_2; bounds.center = __copy8_2; }
		resolutionZ = 16;
		{ var __copy10_2 = bounds.extents; __copy10_2.z = z * 0.5f; bounds.extents = __copy10_2; }
		{ var __copy11_2 = bounds.extents; __copy11_2.x = x * 0.5f; bounds.extents = __copy11_2; } { var __copy11_33 = bounds.extents; __copy11_33.y = y * 0.5f; bounds.extents = __copy11_33; }
		resolutionX = 16; resolutionY = 16;
	}
}
