using UnityEngine;

[HelpURL("https://geom.io/bakery/wiki/index.php?title=Manual#Bakery_Direct_Light")]
[ExecuteInEditMode]
[DisallowMultipleComponent]
public class BakeryDirectLight : MonoBehaviour
{
	public Color color;

	public float intensity;

	public float shadowSpread;

	public int samples;

	public int bitmask;

	public bool bakeToIndirect;

	public bool shadowmask;

	public bool shadowmaskDenoise;

	public float indirectIntensity;

	public Texture2D cloudShadow;

	public float cloudShadowTilingX;

	public float cloudShadowTilingY;

	public float cloudShadowOffsetX;

	public float cloudShadowOffsetY;

	public bool supersample;

	public int UID;

	public static int lightsChanged;

	private static GameObject objShownError;

	public BakeryDirectLight()
	{
		// Rebuilt from native code (token 0x06000002, RVA 0x31980E8)
		intensity = 1f; shadowSpread = 0.01f; samples = 16; bitmask = 1;
		color = new Color(1f, 1f, 1f, 1f);
		indirectIntensity = 1f;
		cloudShadowTilingX = 0.01f; cloudShadowTilingY = 0.01f;
	}
}
