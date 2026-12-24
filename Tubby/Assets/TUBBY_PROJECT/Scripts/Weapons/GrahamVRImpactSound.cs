using UnityEngine;

namespace GrahamVR.Company
{
	public class GrahamVRImpactSound : MonoBehaviour
	{
		public AudioSource audioSource;

		public AudioClip[] audioClips;

		public Rigidbody rb;

		public float maxVolume;

		public float minVolume;

		public float maxVelocity;

		public float cooldown;

		public LayerMask collisionLayers;

		private float dwz;

		private Vector3 dxa;

		private void Start()
		{
			// Rebuilt from native code (token 0x060015C3, RVA 0x30D1DB0)
			if (audioSource == null) {
				audioSource = GetComponent<AudioSource>();
			}
			if (rb == null) {
				rb = GetComponent<Rigidbody>();
			}
			if (!(bool)audioSource) return;
			audioSource.playOnAwake = false;
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x060015C4, RVA 0x30D1EF8)
			if (!(bool)rb) return;
			dxa = rb.linearVelocity;
		}

		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x060015C5, RVA 0x30D1F78)
			if (!(bool)other) return;
			var gameObject = other.gameObject;
			if (!(bool)gameObject) return;
			if (((int)((uint)collisionLayers.value >> gameObject.layer) & (1L << 0)) == 0) return;
			sk();
		}

		private void sk()
		{
			// Rebuilt from native code (token 0x060015C6, RVA 0x30D205C)
			if (Time.time >= dwz + cooldown) {
				if (audioClips == null || audioClips.Length == 0) {
					Debug.LogWarning("No audio clips assigned.");
					return;
				}
				var audioClipArray = audioClips;
				var local = ((Mathf.Sqrt(dxa.x * dxa.x + dxa.y * dxa.y + dxa.z * dxa.z) / maxVelocity) < minVolume ? minVolume : (Mathf.Sqrt(dxa.x * dxa.x + dxa.y * dxa.y + dxa.z * dxa.z) / maxVelocity > maxVolume ? maxVolume : Mathf.Sqrt(dxa.x * dxa.x + dxa.y * dxa.y + dxa.z * dxa.z) / maxVelocity));
				var audioClip = audioClipArray[(int)UnityEngine.Random.Range(0, audioClipArray.Length)];
				if (!(bool)audioSource) {
					return;
				}
				audioSource.clip = audioClip;
				audioSource.volume = local;
				audioSource.Play();
				dwz = Time.time;
			}
		}

		public GrahamVRImpactSound()
		{
			// Rebuilt from native code (token 0x060015C7, RVA 0x30D2238): base constructor only
		}
	}
}
