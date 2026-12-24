using UnityEngine;

public class BakeryVolumeTrigger : MonoBehaviour
{
	public bool movable;

	private BakeryVolume vol;

	private MaterialPropertyBlock mb;

	private static MaterialPropertyBlock mbEmpty;

	private static int mVolumeMin;

	private static int mVolumeInvSize;

	private void Awake()
	{
		// Rebuilt from native code (token 0x0600002C, RVA 0x319A518)
		if (BakeryVolumeTrigger.mbEmpty == null) {
			BakeryVolumeTrigger.mbEmpty = new MaterialPropertyBlock();
		}
		vol = GetComponent<BakeryVolume>();
		mb = new MaterialPropertyBlock();
		if (vol.bakedTexture0 != null) {
			mb.SetTexture("_Volume0", vol.bakedTexture0);
			mb.SetTexture("_Volume1", vol.bakedTexture1);
			mb.SetTexture("_Volume2", vol.bakedTexture2);
			if (vol.bakedTexture3 != null) {
				mb.SetTexture("_Volume3", vol.bakedTexture3);
			}
		}
		if (vol.bakedMask != null) {
			mb.SetTexture("_VolumeMask", vol.bakedMask);
		}
		if (BakeryVolumeTrigger.mVolumeMin == 0) {
			BakeryVolumeTrigger.mVolumeMin = Shader.PropertyToID("_VolumeMin");
		}
		if (BakeryVolumeTrigger.mVolumeInvSize == 0) {
			BakeryVolumeTrigger.mVolumeInvSize = Shader.PropertyToID("_VolumeInvSize");
		}
		var materialPropertyBlock = mb;
		var mVolumeMin2 = BakeryVolumeTrigger.mVolumeMin;
		var min = vol.GetMin();
		materialPropertyBlock.SetVector(mVolumeMin2, new Vector4(min.x, min.y, min.z, 0));
		mb.SetVector(BakeryVolumeTrigger.mVolumeInvSize, new Vector4(1f / (vol.bounds.extents.x + vol.bounds.extents.x), 1f / (vol.bounds.extents.y + vol.bounds.extents.y), 1f / (vol.bounds.extents.z + vol.bounds.extents.z), 0));
		if (vol.supportRotationAfterBake) {
			mb.SetMatrix("_VolumeMatrix", vol.GetMatrix());
		}
		var materialPropertyBlock2 = mb;
		if (!(!vol.rotateAroundY)) {
			var rotationY = vol.GetRotationY();
			materialPropertyBlock2.SetVector("_VolumeRY", new Vector4(rotationY.x, rotationY.y, 0, 0));
		}
		mb.SetVector("_VolumeVoxelSize", new Vector4(1f / (float)vol.bakedTexture0.width, 1f / (float)vol.bakedTexture0.height, 1f / (float)vol.bakedTexture0.depth, 0));
	}

	private void OnTriggerEnter(Collider c)
	{
		// Rebuilt from native code (token 0x0600002D, RVA 0x319A9EC)
		var bakeryVolumeReceiver = c.GetComponent<BakeryVolumeReceiver>();
		if (bakeryVolumeReceiver != null) {
			Debug.Log(c.name + " entered " + this.name);
			bakeryVolumeReceiver.enterCounter = bakeryVolumeReceiver.enterCounter + 1;
			bakeryVolumeReceiver.movableTrigger = (!movable ? null : this);
			bakeryVolumeReceiver.SetPropertyBlock(mb);
		}
	}

	private void OnTriggerExit(Collider c)
	{
		// Rebuilt from native code (token 0x0600002E, RVA 0x319AB3C)
		var bakeryVolumeReceiver = c.GetComponent<BakeryVolumeReceiver>();
		if (bakeryVolumeReceiver == null) return;
		Debug.Log(c.name + " exited " + this.name);
		var enterCounter = bakeryVolumeReceiver.enterCounter;
		bakeryVolumeReceiver.enterCounter = bakeryVolumeReceiver.enterCounter - 1;
		if (enterCounter == 1) {
			bakeryVolumeReceiver.SetPropertyBlock(BakeryVolumeTrigger.mbEmpty);
		}
	}

	public void UpdateBounds()
	{
		// Rebuilt from native code (token 0x0600002F, RVA 0x319A43C)
		vol.UpdateBounds();
		var materialPropertyBlock = mb;
		var mVolumeMin2 = BakeryVolumeTrigger.mVolumeMin;
		var min = vol.GetMin();
		materialPropertyBlock.SetVector(mVolumeMin2, new Vector4(min.x, min.y, min.z, 0));
		mb.SetVector(BakeryVolumeTrigger.mVolumeInvSize, new Vector4(1f / (vol.bounds.extents.x + vol.bounds.extents.x), 1f / (vol.bounds.extents.y + vol.bounds.extents.y), 1f / (vol.bounds.extents.z + vol.bounds.extents.z), 0));
	}
}
