using UnityEngine;
using UnityEngine.AI;

namespace GrahamVR
{
	[RequireComponent(typeof(Rigidbody))]
	public class GrahamVRGate : MonoBehaviour
	{
		[Range(0f, 1f)]
		public float Target;

		public float openHeight;

		public float speed;

		public float smoothing;

		public bool startOpen;

		[Header("Audio")]
		public AudioClip openClip;

		public AudioClip closeClip;

		public AudioClip moveLoop;

		public AudioClip slamShut;

		public AudioClip hitTop;

		[Range(0f, 1f)]
		public float volume;

		[HideInInspector]
		public AudioSource moveSound;

		private Rigidbody body;

		private Vector3 closedPos;

		private float height;

		private float velocity;

		private AudioSource loopSource;

		private AudioSource oneShots;

		private AudioSource doorSource;

		private bool wasMoving;

		private int playingDir;

		private float stillTime;

		private NavMeshObstacle[] blockers;

		private const float WalkUnder = 2.5f;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000206, RVA 0x3107F38)
			body = GetComponent<Rigidbody>();
			body.isKinematic = true;
			body.interpolation = RigidbodyInterpolation.Interpolate;
			closedPos = body.position;
			if (startOpen) {
				var position2 = body.position;
				Target = 1f;
				var local = position2.z - Vector3.up.z * openHeight;
				var num = openHeight;
				closedPos = new Vector3(position2.x - Vector3.up.x * openHeight, position2.y - Vector3.up.y * openHeight, local);
				height = num;
			}
			BuildMeshColliders();
			blockers = GetComponentsInChildren<NavMeshObstacle>(true);
			BlockMonsters();
			oneShots = MakeSource(false);
			doorSource = MakeSource(false);
			AudioSource source;
			if (moveSound == null) {
				source = MakeSource(true);
			} else {
				source = moveSound;
			}
			loopSource = source;
			if (moveLoop != null) {
				loopSource.clip = moveLoop;
			}
			loopSource.loop = true;
		}

		private void BuildMeshColliders()
		{
			// Rebuilt from native code (token 0x06000207, RVA 0x31081A0)
			int built = 0;
			foreach (Renderer r in GetComponentsInChildren<Renderer>(true)) {
				if (r is ParticleSystemRenderer || r is LineRenderer) continue;
				Mesh mesh = null;
				if (r is SkinnedMeshRenderer skinned) {
					mesh = skinned.sharedMesh;
				} else if (r is MeshRenderer) {
					MeshFilter filter = r.GetComponent<MeshFilter>();
					if (filter != null) {
						mesh = filter.sharedMesh;
					}
				}
				if (mesh == null || mesh.vertexCount == 0) continue;
				Transform old = r.transform.Find("Collider");
				if (old != null) {
					Object.Destroy(old.gameObject);
				}
				if (!mesh.isReadable) {
					BoxCollider box = r.GetComponent<BoxCollider>();
					if (box == null) {
						box = r.gameObject.AddComponent<BoxCollider>();
					}
					box.center = mesh.bounds.center;
					box.size = mesh.bounds.size;
				} else {
					MeshCollider meshCollider = r.GetComponent<MeshCollider>();
					if (meshCollider == null) {
						meshCollider = r.gameObject.AddComponent<MeshCollider>();
					}
					meshCollider.sharedMesh = mesh;
					meshCollider.convex = false;
				}
				built++;
			}
			if (built < 1) return;
			foreach (BoxCollider box in GetComponents<BoxCollider>()) {
				box.enabled = false;
			}
			if (GetComponent<Renderer>() != null) return;
			foreach (MeshCollider meshCollider in GetComponents<MeshCollider>()) {
				meshCollider.enabled = false;
			}
		}

		private void BlockMonsters()
		{
			// Rebuilt from native code (token 0x06000208, RVA 0x3108734)
			var navMeshObstacleArray = blockers;
			if (navMeshObstacleArray == null) return;
			var local = (openHeight + -0.25f > 2.5f ? 2.5f : openHeight + -0.25f);
			if (navMeshObstacleArray.Length < 1) return;
			var num = height;
			var local2 = 0;
			var num2 = navMeshObstacleArray.Length & 0xFFFFFFFF;
			while (true) {
				var navMeshObstacle = navMeshObstacleArray[local2];
				if (!(navMeshObstacle == null)) {
					if (!navMeshObstacle.carving) {
						navMeshObstacle.carving = true;
					}
					if (!((num < local) == navMeshObstacle.enabled)) {
						navMeshObstacle.enabled = num < local;
					}
				}
				if (local2 + 1 < (int)navMeshObstacleArray.Length) {
					local2++;
					num2 = navMeshObstacleArray.Length;
					continue;
				}
				break;
			}
		}

		private AudioSource MakeSource(bool loop)
		{
			// Rebuilt from native code (token 0x06000209, RVA 0x3108868)
			var audioSource = this.gameObject.AddComponent<AudioSource>();
			audioSource.playOnAwake = false;
			audioSource.loop = loop;
			audioSource.spatialBlend = 1f;
			audioSource.rolloffMode = AudioRolloffMode.Linear;
			audioSource.minDistance = 2f;
			audioSource.maxDistance = 30f;
			return audioSource;
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x0600020A, RVA 0x3108930)
			float was = velocity;
			float want = Mathf.Clamp(smoothing * (openHeight * Mathf.Clamp01(Target) - height), -speed, speed);
			velocity = Mathf.MoveTowards(was, want, speed * 4f * Time.fixedDeltaTime);
			float next = Mathf.Clamp(height + Time.fixedDeltaTime * velocity, 0f, openHeight);
			if (next <= 0f && height > 0f && was < -0.15f && slamShut != null) {
				oneShots.PlayOneShot(slamShut, volume * Mathf.Clamp01(0.3f - was / speed));
			}
			if (next >= openHeight && height < openHeight && was > 0.15f && hitTop != null) {
				oneShots.PlayOneShot(hitTop, volume * 0.7f * Mathf.Clamp01(was / speed + 0.3f));
			}
			if (next <= 0f || next >= openHeight) {
				velocity = 0f;
			}
			height = next;
			body.MovePosition(closedPos + Vector3.up * height);
			BlockMonsters();
			int dir = velocity > 0.08f ? 1 : (velocity < -0.08f ? -1 : 0);
			if (dir != 0) {
				if (dir != playingDir) {
					AudioClip clip = velocity > 0.08f ? openClip : closeClip;
					if (clip != null) {
						doorSource.Stop();
						doorSource.clip = clip;
						doorSource.volume = volume;
						doorSource.time = 0f;
						doorSource.Play();
						playingDir = dir;
					}
					stillTime = 0f;
				}
			} else if (playingDir != 0) {
				stillTime += Time.fixedDeltaTime;
				if (height > 0.001f && height < openHeight - 0.001f && stillTime > 0.15f) {
					doorSource.volume = Mathf.MoveTowards(doorSource.volume, 0f, Time.fixedDeltaTime * 2.5f);
				}
				if (!doorSource.isPlaying || doorSource.volume <= 0.001f) {
					doorSource.Stop();
					playingDir = 0;
				}
			}
			if (loopSource == null || loopSource.clip == null) return;
			float speed01 = Mathf.Abs(velocity) / Mathf.Max(speed, 0.01f);
			loopSource.volume = Mathf.MoveTowards(loopSource.volume, speed01 * volume * 0.7f, Time.fixedDeltaTime * 3f);
			loopSource.pitch = speed01 * 0.2f + 0.85f;
			bool moving = loopSource.volume > 0.01f;
			if (moving && !wasMoving) {
				loopSource.Play();
			} else if (!moving && wasMoving) {
				loopSource.Stop();
			}
			wasMoving = moving;
		}

		public GrahamVRGate()
		{
			// Rebuilt from native code (token 0x0600020B, RVA 0x3108F2C)
			smoothing = 6f;
			openHeight = 2f; speed = 1.2f;
			volume = 0.9f;
		}
	}
}
