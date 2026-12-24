using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace GrahamVR.BTM
{
	public static class GrahamVRBtmMonsterVoice
	{
		public const string MixerPath = "BTM/BtmMonsterVoice";

		public const string FallbackGroup = "Monster";

		public const string PreyGroup = "Prey";

		private static AudioMixer mixer;

		private static bool loaded;

		public static AudioMixerGroup GroupFor(string monsterId)
		{
			// Rebuilt from native code (token 0x06000E63, RVA 0x3023CB4)
			if (GrahamVRBtmMonsterVoice.loaded) {
			} else {
				GrahamVRBtmMonsterVoice.loaded = true;
				GrahamVRBtmMonsterVoice.mixer = UnityEngine.Resources.Load<AudioMixer>("BTM/BtmMonsterVoice");
			}
			AudioMixerGroup audioMixerGroup;
			if (!(bool)GrahamVRBtmMonsterVoice.mixer) {
				audioMixerGroup = null;
				return audioMixerGroup;
			}
			var audioMixerGroup2 = GrahamVRBtmMonsterVoice.Find(monsterId);
			if ((object)audioMixerGroup2 == null) {
				return GrahamVRBtmMonsterVoice.Find("Monster");
			}
			audioMixerGroup = audioMixerGroup2;
			return audioMixerGroup;
		}

		private static AudioMixerGroup Find(string name)
		{
			// Rebuilt from native code (token 0x06000E64, RVA 0x3023DD4)
			AudioMixerGroup audioMixerGroup;
			if (System.String.IsNullOrEmpty(name)) {
				audioMixerGroup = null;
				return audioMixerGroup;
			}
			var matchingGroups = GrahamVRBtmMonsterVoice.mixer.FindMatchingGroups(name);
			if (!(matchingGroups.Length < 1)) {
				var local = 0;
				var num = matchingGroups.Length & 0xFFFFFFFF;
				while (true) {
					var audioMixerGroup2 = matchingGroups[local];
					if ((bool)audioMixerGroup2) {
						if (System.String.Equals(audioMixerGroup2.name, name, System.StringComparison.OrdinalIgnoreCase)) {
							audioMixerGroup = audioMixerGroup2;
							return audioMixerGroup;
						}
					}
					if (local + 1 < (int)matchingGroups.Length) {
						local++;
						num = matchingGroups.Length;
						continue;
					}
					break;
				}
			}
			audioMixerGroup = null;
			return audioMixerGroup;
		}

		public static void Apply(Transform playerRoot, string monsterId, List<KeyValuePair<AudioSource, AudioMixerGroup>> remembered)
		{
			// Rebuilt from native code (token 0x06000E65, RVA 0x3023EF8)
			AudioMixerGroup group = GroupFor(monsterId);
			if (!group || !playerRoot) {
				return;
			}
			foreach (Photon.Voice.Unity.Speaker speaker in playerRoot.GetComponentsInChildren<Photon.Voice.Unity.Speaker>(true)) {
				AudioSource source = speaker.GetComponent<AudioSource>();
				if (!source || source.outputAudioMixerGroup == group) {
					continue;
				}
				remembered.Add(new KeyValuePair<AudioSource, AudioMixerGroup>(source, source.outputAudioMixerGroup));
				source.outputAudioMixerGroup = group;
			}
		}

		public static void Restore(List<KeyValuePair<AudioSource, AudioMixerGroup>> remembered)
		{
			// Rebuilt from native code (token 0x06000E66, RVA 0x3024160)
			foreach (KeyValuePair<AudioSource, AudioMixerGroup> kv in remembered) {
				if (kv.Key) {
					kv.Key.outputAudioMixerGroup = kv.Value;
				}
			}
			remembered.Clear();
		}
	}
}
