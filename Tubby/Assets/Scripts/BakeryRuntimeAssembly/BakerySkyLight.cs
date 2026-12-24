using UnityEngine;

[HelpURL("https://geom.io/bakery/wiki/index.php?title=Manual#Bakery_Sky_Light")]
[ExecuteInEditMode]
[DisallowMultipleComponent]
public class BakerySkyLight : MonoBehaviour
{
	public string texName;

	public Color color;

	public float intensity;

	public int samples;

	public bool hemispherical;

	public int bitmask;

	public bool bakeToIndirect;

	public float indirectIntensity;

	public bool tangentSH;

	public bool correctRotation;

	public Cubemap cubemap;

	public int UID;

	public static int lightsChanged;

	private static GameObject objShownError;

	public BakerySkyLight()
	{
		// Rebuilt from native code (token 0x0600001A, RVA 0x3199904)
		texName = "sky.dds";
		bitmask = 1;
		intensity = 1f; samples = 32;
		bakeToIndirect = true;
		color = new Color(1f, 1f, 1f, 1f);
		indirectIntensity = 1f;
	}
}
