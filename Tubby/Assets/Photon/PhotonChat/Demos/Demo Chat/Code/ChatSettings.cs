using UnityEngine;

namespace Photon.Chat.DemoChat
{
	public class ChatSettings : ScriptableObject
	{
		[Tooltip("Your Chat AppId from Photon Dashboard")]
		public string AppId;

		[HideInInspector]
		public bool WizardDone;

		private static ChatSettings instance;

		public static ChatSettings Instance
		{
			get
			{
				// Rebuilt from native code (token 0x06001725, RVA 0x30EBC6C)
				if (ChatSettings.instance == null) {
					ChatSettings.instance = ScriptableObject.CreateInstance<ChatSettings>();
				}
				ChatSettings.instance.AppId = Photon.Pun.PhotonNetwork.PhotonServerSettings.AppSettings.AppIdChat;
				return ChatSettings.instance;
			}
		}

		public static ChatSettings Load()
		{
			// Rebuilt from native code (token 0x06001726, RVA 0x30EE56C)
			var chatSettings = (ChatSettings)UnityEngine.Resources.Load("ChatSettingsFile", typeof(ChatSettings));
			if (chatSettings == null) {
				return ChatSettings.Create();
			}
			return chatSettings;
		}

		private static ChatSettings Create()
		{
			// Rebuilt from native code (token 0x06001727, RVA 0x30EE690)
			return (ChatSettings)ScriptableObject.CreateInstance("ChatSettings");
		}
	}
}
