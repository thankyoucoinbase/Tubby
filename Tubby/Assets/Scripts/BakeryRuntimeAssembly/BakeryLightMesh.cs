using UnityEngine;

[HelpURL("https://geom.io/bakery/wiki/index.php?title=Manual#Bakery_Light_Mesh")]
[ExecuteInEditMode]
[DisallowMultipleComponent]
public class BakeryLightMesh : MonoBehaviour
{
	public int UID;

	public Color color;

	public float intensity;

	public Texture2D texture;

	public float cutoff;

	public int samples;

	public int samples2;

	public int samples2_previous;

	public int bitmask;

	public bool selfShadow;

	public bool bakeToIndirect;

	public bool shadowmask;

	public float indirectIntensity;

	public bool shadowmaskFalloff;

	public int maskChannel;

	public int lmid;

	public float lastDensity;

	public static int lightsChanged;

	private static GameObject objShownError;

	private void OnDrawGizmosSelected()
	{
		// Rebuilt from native code (token 0x06000004, RVA 0x319812C)
		Gizmos.color = new Color(1f, 0.92156863f, 0.015686275f, 1f);
		var meshRenderer = this.gameObject.GetComponent<MeshRenderer>();
		if (meshRenderer == null) return;
		var bounds = meshRenderer.bounds;
		Gizmos.DrawWireSphere(new Vector3(bounds.center.x, bounds.center.y, bounds.center.z), cutoff);
	}

	public BakeryLightMesh()
	{
		// Rebuilt from native code (token 0x06000005, RVA 0x3198218)
		cutoff = 100f;
		selfShadow = true; bakeToIndirect = true;
		intensity = 1f;
		color = new Color(1f, 1f, 1f, 1f);
		indirectIntensity = 1f;
		lmid = -2;
		samples = 0x100; samples2 = 16; samples2_previous = 16; bitmask = 1;
	}
}
