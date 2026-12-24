using System.Collections.Generic;

namespace GrahamVR.Networking
{
	public static class GrahamVRValueSaver
	{
		public static void SaveDictionary(string location, Dictionary<string, string> value)
		{
			// Rebuilt from native code (token 0x06000B4B, RVA 0x2FC9400)
			UnityEngine.PlayerPrefs.SetString(location, System.String.Join(",", value.Keys));
			foreach (var current in value) {
				var value2 = current.Value;
				UnityEngine.PlayerPrefs.SetString(location + current.Key, (value2 == null ? "" : value2));
			}
		}

		public static Dictionary<string, string> GetDictionary(string location)
		{
			// Rebuilt from native code (token 0x06000B4C, RVA 0x2FC95DC)
			var dictionary = new Dictionary<string, string>();
			var array = UnityEngine.PlayerPrefs.GetString(location).Split(',', System.StringSplitOptions.None);
			for (int local = 0; local < array.Length; local++) {
				var text = array[(int)local];
				if (!(text.Length < 1)) {
					dictionary[text] = UnityEngine.PlayerPrefs.GetString(location + text);
				}
			}
			return dictionary;
		}
	}
}
