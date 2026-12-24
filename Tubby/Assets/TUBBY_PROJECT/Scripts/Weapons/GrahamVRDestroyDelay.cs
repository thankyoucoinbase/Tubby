using System.Collections;
using UnityEngine;

namespace GrahamVR.Company
{
	public class GrahamVRDestroyDelay : MonoBehaviour
	{
		public float Delay;

		private void Start()
		{
			// Rebuilt from native code (token 0x060015B3, RVA 0x30D10F8)
			StartCoroutine(uc());
		}

		private IEnumerator uc()
		{
			// Rebuilt from native code (token 0x060015B4, RVA 0x30D1118)
			// Iterator rebuilt from _uc_d__2.MoveNext.
			yield return new WaitForSeconds(this.Delay);
			var photonView = this.GetComponent<Photon.Pun.PhotonView>();
			if (photonView == null || photonView.ViewID == 0 || !Photon.Pun.PhotonNetwork.InRoom) {
				UnityEngine.Object.Destroy(this.gameObject);
				yield break;
			}
			if (!photonView.IsMine && (!Photon.Pun.PhotonNetwork.IsMasterClient || !(photonView.Owner == null || photonView.Owner.IsInactive))) {
				yield return new WaitForSeconds(5f);
				if (this == null || this.gameObject == null) {
					yield break;
				}
				UnityEngine.Object.Destroy(this.gameObject);
				yield break;
			}
			Photon.Pun.PhotonNetwork.Destroy(this.gameObject);
		}

		public GrahamVRDestroyDelay()
		{
			// Rebuilt from native code (token 0x060015B5, RVA 0x30D11AC): base constructor only
		}
	}
}
