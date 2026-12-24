using UnityEngine;

namespace GrahamVR
{
	public class GrahamVROfflineRig : MonoBehaviour
	{
		public SkinnedMeshRenderer[] OfflineRigParts;

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x0600026B, RVA 0x3114EAC)
			var skinnedMeshRendererArray = OfflineRigParts;
			if (!Photon.Pun.PhotonNetwork.InRoom) {
				for (int local = 0; local < skinnedMeshRendererArray.Length; local++) {
					skinnedMeshRendererArray[local].enabled = true;
				}
				return;
			}
			for (int local2 = 0; local2 < skinnedMeshRendererArray.Length; local2++) {
				skinnedMeshRendererArray[local2].enabled = false;
			}
		}
	}
}
