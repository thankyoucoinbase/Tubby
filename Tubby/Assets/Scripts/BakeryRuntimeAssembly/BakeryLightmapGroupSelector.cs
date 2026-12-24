using UnityEngine;

[HelpURL("https://geom.io/bakery/wiki/index.php?title=Manual#Bakery_Lightmap_Group_Selector")]
[DisallowMultipleComponent]
public class BakeryLightmapGroupSelector : MonoBehaviour
{
	public bool active;

	public Object lmgroupAsset;

	public bool instanceResolutionOverride;

	public int instanceResolution;

	public BakeryLightmapGroupSelector()
	{
		// Rebuilt from native code (token 0x06000008, RVA 0x3198434)
		active = true;
		instanceResolution = 0x100;
	}
}
