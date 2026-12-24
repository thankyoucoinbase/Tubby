using UnityEngine;
using UnityEngine.Audio;

namespace GrahamVR
{
	[CreateAssetMenu(menuName = "Tubby/UI Sound Settings", fileName = "UISound")]
	public class GrahamVRUISound : ScriptableObject
	{
		public AudioClip clip;

		[Range(0f, 1f)]
		public float volume;

		public Vector2 pitchRange;

		public AudioMixerGroup mixerGroup;

		[Range(0f, 1f)]
		public float spatialBlend;

		private static GrahamVRUISound settings;

		private static bool loaded;

		private static AudioSource[] pool;

		private static int next;

		private static GrahamVRUISound Settings
		{
			get
			{
				// Rebuilt from native code (token 0x06000021, RVA 0x2F40120)
				if (!GrahamVRUISound.loaded) {
					GrahamVRUISound.settings = UnityEngine.Resources.Load<GrahamVRUISound>("UISound");
					GrahamVRUISound.loaded = true;
				}
				return GrahamVRUISound.settings;
			}
		}

		public static void Play(Vector3 at)
		{
			// Rebuilt from native code (token 0x06000022, RVA 0x2F401D0)
			GrahamVRUISound s = Settings;
			if (!s || !s.clip) return;
			if (pool == null || pool[0] == null) {
				GameObject root = new GameObject("UI Sound");
				DontDestroyOnLoad(root);
				pool = new AudioSource[4];
				for (int i = 0; i < pool.Length; i++) {
					GameObject voice = new GameObject("Voice " + i.ToString());
					voice.transform.SetParent(root.transform, false);
					AudioSource source = voice.AddComponent<AudioSource>();
					source.playOnAwake = false;
					source.rolloffMode = AudioRolloffMode.Linear;
					source.minDistance = 1.5f;
					source.maxDistance = 12f;
					source.dopplerLevel = 0f;
					pool[i] = source;
				}
			}
			AudioSource player = pool[next];
			next = (next + 1) % pool.Length;
			player.transform.position = at;
			player.spatialBlend = s.spatialBlend;
			player.outputAudioMixerGroup = s.mixerGroup;
			player.pitch = Random.Range(s.pitchRange.x, s.pitchRange.y);
			player.PlayOneShot(s.clip, s.volume);
		}

		public GrahamVRUISound()
		{
			// Rebuilt from native code (token 0x06000023, RVA 0x2F405BC)
			volume = 0.8f;
			pitchRange = new Vector2(0.97f, 1.03f);
			spatialBlend = 0.6f;
		}
	}
}
