using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRDiscordInviteButton : MonoBehaviour
	{
		public string inviteUrl;

		public float cooldown;

		private float nextPressTime;

		private void Awake()
		{
			// Rebuilt from native code (token 0x060008D7, RVA 0x2FA0D9C)
			var components = GetComponents<Collider>();
			for (int local = 0; local < components.Length; local++) {
				components[local].isTrigger = true;
			}
		}

		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x060008D8, RVA 0x2FA0E38)
			TryPress(other);
		}

		private void OnCollisionEnter(Collision collision)
		{
			// Rebuilt from native code (token 0x060008D9, RVA 0x2FA0F00)
			TryPress(collision.collider);
		}

		private void TryPress(Collider other)
		{
			// Rebuilt from native code (token 0x060008DA, RVA 0x2FA0E3C)
			if (!(bool)other) return;
			if (!other.CompareTag("HandTag")) return;
			if (!(Time.time < nextPressTime)) {
				Press();
			}
		}

		public void Press()
		{
			// Rebuilt from native code (token 0x060008DB, RVA 0x2FA0F2C)
			nextPressTime = Time.time + cooldown;
			GrahamVRUISound.Play(this.transform.position);
			UnityEngine.Application.OpenURL(inviteUrl);
		}

		public GrahamVRDiscordInviteButton()
		{
			// Rebuilt from native code (token 0x060008DC, RVA 0x2FA0FC0)
			inviteUrl = "https://discord.gg/stellasstuff";
			cooldown = 3f;
		}
	}
}
