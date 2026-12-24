using UnityEngine;

namespace GrahamVR.Networking
{
	public static class GrahamVRAntennaColour
	{
		private static bool InHue(string id, float h)
		{
			// Rebuilt from native code (token 0x06000881, RVA 0x2F9A544)
			float local;
			bool num;
			if (id != "TinkyWinky") {
				if (id != "Dipsy") {
					if (id != "LaaLaa") {
						num = (h > 0.955f) | ((h < 0.045f) | !(id == "Po"));
						return num;
					}
					if (h >= 0.11f) {
						num = h < 0.2f;
						return num;
					}
					num = false;
					return num;
				}
				if (!(h >= 0.2f)) {
					num = false;
					return num;
				}
				local = 0.46f;
			} else {
				if (!(h >= 0.69f)) {
					num = false;
					return num;
				}
				local = 0.9f;
			}
			num = h <= local;
			return num;
		}

		public static bool IsAntenna(string id)
		{
			// Rebuilt from native code (token 0x06000882, RVA 0x2F9A6B4)
			if (id == "TinkyWinky") {
				return true;
			}
			if (id == "Dipsy") {
				return true;
			}
			if (id != "LaaLaa") {
				return id == "Po";
			}
			return true;
		}

		public static string Needs(string id)
		{
			// Rebuilt from native code (token 0x06000883, RVA 0x2F9A788)
			string text;
			string text2;
			if (id != "TinkyWinky") {
				if (id != "Dipsy") {
					if (id != "LaaLaa") {
						text2 = ((id == "Po") ? "red" : null);
						return text2;
					}
					text = "yellow";
				} else {
					text = "green";
				}
			} else {
				text = "purple";
			}
			text2 = text;
			return text2;
		}

		public static bool Fits(string id, Color fur)
		{
			// Rebuilt from native code (token 0x06000884, RVA 0x2F9A8BC)
			bool flag;
			var num = 0f;
			var num2 = 0f;
			if (!GrahamVRAntennaColour.IsAntenna(id)) {
				flag = true;
			} else {
				Color.RGBToHSV(fur, out var num3, out num, out num2);
				if (!(num >= 0.3f)) {
					flag = false;
				} else if (!(num2 >= 0.2f)) {
					flag = false;
				} else {
					flag = GrahamVRAntennaColour.InHue(id, num3);
				}
			}
			return flag;
		}

		public static bool PlainFur(string skin)
		{
			// Rebuilt from native code (token 0x06000885, RVA 0x2F9A96C)
			if (!System.String.IsNullOrEmpty(skin)) {
				return skin == "Graham";
			}
			return true;
		}

		public static bool Fits(string id, Color fur, string skin)
		{
			// Rebuilt from native code (token 0x06000886, RVA 0x2F9A9D8)
			bool flag;
			if (!GrahamVRAntennaColour.IsAntenna(id)) {
				flag = true;
				return flag;
			}
			if (!GrahamVRAntennaColour.PlainFur(skin)) {
				flag = false;
				return flag;
			}
			return GrahamVRAntennaColour.Fits(id, fur);
		}

		public static string Problem(string id, Color fur, string skin)
		{
			// Rebuilt from native code (token 0x06000887, RVA 0x2F9AA5C)
			string text;
			if (GrahamVRAntennaColour.IsAntenna(id)) {
				if (!GrahamVRAntennaColour.PlainFur(skin)) {
					text = "TAKE OFF YOUR SKIN";
					return text;
				}
				if (!GrahamVRAntennaColour.Fits(id, fur)) {
					return "NEEDS " + GrahamVRAntennaColour.Needs(id).ToUpper() + " FUR";
				}
			}
			text = null;
			return text;
		}

		public static bool FitsMine(string id)
		{
			// Rebuilt from native code (token 0x06000888, RVA 0x2F9AB68)
			string skin;
			var manager = GrahamVRNetworkManager.Manager;
			if (manager != null) {
				if (manager.Cosmetics == null) {
					skin = null;
				} else {
					skin = manager.Cosmetics.Skin;
				}
				return GrahamVRAntennaColour.Fits(id, manager.Colour, skin);
			}
			return true;
		}

		public static string MyProblem(string id)
		{
			// Rebuilt from native code (token 0x06000889, RVA 0x2F9AC68)
			string skin;
			var manager = GrahamVRNetworkManager.Manager;
			if (manager != null) {
				if (manager.Cosmetics == null) {
					skin = null;
				} else {
					skin = manager.Cosmetics.Skin;
				}
				return GrahamVRAntennaColour.Problem(id, manager.Colour, skin);
			}
			return null;
		}
	}
}
