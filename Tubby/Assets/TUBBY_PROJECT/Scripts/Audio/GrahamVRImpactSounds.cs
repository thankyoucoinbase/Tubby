using Photon.Pun;
using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRImpactSounds : MonoBehaviourPun
	{
		public AudioClip[] softClips;

		public AudioClip[] hardClips;

		public float minSpeed;

		public float hardSpeed;

		public float loudSpeed;

		[Range(0f, 1f)]
		public float volume;

		public Vector2 pitchRange;

		public float cooldown;

		public float maxDistance;

		private AudioSource source;

		private PhotonView view;

		private float next;

		private bool Networked
		{
			get
			{
				// Rebuilt from native code (token 0x0600001C, RVA 0x2F3FBC0)
				if (view == null || view.ViewID == 0) {
					return false;
				}
				return PhotonNetwork.InRoom;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600001B, RVA 0x2F3F9A4)
			view = GetComponent<PhotonView>();
			var gameObject = new GameObject("Impact Audio");
			gameObject.transform.SetParent(this.transform, false);
			source = gameObject.AddComponent<AudioSource>();
			source.playOnAwake = false;
			source.spatialBlend = 1f;
			source.rolloffMode = AudioRolloffMode.Linear;
			source.minDistance = 1f;
			source.maxDistance = maxDistance;
			source.dopplerLevel = 0;
			var audioSource = GetComponent<AudioSource>();
			if (!(bool)audioSource) return;
			source.outputAudioMixerGroup = audioSource.outputAudioMixerGroup;
		}

		private void OnCollisionEnter(Collision c)
		{
			// Rebuilt from native code (token 0x0600001D, RVA 0x2F3FC74)
			if (Time.time < next) return;
			if (Networked && !view.IsMine) return;
			if (c.collider.CompareTag("HandTag")) return;
			var speed = c.relativeVelocity.magnitude;
			if (speed < minSpeed) return;
			var hard = speed >= hardSpeed && hardClips != null && hardClips.Length != 0;
			var clips = hard ? hardClips : softClips;
			if (clips == null || clips.Length == 0) return;
			next = Time.time + cooldown;
			var index = UnityEngine.Random.Range(0, clips.Length);
			var vol = volume * Mathf.Lerp(0.15f, 1f, Mathf.InverseLerp(minSpeed, loudSpeed, speed));
			var pitch = UnityEngine.Random.Range(pitchRange.x, pitchRange.y);
			Play(hard, index, vol, pitch);
			if (!Networked) return;
			view.RPC("RPC_Impact", RpcTarget.Others, hard, (byte)index, vol, pitch);
		}

		[PunRPC]
		private void RPC_Impact(bool hard, byte index, float vol, float pitch)
		{
			// Rebuilt from native code (token 0x0600001E, RVA 0x2F400F0)
			Play(hard, index, vol, pitch);
		}

		private void Play(bool hard, int index, float vol, float pitch)
		{
			// Rebuilt from native code (token 0x0600001F, RVA 0x2F3FFCC)
			var clips = hard ? hardClips : softClips;
			if (!source) return;
			if (clips == null) return;
			if (index >= clips.Length) return;
			if (!clips[index]) return;
			source.pitch = pitch;
			source.PlayOneShot(clips[index], vol);
		}


		public GrahamVRImpactSounds()
		{
			// Rebuilt from native code (token 0x06000020, RVA 0x2F400F8)
			minSpeed = 0.7f; hardSpeed = 3.5f; loudSpeed = 7f; volume = 0.9f;
			pitchRange = new Vector2(0.92f, 1.08f); cooldown = 0.08f; maxDistance = 16f;
		}
	}
}
