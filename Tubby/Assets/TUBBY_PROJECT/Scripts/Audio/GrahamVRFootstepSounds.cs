using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRFootstepSounds : MonoBehaviour
	{
		public AudioSource source;

		public AudioClip[] defaultFootstepSounds;

		public AudioClip[] concreteFootstepSounds;

		public AudioClip[] carpetFootstepSounds;

		public AudioClip[] metalFootstepSounds;

		public AudioClip[] groundFootstepSounds;

		public AudioClip[] woodFootstepSounds;

		public float footstepLength;

		public float maxRaycastDistance;

		public LayerMask surfaceLayerMask;

		public float minPitch;

		public float maxPitch;

		[Header("Tubby VR")]
		public Transform ownBody;

		public Vector2 volumeRange;

		public float runSpeed;

		public float landingAirTime;

		public float teleportDistance;

		private Transform rigRoot;

		private readonly RaycastHit[] hits;

		private Vector3 lastPos;

		private float walked;

		private bool grounded;

		private float airSince;

		private float fallSpeed;

		private RaycastHit ground;

		private AudioClip lastClip;

		private Transform groundBody;

		private Vector3 groundLocal;

		private void Start()
		{
			// Rebuilt from native code (token 0x06000009, RVA 0x2F3DD68)
			if (source == null) {
				source = GetComponent<AudioSource>();
			}
			Transform root;
			if (ownBody == null) {
				root = this.transform.root;
			} else {
				root = ownBody;
			}
			rigRoot = root;
			lastPos = this.transform.position;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600000A, RVA 0x2F3DE88)
			var position = this.transform.position;
			var x_2 = lastPos.x;
			var y = lastPos.y;
			lastPos.x = position.x;
			lastPos.y = position.y;
			var z_2 = lastPos.z;
			lastPos.z = position.z;
			var deltaTime = Time.deltaTime;
			Transform transform;
			float x;
			float z;
			float num;
			float num2;
			if (!(Mathf.Sqrt((position.x - x_2) * (position.x - x_2) + (position.y - y) * (position.y - y) + (position.z - z_2) * (position.z - z_2)) > teleportDistance)) {
				var flag = grounded;
				var ground2 = FindGround(position, out ground);
				grounded = ground2;
				if (!ground2) {
					if (flag || !(!(airSince < 0))) {
						airSince = Time.time;
					}
					groundBody = null;
					fallSpeed = (-(position.y - y) / System.Math.Max(deltaTime, 1e-04f) < 0 ? 0 : -(position.y - y) / System.Math.Max(deltaTime, 1e-04f));
					return;
				}
				if (!(flag || !(airSince >= 0))) {
					if (!(!(Time.time - airSince > landingAirTime))) {
						Step(((fallSpeed / 6f) < 0 ? 0.5f : (fallSpeed / 6f > 1f ? 1f : fallSpeed / 6f) * 0.5f + 0.5f));
						walked = 0f;
					}
				}
				airSince = -1f;
				var attachedRigidbody = ground.collider.attachedRigidbody;
				if (attachedRigidbody == null) {
					transform = null;
				} else {
					transform = attachedRigidbody.transform;
				}
				if (transform == null) {
					num = position.x - x_2;
					num2 = position.z - z_2;
				} else {
					var vector3 = transform.InverseTransformPoint(position);
					if (transform != groundBody) {
						x = Vector3.zero.x;
						z = Vector3.zero.z;
					} else {
						var vector32 = transform.TransformVector(new Vector3(vector3.x - groundLocal.x, vector3.y - groundLocal.y, vector3.z - groundLocal.z));
						x = vector32.x;
						z = vector32.z;
					}
					groundLocal = vector3;
					num = x;
					num2 = z;
				}
				groundBody = transform;
				var local = walked + Mathf.Sqrt(num * num + num2 * num2);
				walked = walked + Mathf.Sqrt(num * num + num2 * num2);
				if (local >= footstepLength) {
					walked = 0f;
					Step(((Mathf.Sqrt(num * num + num2 * num2) / System.Math.Max(deltaTime, 1e-04f) / (runSpeed < 0.1f ? 0.1f : runSpeed)) < 0 ? 0 : ((Mathf.Sqrt(num * num + num2 * num2) / System.Math.Max(deltaTime, 1e-04f) / (runSpeed < 0.1f ? 0.1f : runSpeed)) > 1f ? 1f : Mathf.Sqrt(num * num + num2 * num2) / System.Math.Max(deltaTime, 1e-04f) / (runSpeed < 0.1f ? 0.1f : runSpeed))));
					return;
				}
				return;
			}
			groundBody = null;
			walked = 0f;
			airSince = -1f;
		}

		private bool FindGround(Vector3 from, out RaycastHit best)
		{
			// Rebuilt from native code (token 0x0600000B, RVA 0x2F3E2F8)
			best = default(RaycastHit);
			int count = Physics.RaycastNonAlloc(from + Vector3.up * 0.05f, Vector3.down, hits, maxRaycastDistance + 0.05f, surfaceLayerMask, QueryTriggerInteraction.Ignore);
			if (count < 1) return false;
			float bestDistance = float.MaxValue;
			for (int i = 0; i < count; i++) {
				Collider col = hits[i].collider;
				if (col == null || col.transform.IsChildOf(rigRoot) || !(hits[i].distance < bestDistance)) continue;
				bestDistance = hits[i].distance;
				best = hits[i];
			}
			return bestDistance < float.MaxValue;
		}

		private AudioClip[] ClipsFor(Collider col)
		{
			// Rebuilt from native code (token 0x0600000C, RVA 0x2F3E870)
			string tag = col.tag;
			if (tag == "Untagged" && col.attachedRigidbody != null) {
				tag = col.attachedRigidbody.tag;
			}
			AudioClip[] clips = tag switch {
				"Concrete" => concreteFootstepSounds,
				"Carpet" => carpetFootstepSounds,
				"Metal" => metalFootstepSounds,
				"Ground" or "Snow" => groundFootstepSounds,
				"Wood" => woodFootstepSounds,
				_ => defaultFootstepSounds,
			};
			return clips != null && clips.Length != 0 ? clips : defaultFootstepSounds;
		}

		private void Step(float strength01)
		{
			// Rebuilt from native code (token 0x0600000D, RVA 0x2F3E5B0)
			if (source == null) return;
			if (ground.collider == null) return;
			var audioClipArray = ClipsFor(ground.collider);
			if (audioClipArray == null) return;
			if (audioClipArray.Length == 0) return;
			var audioClip2 = audioClipArray[(int)UnityEngine.Random.Range(0, audioClipArray.Length)];
			UnityEngine.AudioClip audioClip;
			if (audioClip2 != lastClip) {
				audioClip = audioClip2;
			} else if (audioClipArray.Length < 2) {
				audioClip = audioClip2;
			} else {
				var num = System.Array.IndexOf<UnityEngine.AudioClip>(audioClipArray, audioClip2);
				var num2 = UnityEngine.Random.Range(0, audioClipArray.Length - 1);
				audioClip = audioClipArray[(int)(num + num2 + 1 - (num + num2 + 1) / audioClipArray.Length * audioClipArray.Length)];
			}
			lastClip = audioClip;
			if (audioClip != null) {
				var audioSource = source;
				var num3 = UnityEngine.Random.Range((minPitch < maxPitch ? minPitch : maxPitch), (minPitch > maxPitch ? minPitch : maxPitch));
				audioSource.pitch = (num3 < 0.8f ? 0.8f : (num3 > 1.2f ? 1.2f : num3));
				var local = volumeRange.x + (strength01 < 0 ? 0 : (strength01 > 1f ? 1f : strength01)) * (volumeRange.y - volumeRange.x);
				source.PlayOneShot(audioClip, local);
				var volume = source.volume;
				var pitch = source.pitch;
				GrahamVR.Networking.GrahamVRNetworkSounds.Send(GrahamVR.Networking.GrahamVRNetworkSounds.Kind.Feet, audioClip, local * volume, pitch);
			}
		}

		private void OnDrawGizmosSelected()
		{
			// Rebuilt from native code (token 0x0600000E, RVA 0x2F3EA7C)
			Gizmos.color = new Color((!grounded ? 1f : 0), (!grounded ? 0 : 1f), 0, 1f);
			var position = this.transform.position;
			Gizmos.DrawLine(this.transform.position, new Vector3(position.x + Vector3.down.x * maxRaycastDistance, position.y + Vector3.down.y * maxRaycastDistance, position.z + Vector3.down.z * maxRaycastDistance));
		}

		public GrahamVRFootstepSounds()
		{
			// Rebuilt from native code (token 0x0600000F, RVA 0x2F3EB84)
			footstepLength = 1.4f; maxRaycastDistance = 0.8f;
			surfaceLayerMask = (LayerMask)1;
			minPitch = 0.95f; maxPitch = 1.05f;
			volumeRange = new Vector2(0.65f, 1f); runSpeed = 4f; landingAirTime = 0.35f;
			teleportDistance = 2.5f;
			hits = new UnityEngine.RaycastHit[8];
			airSince = -1f;
		}
	}
}
