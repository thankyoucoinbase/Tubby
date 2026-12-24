using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRSandboxTeleportButton : MonoBehaviour
	{
		public Vector3 destination;

		public float yaw;

		public float cooldown;

		private float next;

		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x06000535, RVA 0x316F598)
			if (!other.CompareTag("HandTag")) return;
			if (!(Time.time < next)) {
				Press();
			}
		}

		public void Press()
		{
			// Rebuilt from native code (token 0x06000536, RVA 0x316F61C)
			next = Time.time + cooldown;
			GrahamVRUISound.Play(this.transform.position);
			var z = destination.z;
			var x = destination.x;
			var y = destination.y;
			var quaternion = Quaternion.Euler(0f, yaw, 0f);
			GrahamVR.Company.GrahamVRLocalPlayer.TeleportTo(new Vector3(x, y, z), quaternion);
			GrahamVR.Company.GrahamVRLocalPlayer.SetVelocity(Vector3.zero);
		}

		public GrahamVRSandboxTeleportButton()
		{
			// Rebuilt from native code (token 0x06000537, RVA 0x316F708)
			cooldown = 1.5f;
		}
	}
}
