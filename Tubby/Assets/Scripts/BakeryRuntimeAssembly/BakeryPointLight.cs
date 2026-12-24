using UnityEngine;

[HelpURL("https://geom.io/bakery/wiki/index.php?title=Manual#Bakery_Point_Light")]
[ExecuteInEditMode]
[DisallowMultipleComponent]
public class BakeryPointLight : MonoBehaviour
{
	public enum ftLightProjectionMode
	{
		Omni = 0,
		Cookie = 1,
		Cubemap = 2,
		IES = 3,
		Cone = 4
	}

	public enum Direction
	{
		NegativeY = 0,
		PositiveZ = 1
	}

	public int UID;

	public Color color;

	public float intensity;

	public float shadowSpread;

	public float cutoff;

	public bool realisticFalloff;

	public bool legacySampling;

	public int samples;

	public ftLightProjectionMode projMode;

	public Texture2D cookie;

	public float angle;

	public float innerAngle;

	public Cubemap cubemap;

	public Object iesFile;

	public int bitmask;

	public bool bakeToIndirect;

	public bool shadowmask;

	public bool shadowmaskFalloff;

	public float indirectIntensity;

	public float falloffMinRadius;

	public int shadowmaskGroupID;

	public bool correctCookieDistortion;

	public Direction directionMode;

	public int maskChannel;

	private const float GIZMO_MAXSIZE = 0.1f;

	private const float GIZMO_SCALE = 0.01f;

	public static int lightsChanged;

	private static GameObject objShownError;

	public BakeryPointLight()
	{
		// Rebuilt from native code (token 0x06000015, RVA 0x31996D0)
		cutoff = 10f;
		intensity = 1f; shadowSpread = 0.05f;
		samples = 8;
		angle = 30f;
		color = new Color(1f, 1f, 1f, 1f);
		legacySampling = true;
		bitmask = 1;
		indirectIntensity = 1f; falloffMinRadius = 1f;
	}
}
