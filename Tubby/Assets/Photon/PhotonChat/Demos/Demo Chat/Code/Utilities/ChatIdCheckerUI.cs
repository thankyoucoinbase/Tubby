using UnityEngine;

namespace Photon.Chat.DemoChat.Utilities
{
	[ExecuteInEditMode]
	public class ChatIdCheckerUI : MonoBehaviour
	{
		public GameObject VisibilityRoot;

		private void Update()
		{
			// Rebuilt from native code (token 0x06001733, RVA 0x30EE990)
			if (VisibilityRoot == null) return;
			VisibilityRoot.SetActive(System.String.IsNullOrEmpty(ChatSettings.Instance.AppId));
		}
	}
}
