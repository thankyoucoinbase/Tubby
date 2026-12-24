using UnityEngine;
using UnityEngine.EventSystems;

namespace Photon.Chat.DemoChat
{
	public class ChannelSelector : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		public string Channel;

		public void SetChannel(string channel)
		{
			// Rebuilt from native code (token 0x06001702, RVA 0x30EB660)
			Channel = channel;
			GetComponentInChildren<UnityEngine.UI.Text>().text = Channel;
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			// Rebuilt from native code (token 0x06001703, RVA 0x30EB6E4)
			Object.FindFirstObjectByType<ChatNewGui>().ShowChannel(Channel);
		}
	}
}
