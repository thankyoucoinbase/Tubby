using UnityEngine;

namespace GrahamVR.Networking
{
	public static class GrahamVRVoiceRange
	{
		public const float BtmMaxDistance = 22f;

		public static void Apply(AudioSource voice)
		{
			// Rebuilt from native code (token 0x06000B50, RVA 0x2FC9938)
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			if (voice == null || manager == null || manager.DefaultQueue != "BTM")
			{
				return;
			}
			voice.spatialBlend = 1f;
			voice.minDistance = 1f;
			voice.maxDistance = BtmMaxDistance;
			voice.rolloffMode = AudioRolloffMode.Custom;
			AnimationCurve curve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(2f / BtmMaxDistance, 1f), new Keyframe(6f / BtmMaxDistance, 0.55f), new Keyframe(12f / BtmMaxDistance, 0.2f), new Keyframe(18f / BtmMaxDistance, 0.04f), new Keyframe(1f, 0f));
			for (int i = 0; i < curve.length; i++)
			{
				Keyframe key = curve[i];
				if (i != 0)
				{
					key.inTangent = (key.value - curve[i - 1].value) / (key.time - curve[i - 1].time);
				}
				if (i < curve.length - 1)
				{
					key.outTangent = (curve[i + 1].value - key.value) / (curve[i + 1].time - key.time);
				}
				curve.MoveKey(i, key);
			}
			voice.SetCustomCurve(AudioSourceCurveType.CustomRolloff, curve);
		}
	}
}
