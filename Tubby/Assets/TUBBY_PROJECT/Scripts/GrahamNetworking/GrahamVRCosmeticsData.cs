using System;

namespace GrahamVR.Networking
{
	[Serializable]
	public class GrahamVRCosmeticsData
	{
		public string Head;

		public string Face;

		public string Body;

		public string LeftHand;

		public string RightHand;

		public string Eye;

		public string Skin;

		public string NameTag;

		public string Character;

		public string Get(string slotName)
		{
			// Rebuilt from native code (token 0x060008C4, RVA 0x2F9EAF8)
			if (String.IsNullOrEmpty(slotName)) {
				return null;
			}
			switch (slotName.Trim().ToLowerInvariant()) {
			case "head":
				return Head;
			case "face":
				return Face;
			case "body":
				return Body;
			case "lefthand":
				return LeftHand;
			case "righthand":
				return RightHand;
			case "eye":
				return Eye;
			case "skin":
				return Skin;
			case "nametag":
				return NameTag;
			case "character":
				return Character;
			default:
				return null;
			}
		}

		public void Set(CosmeticType type, string value)
		{
			// Rebuilt from native code (token 0x060008C5, RVA 0x2F9F77C)
			ref string grahamVRCosmeticsData = ref RightHand;
			if (type > CosmeticType.LeftHand) {
				if (type <= CosmeticType.Eye) {
					if (type == CosmeticType.RightHand) {
						grahamVRCosmeticsData = ref RightHand;
					} else {
						if (type != CosmeticType.Eye) return;
						grahamVRCosmeticsData = ref Eye;
					}
				} else if (type == CosmeticType.Skin) {
					grahamVRCosmeticsData = ref Skin;
				} else if (type == CosmeticType.NameTag) {
					grahamVRCosmeticsData = ref NameTag;
				} else {
					if (type != CosmeticType.Character) return;
					grahamVRCosmeticsData = ref Character;
				}
			} else if (type <= CosmeticType.Face) {
				if (type == CosmeticType.Head) {
					grahamVRCosmeticsData = ref Head;
				} else {
					if (type != CosmeticType.Face) return;
					grahamVRCosmeticsData = ref Face;
				}
			} else if (type == CosmeticType.Body) {
				grahamVRCosmeticsData = ref Body;
			} else if (type == CosmeticType.BothHands) {
				LeftHand = value;
				grahamVRCosmeticsData = ref RightHand;
			} else {
				if (type != CosmeticType.LeftHand) return;
				grahamVRCosmeticsData = ref LeftHand;
			}
			grahamVRCosmeticsData = value;
		}
	}
}
