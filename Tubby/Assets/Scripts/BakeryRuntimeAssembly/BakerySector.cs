using System.Collections.Generic;
using UnityEngine;

[HelpURL("https://geom.io/bakery/wiki/index.php?title=Partial_scene_baking")]
public class BakerySector : MonoBehaviour
{
	public enum CaptureMode
	{
		None = -1,
		CaptureInPlace = 0,
		CaptureToAsset = 1,
		LoadCaptured = 2
	}

	public CaptureMode captureMode;

	public string captureAssetName;

	public BakerySectorCapture captureAsset;

	public bool allowUVPaddingAdjustment;

	public List<Transform> tforms;

	public List<Transform> cpoints;

	private void OnDrawGizmosSelected()
	{
		// Rebuilt from native code (token 0x06000016, RVA 0x3199718)
		Gizmos.color = new Color(0, 1f, 0, 1f);
		for (int local = 0; local < cpoints.Count; local++) {
			if (cpoints[local] != null) {
				Gizmos.DrawWireSphere(cpoints[local].position, 1f);
			}
		}
	}

	public BakerySector()
	{
		// Rebuilt from native code (token 0x06000017, RVA 0x3199824)
		captureAssetName = "";
		tforms = new List<Transform>();
		cpoints = new List<Transform>();
	}
}
