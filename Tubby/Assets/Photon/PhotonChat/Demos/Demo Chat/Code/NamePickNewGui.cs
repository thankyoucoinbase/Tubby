using UnityEngine;
using UnityEngine.UI;

namespace Photon.Chat.DemoChat
{
	[RequireComponent(typeof(ChatNewGui))]
	public class NamePickNewGui : MonoBehaviour
	{
		private const string UserNamePlayerPref = "NamePickUserName";

		public ChatNewGui chatNewComponent;

		public InputField idInput;

		public void Start()
		{
			// Rebuilt from native code (token 0x0600172E, RVA 0x30EE784)
			InitChatNewComponent();
			var string2 = PlayerPrefs.GetString("NamePickUserName");
			if (!System.String.IsNullOrEmpty(string2)) {
				idInput.text = string2;
			}
		}

		public void EndEditOnEnter()
		{
			// Rebuilt from native code (token 0x0600172F, RVA 0x30EE890)
			if (!Input.GetKey(KeyCode.Return)) {
				if (!Input.GetKey(KeyCode.KeypadEnter)) return;
			}
			StartChat();
		}

		public void StartChat()
		{
			// Rebuilt from native code (token 0x06001730, RVA 0x30EE8CC)
			if (!InitChatNewComponent()) return;
			chatNewComponent.UserName = idInput.text.Trim();
			chatNewComponent.Connect();
			this.enabled = false;
			PlayerPrefs.SetString("NamePickUserName", chatNewComponent.UserName);
		}

		public bool InitChatNewComponent()
		{
			// Rebuilt from native code (token 0x06001731, RVA 0x30EE808)
			chatNewComponent = Object.FindFirstObjectByType<ChatNewGui>();
			return chatNewComponent != null;
		}
	}
}
