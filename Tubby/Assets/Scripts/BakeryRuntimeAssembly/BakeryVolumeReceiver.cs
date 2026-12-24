using UnityEngine;

public class BakeryVolumeReceiver : MonoBehaviour
{
	public bool forceUsage;

	internal int enterCounter;

	internal BakeryVolumeTrigger movableTrigger;

	private Renderer[] renderers;

	private MaterialPropertyBlock current;

	private void Awake()
	{
		// Rebuilt from native code (token 0x06000028, RVA 0x319A238)
		if (renderers == null) {
			renderers = GetComponentsInChildren<Renderer>();
		}
		if (!forceUsage) return;
		SetPropertyBlock(new MaterialPropertyBlock());
	}

	public void SetPropertyBlock(MaterialPropertyBlock mb)
	{
		// Rebuilt from native code (token 0x06000029, RVA 0x319A2E4)
		if (renderers == null) {
			renderers = GetComponentsInChildren<Renderer>();
		}
		for (int local = 0; local < renderers.Length; local++) {
			renderers[local].SetPropertyBlock(mb);
		}
		current = mb;
	}

	private void LateUpdate()
	{
		// Rebuilt from native code (token 0x0600002A, RVA 0x319A3B0)
		if (movableTrigger != null) {
			movableTrigger.UpdateBounds();
			SetPropertyBlock(current);
		}
	}
}
