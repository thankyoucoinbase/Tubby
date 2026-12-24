using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRNetworkSounds : MonoBehaviourPun
	{
		public enum Kind : byte
		{
			Feet = 0,
			LeftHand = 1,
			RightHand = 2
		}

		public float feetMaxDistance;

		public float handsMaxDistance;

		private GrahamVRNetworkPlayer player;

		private AudioSource feetSrc;

		private AudioSource leftSrc;

		private AudioSource rightSrc;

		private static Dictionary<string, AudioClip> clips;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000A17, RVA 0x2FB715C)
			player = GetComponent<GrahamVRNetworkPlayer>();
			feetSrc = MakeSource("Footsteps", feetMaxDistance);
			leftSrc = MakeSource("Left Hand Hits", handsMaxDistance);
			rightSrc = MakeSource("Right Hand Hits", handsMaxDistance);
		}

		private AudioSource MakeSource(string name, float maxDistance)
		{
			// Rebuilt from native code (token 0x06000A18, RVA 0x2FB7260)
			var gameObject = new GameObject(name);
			gameObject.transform.SetParent(this.transform, false);
			var audioSource = gameObject.AddComponent<AudioSource>();
			audioSource.playOnAwake = false;
			audioSource.loop = false;
			audioSource.spatialBlend = 1f;
			audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
			audioSource.minDistance = 0.6f;
			audioSource.maxDistance = maxDistance;
			audioSource.dopplerLevel = 0;
			audioSource.spread = 0;
			return audioSource;
		}

		public static void Send(Kind kind, AudioClip clip, float volume, float pitch)
		{
			// Rebuilt from native code (token 0x06000A19, RVA 0x2FB73B8)
			if (clip == null || !PhotonNetwork.InRoom) return;
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			if (manager == null || manager.LocalPlayer == null) return;
			GrahamVRNetworkSounds sounds = manager.LocalPlayer.GetComponent<GrahamVRNetworkSounds>();
			if (sounds == null || !sounds.photonView.IsMine) return;
			float range = kind == Kind.Feet ? sounds.feetMaxDistance : sounds.handsMaxDistance;
			Vector3 head = (manager.Head != null ? manager.Head : sounds.transform).position;
			bool heard = false;
			for (int i = 0; !heard && i < manager.Players.Count; i++) {
				GrahamVRNetworkPlayer other = manager.Players[i];
				heard = other != null && other != manager.LocalPlayer && other.Head != null && (other.Head.position - head).sqrMagnitude < (range + 4f) * (range + 4f);
			}
			if (!heard) return;
			sounds.photonView.RPC("RPC_Sound", RpcTarget.Others, (byte)kind, clip.name, (byte)Mathf.RoundToInt(Mathf.Clamp01(volume) * 255f), (byte)Mathf.RoundToInt(Mathf.Clamp01(pitch - 0.5f) * 255f));
		}

		[PunRPC]
		private void RPC_Sound(byte kind, string clipName, byte volume, byte pitch)
		{
			// Rebuilt from native code (token 0x06000A1A, RVA 0x2FB78D4)
			if (this.photonView.IsMine) return;
			if (player == null) return;
			var audioClip = GrahamVRNetworkSounds.Find(clipName);
			Transform rightHand;
			AudioSource audioSource;
			AudioSource audioSource2;
			float x;
			float y;
			float z;
			AudioSource audioSource3;
			if (audioClip != null) {
				if ((kind & 0xFF) == 2) {
					var audioSource4 = rightSrc;
					if (player.RightHand == null) {
						audioSource2 = audioSource4;
						var vector3 = HeadPos();
						x = vector3.x;
						y = vector3.y;
						z = vector3.z;
						audioSource3 = audioSource2;
					} else {
						rightHand = player.RightHand;
						audioSource = audioSource4;
						var position = rightHand.position;
						x = position.x;
						y = position.y;
						z = position.z;
						audioSource3 = audioSource;
					}
				} else if ((kind & 0xFF) != 1) {
					var audioSource5 = feetSrc;
					var vector32 = FeetPos();
					x = vector32.x;
					y = vector32.y;
					z = vector32.z;
					audioSource3 = audioSource5;
				} else {
					var audioSource6 = leftSrc;
					if (player.LeftHand == null) {
						audioSource2 = audioSource6;
						var vector33 = HeadPos();
						x = vector33.x;
						y = vector33.y;
						z = vector33.z;
						audioSource3 = audioSource2;
					} else {
						rightHand = player.LeftHand;
						audioSource = audioSource6;
						var position2 = rightHand.position;
						x = position2.x;
						y = position2.y;
						z = position2.z;
						audioSource3 = audioSource;
					}
				}
				var main = Camera.main;
				if (main == null) {
					audioSource3.transform.position = new Vector3(x, y, z);
					audioSource3.pitch = ((float)(uint)(pitch & 0xFF) / 255f > 1f ? 1f : (float)(uint)(pitch & 0xFF) / 255f) + 0.5f;
					audioSource3.PlayOneShot(audioClip, (float)(uint)(volume & 0xFF) / 255f);
					return;
				}
				var position3 = main.transform.position;
				if ((position3.z - z) * (position3.z - z) + ((position3.x - x) * (position3.x - x) + (position3.y - y) * (position3.y - y)) > (audioSource3.maxDistance * audioSource3.maxDistance)) {
					return;
				}
				audioSource3.transform.position = new Vector3(x, y, z);
				audioSource3.pitch = ((float)(uint)(pitch & 0xFF) / 255f > 1f ? 1f : (float)(uint)(pitch & 0xFF) / 255f) + 0.5f;
				audioSource3.PlayOneShot(audioClip, (float)(uint)(volume & 0xFF) / 255f);
			}
		}

		private Vector3 HeadPos()
		{
			// Rebuilt from native code (token 0x06000A1B, RVA 0x2FB7CF8)
			Transform transform;
			if (player.Head == null) {
				transform = this.transform;
			} else {
				transform = player.Head;
			}
			return transform.position;
		}

		private Vector3 FeetPos()
		{
			// Rebuilt from native code (token 0x06000A1C, RVA 0x2FB7D90)
			Vector3 head = HeadPos();
			if (Physics.Raycast(head, Vector3.down, out RaycastHit hit, 2.5f, -1, QueryTriggerInteraction.Ignore)) {
				return hit.point + Vector3.up * 0.05f;
			}
			return head + Vector3.down * 1.1f;
		}

		private static AudioClip Find(string name)
		{
			// Rebuilt from native code (token 0x06000A1D, RVA 0x2FB7BC8)
			UnityEngine.AudioClip audioClip2 = default;
			if (GrahamVRNetworkSounds.clips == null || !(!GrahamVRNetworkSounds.clips.TryGetValue(name, out audioClip2) || !(audioClip2 == null))) {
				GrahamVRNetworkSounds.BuildClipList();
			}
			UnityEngine.AudioClip audioClip;
			UnityEngine.AudioClip audioClip3 = default;
			if (!GrahamVRNetworkSounds.clips.TryGetValue(name, out audioClip3)) {
				GrahamVRNetworkSounds.BuildClipList();
				audioClip = (GrahamVRNetworkSounds.clips.TryGetValue(name, out audioClip3) ? audioClip3 : null);
			} else {
				audioClip = audioClip3;
			}
			return audioClip;
		}

		private static void BuildClipList()
		{
			// Rebuilt from native code (token 0x06000A1E, RVA 0x2FB7F44)
			GrahamVRNetworkSounds.clips = new Dictionary<string, UnityEngine.AudioClip>();
			var objectsByType = Object.FindObjectsByType<GrahamVRFootstepSounds>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			int num;
			if (!(objectsByType.Length < 1)) {
				var local = 0;
				while (true) {
					var audioClipArray = new UnityEngine.AudioClip[6][];
					var grahamVRFootstepSounds = objectsByType[(int)local];
					audioClipArray[0] = objectsByType[(int)local].defaultFootstepSounds;
					audioClipArray[1] = grahamVRFootstepSounds.concreteFootstepSounds;
					audioClipArray[2] = grahamVRFootstepSounds.carpetFootstepSounds;
					audioClipArray[3] = grahamVRFootstepSounds.metalFootstepSounds;
					audioClipArray[4] = grahamVRFootstepSounds.groundFootstepSounds;
					audioClipArray[5] = grahamVRFootstepSounds.woodFootstepSounds;
					if (audioClipArray.Length < 1) {
						num = local;
					} else {
						var local2 = 0;
						var local3 = local;
						var num4 = audioClipArray.Length & 0xFFFFFFFF;
						while (true) {
							GrahamVRNetworkSounds.Add(audioClipArray[local2]);
							if (local2 + 1 < (int)audioClipArray.Length) {
								local2++;
								num4 = audioClipArray.Length;
								continue;
							}
							break;
						}
						num = local3;
					}
					if (num + 1 < objectsByType.Length) {
						local = num + 1;
						continue;
					}
					break;
				}
			}
			var objectsByType2 = Object.FindObjectsByType<GrahamVR.GrahamVRImpactSound>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			if (objectsByType2.Length < 1) return;
			var local4 = 0;
			int num2;
			int num3;
			while (true) {
				var grahamVRImpactSound = objectsByType2[(int)local4];
				GrahamVRNetworkSounds.Add(grahamVRImpactSound.audioClips);
				var surfaceClipsArray = new GrahamVR.GrahamVRImpactSound.SurfaceClips[] { grahamVRImpactSound.defaultSurface, grahamVRImpactSound.solid, grahamVRImpactSound.wood, grahamVRImpactSound.metal, grahamVRImpactSound.glass, grahamVRImpactSound.plastic };
				if (surfaceClipsArray.Length < 1) {
					num3 = local4;
				} else {
					var local5 = 0;
					var local6 = local4;
					var num5 = surfaceClipsArray.Length & 0xFFFFFFFF;
					while (true) {
						var surfaceClips = surfaceClipsArray[local5];
						if (surfaceClips == null) {
							num2 = (int)num5;
						} else {
							GrahamVRNetworkSounds.Add(surfaceClips.light);
							GrahamVRNetworkSounds.Add(surfaceClips.medium);
							GrahamVRNetworkSounds.Add(surfaceClips.heavy);
							num2 = surfaceClipsArray.Length;
						}
						if (local5 + 1 < (int)num2) {
							local5++;
							num5 = num2;
							continue;
						}
						break;
					}
					num3 = local6;
				}
				if (num3 + 1 < objectsByType2.Length) {
					local4 = num3 + 1;
					continue;
				}
				break;
			}
		}

		private static void Add(AudioClip[] set)
		{
			// Rebuilt from native code (token 0x06000A1F, RVA 0x2FB83DC)
			if (set == null) return;
			if (set.Length < 1) return;
			var local = 0;
			var num = set.Length & 0xFFFFFFFF;
			while (true) {
				var audioClip = set[local];
				if (audioClip != null) {
					if (!GrahamVRNetworkSounds.clips.ContainsKey(audioClip.name)) {
						GrahamVRNetworkSounds.clips[audioClip.name] = audioClip;
					}
				}
				if (local + 1 < (int)set.Length) {
					local++;
					num = set.Length;
					continue;
				}
				break;
			}
		}

		public GrahamVRNetworkSounds()
		{
			// Rebuilt from native code (token 0x06000A20, RVA 0x2FB8538)
			feetMaxDistance = 14f; handsMaxDistance = 18f;
		}
	}
}
