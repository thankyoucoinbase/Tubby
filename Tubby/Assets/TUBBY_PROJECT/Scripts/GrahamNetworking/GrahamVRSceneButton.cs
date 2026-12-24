using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrahamVR.Networking
{
	public class GrahamVRSceneButton : MonoBehaviour
	{
		public string SceneName;

		private bool loading;

		public void Go()
		{
			// Rebuilt from native code (token 0x06000AE5, RVA 0x2FC48A8)
			if (loading) return;
			if (!String.IsNullOrEmpty(SceneName)) {
				loading = true;
				StartCoroutine(LoadRoutine());
			}
		}

		private IEnumerator LoadRoutine()
		{
			// Rebuilt from native code (token 0x06000AE6, RVA 0x2FC48F4)
			Coroutine fade = GrahamVRScreenFade.Out();
			AsyncOperation op = SceneManager.LoadSceneAsync(SceneName);
			if (op == null)
			{
				loading = false;
				GrahamVRScreenFade.InAfterLoad();
				Debug.LogError("[GrahamSceneButton] Scene '" + SceneName + "' is not in Build Settings.");
				yield break;
			}
			op.allowSceneActivation = false;
			if (PhotonNetwork.InRoom)
			{
				PhotonNetwork.LeaveRoom();
				float giveUp = Time.unscaledTime + 6f;
				while (PhotonNetwork.NetworkClientState != ClientState.ConnectedToMasterServer && PhotonNetwork.IsConnected && Time.unscaledTime < giveUp)
				{
					yield return null;
				}
			}
			yield return fade;
			while (op.progress < 0.9f)
			{
				yield return null;
			}
			GrahamVRScreenFade.Black();
			op.allowSceneActivation = true;
			yield return op;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000AE7, RVA 0x2FC4988)
			if (!loading) return;
			GrahamVRScreenFade.InAfterLoad(-1f);
		}

		public GrahamVRSceneButton()
		{
			// Rebuilt from native code (token 0x06000AE8, RVA 0x2FC49F4)
			SceneName = "BTM";
		}
	}
}
