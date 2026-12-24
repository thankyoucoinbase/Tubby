using UnityEngine;

namespace Photon.Chat.DemoChat.Utilities
{
	public class IgnoreUiRaycastWhenInactive : MonoBehaviour, ICanvasRaycastFilter
	{
		public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
		{
			// Rebuilt from native code (token 0x06001739, RVA 0x30EEB90)
			return this.gameObject.activeInHierarchy;
		}
	}
}
