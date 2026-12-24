using UnityEngine;

namespace Photon.Chat.DemoChat.Utilities
{
	public class DestroyOnStart : MonoBehaviour
	{
		[Tooltip("If null, this game object gets destroyed in this Start().")]
		public GameObject Target;

		private void Start()
		{
			// Rebuilt from native code (token 0x06001735, RVA 0x30EEA38)
			if (Target == null) {
				Target = this.gameObject;
			}
			Destroy(Target);
		}
	}
}
