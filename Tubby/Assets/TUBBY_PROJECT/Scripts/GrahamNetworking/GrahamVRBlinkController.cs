using System.Collections;
using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRBlinkController : MonoBehaviour
	{
		public SkinnedMeshRenderer thisSmr;

		public string blinkBlendShapeName;

		public float minBlinkDelay;

		public float maxBlinkDelay;

		public float blinkDuration;

		public AnimationCurve blinkCurve;

		private int blinkIndex;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060008A6, RVA 0x2F9CB3C)
			if (thisSmr == null) return;
			if (thisSmr.sharedMesh != null) {
				var blendShapeIndex = thisSmr.sharedMesh.GetBlendShapeIndex(blinkBlendShapeName);
				blinkIndex = blendShapeIndex;
				if (blendShapeIndex < 0) {
					var text = "[BlinkController] Blend shape \"" + blinkBlendShapeName + "\" not found on " + thisSmr.name;
					Debug.LogWarning(text, this);
					return;
				}
				StartCoroutine(BlinkLoop());
			}
		}

		private IEnumerator BlinkLoop()
		{
			// Rebuilt from native code (token 0x060008A7, RVA 0x2F9CCC8; MoveNext 0x2F9CF24)
			while (true) {
				yield return new WaitForSeconds(Random.Range(minBlinkDelay, maxBlinkDelay));
				for (float t = 0f; t < blinkDuration; t += Time.deltaTime) {
					thisSmr.SetBlendShapeWeight(blinkIndex, blinkCurve.Evaluate(t / blinkDuration) * 100f);
					yield return null;
				}
				thisSmr.SetBlendShapeWeight(blinkIndex, 0f);
			}
		}

		public GrahamVRBlinkController()
		{
			// Rebuilt from native code (token 0x060008A8, RVA 0x2F9CD5C)
			blinkBlendShapeName = "Blink";
			minBlinkDelay = 1.3f;
			maxBlinkDelay = 4f;
			blinkDuration = 0.2f;
			blinkCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));
			blinkIndex = -1;
		}
	}
}
