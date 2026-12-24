using GrahamVR.Company;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRTalk : MonoBehaviourPun
	{
		[Header("Skinned Mesh Renderer")]
		public SkinnedMeshRenderer skinnedMeshRenderer;

		public string blendShapeName;

		public int blendShapeIndex;

		[Header("Audio Adjustments")]
		public float maxBlendShapeValue;

		public float volumeSensitivity;

		[Header("Audio Source")]
		public AudioSource audioSource;

		[Header("Music")]
		public bool keepPlaying;

		private readonly float[] samples;

		private float currentBlendShapeValue;

		private float average;

		private float peak;

		private const float MaxDistanceSqr = 15f;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000230, RVA 0x310CF74)
			if (audioSource == null) {
				audioSource = GetComponent<AudioSource>();
			}
			if (skinnedMeshRenderer == null) {
				skinnedMeshRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
			}
			if (skinnedMeshRenderer != null) {
				if (skinnedMeshRenderer.sharedMesh != null) {
					if (!System.String.IsNullOrEmpty(blendShapeName)) {
						var blendShapeIndex2 = skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex(blendShapeName);
						if (blendShapeIndex2 < 0) {
							Debug.LogWarning("[Graham Talk] No blend shape named \"" + blendShapeName + "\" on " + skinnedMeshRenderer.name, this);
						} else {
							blendShapeIndex = blendShapeIndex2;
						}
					}
				}
			}
			StartMusic();
		}

		private void StartMusic()
		{
			// Rebuilt from native code (token 0x06000231, RVA 0x310D1B0)
			if (!keepPlaying) return;
			if (audioSource == null) return;
			if (audioSource.clip == null) return;
			if (!audioSource.isPlaying) {
				audioSource.loop = true;
				audioSource.Play();
			}
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000232, RVA 0x310D2A0)
			if (audioSource == null || audioSource.clip == null || skinnedMeshRenderer == null) return;
			if (keepPlaying && !audioSource.isPlaying && audioSource.isActiveAndEnabled && Application.isFocused) {
				StartMusic();
			}
			Transform listener = GrahamVRLocalPlayer.Head != null ? GrahamVRLocalPlayer.Head : (Camera.main != null ? Camera.main.transform : null);
			float target = 0f;
			if (listener != null && (listener.position - transform.position).sqrMagnitude < MaxDistanceSqr) {
				if (audioSource.isPlaying) {
					AudioClip clip = audioSource.clip;
					if (clip.GetData(samples, Mathf.Clamp(audioSource.timeSamples, 0, Mathf.Max(clip.samples - 1, 0)))) {
						float loudness = Loudness(samples);
						average = Mathf.Lerp(average, loudness, Time.deltaTime * 1.5f);
						peak = Mathf.Max(peak * Mathf.Exp(Time.deltaTime * -0.4f), loudness, 0.0001f);
						float floor = average * 0.6f;
						float level = floor == peak ? 0f : Mathf.Clamp01((loudness - floor) / (peak - floor));
						target = maxBlendShapeValue * (level * Mathf.Clamp01(level * volumeSensitivity * 100f));
					}
				}
			} else if (currentBlendShapeValue < 0.01f) {
				return;
			}
			float speed = target > currentBlendShapeValue ? 22f : 12f;
			currentBlendShapeValue = Mathf.Lerp(currentBlendShapeValue, target, 1f - Mathf.Exp(-(speed * Time.deltaTime)));
			skinnedMeshRenderer.SetBlendShapeWeight(blendShapeIndex, currentBlendShapeValue);
		}

		private static float Loudness(float[] soundSamples)
		{
			// Rebuilt from native code (token 0x06000233, RVA 0x310D764)
			float sum = 0f;
			foreach (float sample in soundSamples) {
				sum += sample * sample;
			}
			return Mathf.Sqrt(sum / soundSamples.Length);
		}

		public GrahamVRTalk()
		{
			// Rebuilt from native code (token 0x06000234, RVA 0x310D7C0)
			blendShapeName = "Mouth";
			keepPlaying = true;
			maxBlendShapeValue = 100f; volumeSensitivity = 1f;
			samples = new float[0x400];
		}
	}
}
