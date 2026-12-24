using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRJawMovement : MonoBehaviour
	{
		[Header("Audio Settings")]
		public AudioSource audioSource;

		public float sensitivity;

		[Header("Jaw Bone Rotation (Optional)")]
		public GameObject jaw;

		public float minRotation;

		public float maxRotation;

		[Header("Blend Shape Settings")]
		public SkinnedMeshRenderer skinnedMesh;

		public string blendShapeName;

		public float maxBlendWeight;

		private readonly float[] samples;

		private int blendShapeIndex;

		private bool silent;

		private void Start()
		{
			// Rebuilt from native code (token 0x0600092B, RVA 0x2FA4208)
			if (skinnedMesh == null) return;
			if (skinnedMesh.sharedMesh == null) return;
			var blendShapeIndex2 = skinnedMesh.sharedMesh.GetBlendShapeIndex(blendShapeName);
			blendShapeIndex = blendShapeIndex2;
			if (blendShapeIndex2 < 0) {
				var text = "[JawMovement] Blend shape \"" + blendShapeName + "\" not found on " + skinnedMesh.name;
				Debug.LogWarning(text, this);
			}
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600092C, RVA 0x2FA4374)
			if (audioSource == null) return;
			if (!audioSource.isPlaying) {
				if (!silent) {
					silent = true;
					Apply(0f);
				}
				return;
			}
			silent = false;
			audioSource.GetOutputData(samples, 0);
			float sum = 0f;
			foreach (float sample in samples) {
				sum += Mathf.Abs(sample);
			}
			Apply(Mathf.Clamp01(sum / samples.Length * sensitivity));
		}

		private void Apply(float v)
		{
			// Rebuilt from native code (token 0x0600092D, RVA 0x2FA44A8)
			if (jaw != null) {
				jaw.transform.localRotation = Quaternion.Euler(minRotation + (v < 0 ? 0 : (v > 1f ? 1f : v)) * (maxRotation - minRotation), 0f, 0f);
			}
			if (skinnedMesh == null) return;
			if (blendShapeIndex < 0) return;
			skinnedMesh.SetBlendShapeWeight(blendShapeIndex, (v < 0 ? 0 : (v > 1f ? 1f : v)) * maxBlendWeight + 0);
		}

		public GrahamVRJawMovement()
		{
			// Rebuilt from native code (token 0x0600092E, RVA 0x2FA45F8)
			sensitivity = 5f;
			maxRotation = 60f;
			blendShapeName = "Mouth";
			maxBlendWeight = 100f;
			samples = new float[0x100];
			blendShapeIndex = -1;
		}
	}
}
