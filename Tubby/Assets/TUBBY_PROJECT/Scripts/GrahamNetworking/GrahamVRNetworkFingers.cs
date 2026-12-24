using System;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRNetworkFingers : MonoBehaviourPun, IPunObservable
	{
		private GrahamVRFingerPoser[] posers;

		private readonly float[] curls;

		private void Awake()
		{
			// Rebuilt from native code (token 0x060009A0, RVA 0x2FACC28)
			posers = GetComponentsInChildren<GrahamVRFingerPoser>(true);
			var photonView = this.photonView;
			if (photonView == null) return;
			if (photonView.ObservedComponents == null) {
				photonView.ObservedComponents = new System.Collections.Generic.List<UnityEngine.Component>();
			}
			if (!photonView.ObservedComponents.Contains(this)) {
				photonView.ObservedComponents.Add(this);
			}
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060009A1, RVA 0x2FACDF0)
			Array.Clear(curls, 0, curls.Length);
			foreach (GrahamVRFingerPoser poser in posers) {
				if (poser != null) {
					poser.SetRemoteCurls(curls);
				}
			}
		}

		private GrahamVRFingerPoser Active()
		{
			// Rebuilt from native code (token 0x060009A2, RVA 0x2FACEF0)
			GrahamVRFingerPoser grahamVRFingerPoser;
			var grahamVRFingerPoserArray = posers;
			if (!(grahamVRFingerPoserArray.Length < 1)) {
				var local = 0;
				var num = grahamVRFingerPoserArray.Length & 0xFFFFFFFF;
				while (true) {
					var grahamVRFingerPoser2 = grahamVRFingerPoserArray[local];
					if (grahamVRFingerPoser2 != null) {
						if (grahamVRFingerPoser2.isActiveAndEnabled) {
							grahamVRFingerPoser = grahamVRFingerPoser2;
							return grahamVRFingerPoser;
						}
					}
					if (local + 1 < (int)grahamVRFingerPoserArray.Length) {
						local++;
						num = grahamVRFingerPoserArray.Length;
						continue;
					}
					break;
				}
			}
			grahamVRFingerPoser = null;
			return grahamVRFingerPoser;
		}

		public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x060009A3, RVA 0x2FACFBC)
			if (stream.IsWriting) {
				GrahamVRFingerPoser active = Active();
				float[] source = active == null ? curls : active.GetCurls();
				byte[] packed = new byte[6];
				for (int i = 0; i < 6; i++) {
					packed[i] = (byte)Mathf.RoundToInt(Mathf.Clamp01(source[i]) * 255f);
				}
				stream.SendNext(packed);
				return;
			}
			if (!(stream.ReceiveNext() is byte[] data) || data.Length != 6) return;
			for (int i = 0; i < 6; i++) {
				curls[i] = data[i] / 255f;
			}
			foreach (GrahamVRFingerPoser poser in posers) {
				if (poser != null) {
					poser.SetRemoteCurls(curls);
				}
			}
		}

		public GrahamVRNetworkFingers()
		{
			// Rebuilt from native code (token 0x060009A4, RVA 0x2FAD2FC)
			posers = new GrahamVRFingerPoser[0];
			curls = new float[6];
		}
	}
}
