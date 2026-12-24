using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRWindSound : MonoBehaviour
	{
		public Rigidbody rb;

		public AudioSource windAudioSource;

		public float minSpeed;

		public float maxSpeed;

		public float maxVolume;

		public float minPitch;

		public float maxPitch;

		private void Start()
		{
			// Rebuilt from native code (token 0x06000024, RVA 0x2F405E8)
			if (windAudioSource == null) return;
			windAudioSource.loop = true;
			windAudioSource.volume = 0;
			if (!windAudioSource.isPlaying) {
				windAudioSource.Play();
			}
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000025, RVA 0x2F406A8)
			if (rb == null) return;
			float num;
			if (windAudioSource != null) {
				var linearVelocity = rb.linearVelocity;
				if (minSpeed == maxSpeed) {
					num = 0;
				} else {
					num = (((Mathf.Sqrt(linearVelocity.z * linearVelocity.z + (linearVelocity.x * linearVelocity.x + linearVelocity.y * linearVelocity.y)) - minSpeed) / (maxSpeed - minSpeed)) < 0 ? 0 : ((Mathf.Sqrt(linearVelocity.z * linearVelocity.z + (linearVelocity.x * linearVelocity.x + linearVelocity.y * linearVelocity.y)) - minSpeed) / (maxSpeed - minSpeed) > 1f ? 1f : (Mathf.Sqrt(linearVelocity.z * linearVelocity.z + (linearVelocity.x * linearVelocity.x + linearVelocity.y * linearVelocity.y)) - minSpeed) / (maxSpeed - minSpeed)));
				}
				windAudioSource.volume = (num < 0 ? 0 : num) * maxVolume + 0;
				windAudioSource.pitch = minPitch + (num < 0 ? 0 : num) * (maxPitch - minPitch);
			}
		}

		public GrahamVRWindSound()
		{
			// Rebuilt from native code (token 0x06000026, RVA 0x2F40854)
			maxPitch = 1.5f;
			minSpeed = 2f; maxSpeed = 20f; maxVolume = 1f; minPitch = 0.8f;
		}
	}
}
