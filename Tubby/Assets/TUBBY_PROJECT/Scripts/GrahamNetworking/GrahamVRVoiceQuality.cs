using POpusCodec.Enums;
using Photon.Voice;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrahamVR.Networking
{
	public static class GrahamVRVoiceQuality
	{
		public const SamplingRate Sampling = SamplingRate.Sampling48000;

		public const OpusCodec.FrameDuration Frame = OpusCodec.FrameDuration.Frame40ms;

		public const int Bitrate = 48000;

		public const float DetectionThreshold = 0.01f;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Listen()
		{
			// Rebuilt from native code (token 0x06000B4D, RVA 0x2FC970C)
			SceneManager.sceneLoaded -= GrahamVRVoiceQuality.OnScene;
			SceneManager.sceneLoaded += GrahamVRVoiceQuality.OnScene;
		}

		private static void OnScene(Scene scene, LoadSceneMode mode)
		{
			// Rebuilt from native code (token 0x06000B4E, RVA 0x2FC97D4)
			GrahamVRVoiceQuality.Apply();
		}

		public static void Apply()
		{
			// Rebuilt from native code (token 0x06000B4F, RVA 0x2FC97D8)
			var objectsByType = Object.FindObjectsByType<Photon.Voice.Unity.Recorder>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			for (int local = 0; local < objectsByType.Length; local++) {
				var recorder = objectsByType[(int)local];
				if (!(recorder.SamplingRate == SamplingRate.Sampling48000)) {
					recorder.SamplingRate = SamplingRate.Sampling48000;
				}
				if (!(recorder.FrameDuration == OpusCodec.FrameDuration.Frame40ms)) {
					recorder.FrameDuration = OpusCodec.FrameDuration.Frame40ms;
				}
				if (!(recorder.Bitrate == 48000)) {
					recorder.Bitrate = 48000;
				}
				if (!recorder.VoiceDetection) {
					recorder.VoiceDetectionThreshold = 0.01f;
					recorder.VoiceDetectionDelayMs = 500;
					recorder.VoiceDetection = true;
				}
			}
		}
	}
}
