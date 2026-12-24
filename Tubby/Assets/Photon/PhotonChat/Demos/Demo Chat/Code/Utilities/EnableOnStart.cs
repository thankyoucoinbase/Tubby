using UnityEngine;

namespace Photon.Chat.DemoChat.Utilities
{
	public class EnableOnStart : MonoBehaviour
	{
		[Tooltip("If null, this game object becomes active in this Start().")]
		public GameObject Target;

		private void Start()
		{
			// Rebuilt from native code (token 0x06001737, RVA 0x30EEAEC)
			if (Target == null) {
				Target = this.gameObject;
			}
			Target.SetActive(true);
		}
	}
}
