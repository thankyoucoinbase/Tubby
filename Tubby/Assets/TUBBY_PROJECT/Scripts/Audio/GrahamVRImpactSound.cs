using System;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR
{
	public class GrahamVRImpactSound : MonoBehaviour
	{
		[Serializable]
		public class SurfaceClips
		{
			public AudioClip[] light;

			public AudioClip[] medium;

			public AudioClip[] heavy;

			public bool HasAny
			{
				get
				{
					// Rebuilt from native code (token 0x06000018, RVA 0x2F3F524)
					return (light != null && light.Length != 0) || (medium != null && medium.Length != 0) || (heavy != null && heavy.Length != 0);
				}
			}

			public AudioClip Pick(float strength01)
			{
				// Rebuilt from native code (token 0x06000019, RVA 0x2F3F67C)
				var clips = strength01 > 0.66f ? heavy : strength01 > 0.33f ? medium : light;
				if (clips == null || clips.Length == 0)
				{
					clips = medium != null && medium.Length != 0 ? medium : light != null && light.Length != 0 ? light : heavy;
				}
				if (clips == null || clips.Length == 0) return null;
				return clips[UnityEngine.Random.Range(0, clips.Length)];
			}
		}

		public enum Hand
		{
			Auto = 0,
			Left = 1,
			Right = 2
		}

		public AudioSource audioSource;

		public AudioClip[] audioClips;

		public Rigidbody rb;

		public float maxVolume;

		public float minVolume;

		public float maxVelocity;

		public float cooldown;

		public LayerMask collisionLayers;

		[Header("Realistic hits (Tubby VR)")]
		public bool useSurfaceSounds;

		public float minVelocity;

		public Vector2 pitchRange;

		public SurfaceClips defaultSurface;

		public SurfaceClips wood;

		public SurfaceClips metal;

		public SurfaceClips glass;

		public SurfaceClips plastic;

		public SurfaceClips solid;

		[Header("Vibration (Tubby VR)")]
		public bool haptics;

		public Hand hand;

		[Range(0f, 1f)]
		public float hapticIntensity;

		public float hapticDuration;

		public bool scaleHapticsWithSpeed;

		private InputDevice hapticDevice;

		private Hand resolvedHand;

		private float dwz;

		private Vector3 dxa;

		private void Start()
		{
			// Rebuilt from native code (token 0x06000010, RVA 0x2F3EC34)
			if (audioSource == null) {
				audioSource = GetComponent<AudioSource>();
			}
			if (rb == null) {
				rb = GetComponentInParent<Rigidbody>();
			}
			if (!(bool)audioSource) return;
			audioSource.playOnAwake = false;
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x06000011, RVA 0x2F3ED7C)
			if (!(bool)rb) return;
			dxa = rb.linearVelocity;
		}

		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x06000012, RVA 0x2F3EDFC)
			if (!other) return;
			var go = other.gameObject;
			if (!go) return;
			if (Time.unscaledTime < GrahamVR.Networking.GrahamVRPokeButton.HandOnUiUntil) return;
			if (((collisionLayers.value >> go.layer) & 1) == 0) return;
			sk(other);
		}

		private SurfaceClips SurfaceFor(Collider other)
		{
			// Rebuilt from native code (token 0x06000013, RVA 0x2F3F238)
			var tag = other.tag;
			if (tag == "Untagged" && other.attachedRigidbody != null) tag = other.attachedRigidbody.tag;
			SurfaceClips clips;
			switch (tag)
			{
				case "Wood":
					clips = wood;
					break;
				case "Metal":
					clips = metal;
					break;
				case "Glass":
					clips = glass;
					break;
				case "Plastic":
					clips = plastic;
					break;
				case "Concrete":
				case "Ground":
				case "Carpet":
				case "Snow":
					clips = solid;
					break;
				default:
					return defaultSurface;
			}
			return clips != null && clips.HasAny ? clips : defaultSurface;
		}

		private void sk(Collider other)
		{
			// Rebuilt from native code (token 0x06000014, RVA 0x2F3EF38)
			if (Time.time < dwz + cooldown) return;
			if (useSurfaceSounds && dxa.magnitude < minVelocity) return;
			var strength = maxVelocity > 0f ? Mathf.Clamp01(dxa.magnitude / maxVelocity) : 1f;
			var volume = Mathf.Clamp(dxa.magnitude / Mathf.Max(maxVelocity, 0.0001f), minVolume, maxVolume);
			Buzz(strength);
			AudioClip clip = null;
			if (useSurfaceSounds)
			{
				var surface = SurfaceFor(other);
				if (surface != null && surface.HasAny) clip = surface.Pick(strength);
			}
			if (clip == null)
			{
				if (audioClips == null || audioClips.Length == 0)
				{
					Debug.LogWarning("ImpactSound: no audio clips assigned.", this);
					return;
				}
				clip = audioClips[UnityEngine.Random.Range(0, audioClips.Length)];
			}
			if (!audioSource) return;
			audioSource.pitch = UnityEngine.Random.Range(pitchRange.x, pitchRange.y);
			audioSource.PlayOneShot(clip, volume);
			dwz = Time.time;
			GrahamVR.Networking.GrahamVRNetworkSounds.Send(ResolveHand() == Hand.Left ? GrahamVR.Networking.GrahamVRNetworkSounds.Kind.LeftHand : GrahamVR.Networking.GrahamVRNetworkSounds.Kind.RightHand, clip, volume * audioSource.volume, audioSource.pitch);
		}

		private void Buzz(float strength01)
		{
			// Rebuilt from native code (token 0x06000015, RVA 0x2F3F56C)
			if (!haptics) return;
			if (hapticIntensity <= 0f) return;
			if (hapticDuration <= 0f) return;
			if (!hapticDevice.isValid) hapticDevice = InputDevices.GetDeviceAtXRNode(ResolveHand() == Hand.Left ? XRNode.LeftHand : XRNode.RightHand);
			if (!hapticDevice.isValid) return;
			if (!hapticDevice.TryGetHapticCapabilities(out var caps)) return;
			if (!caps.supportsImpulse) return;
			var amplitude = scaleHapticsWithSpeed ? Mathf.Lerp(0.6f, 1.2f, strength01) * hapticIntensity : hapticIntensity;
			hapticDevice.SendHapticImpulse(0u, Mathf.Clamp01(amplitude), hapticDuration);
		}

		private Hand ResolveHand()
		{
			// Rebuilt from native code (token 0x06000016, RVA 0x2F3F728)
			if (hand != Hand.Auto) return hand;
			if (resolvedHand != Hand.Auto) return resolvedHand;
			resolvedHand = Hand.Right;
			for (var t = transform; t != null; t = t.parent)
			{
				var n = t.name.ToLowerInvariant();
				if (n.StartsWith("lhand") || n.StartsWith("left") || n.Contains("lefthand") || n.Contains("left hand")) return resolvedHand = Hand.Left;
				if (n.StartsWith("rhand") || n.StartsWith("right") || n.Contains("righthand") || n.Contains("right hand")) return resolvedHand = Hand.Right;
			}
			return resolvedHand;
		}

		public GrahamVRImpactSound()
		{
			// Rebuilt from native code (token 0x06000017, RVA 0x2F3F960)
			minVelocity = 0.35f;
			useSurfaceSounds = true;
			haptics = true;
			pitchRange = new Vector2(0.92f, 1.08f);
			hapticIntensity = 0.5f; hapticDuration = 0.1f;
			scaleHapticsWithSpeed = true;
		}
	}
}
