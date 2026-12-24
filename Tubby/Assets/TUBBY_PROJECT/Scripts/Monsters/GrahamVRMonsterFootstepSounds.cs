using UnityEngine;

namespace GrahamVR.Bots
{
	public class GrahamVRMonsterFootstepSounds : MonoBehaviour
	{
		private Vector3 previousPosition;

		[Header("Footsteps")]
		public AudioSource source;

		public AudioClip[] defaultFootstepSounds;

		public AudioClip[] FloorFootstepSounds;

		public float footstepLength;

		public float maxRaycastDistance;

		public LayerMask surfaceLayerMask;

		[Range(0.8f, 1.2f)]
		public float minPitch;

		[Range(0.8f, 1.2f)]
		public float maxPitch;

		private bool isGrounded;

		private RaycastHit groundHit;

		private void Start()
		{
			// Rebuilt from native code (token 0x060007EA, RVA 0x2F84E30)
			previousPosition = this.transform.position;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060007EB, RVA 0x2F84E60)
			var flag = CheckGrounded();
			isGrounded = flag;
			if (!flag) return;
			var position = this.transform.position;
			if (!(Mathf.Sqrt((previousPosition.z - position.z) * (previousPosition.z - position.z) + ((previousPosition.x - position.x) * (previousPosition.x - position.x) + (previousPosition.y - position.y) * (previousPosition.y - position.y))) > footstepLength)) return;
			PlayFootstepSound();
			previousPosition = this.transform.position;
		}

		private bool CheckGrounded()
		{
			// Rebuilt from native code (token 0x060007EC, RVA 0x2F84F60)
			var num = maxRaycastDistance;
			var num2 = (int)surfaceLayerMask;
			return Physics.Raycast(this.transform.position, new Vector3(Vector3.down.x, Vector3.down.y, Vector3.down.z), out groundHit, num, num2);
		}

		private void PlayFootstepSound()
		{
			// Rebuilt from native code (token 0x060007ED, RVA 0x2F85070)
			var footstepSounds = GetFootstepSounds();
			if (footstepSounds.Length == 0) return;
			var num = UnityEngine.Random.Range(0, footstepSounds.Length);
			source.clip = footstepSounds[(int)num];
			source.pitch = UnityEngine.Random.Range(minPitch, maxPitch);
			source.Play();
		}

		private AudioClip[] GetFootstepSounds()
		{
			// Rebuilt from native code (token 0x060007EE, RVA 0x2F85110)
			if (groundHit.collider != null) {
				if (groundHit.collider.tag == "Floor") {
					return FloorFootstepSounds;
				}
			}
			return defaultFootstepSounds;
		}

		public GrahamVRMonsterFootstepSounds()
		{
			// Rebuilt from native code (token 0x060007EF, RVA 0x2F851D8)
			footstepLength = 0.5f; maxRaycastDistance = 1.5f;
			minPitch = 0.9f; maxPitch = 1.1f;
		}
	}
}
