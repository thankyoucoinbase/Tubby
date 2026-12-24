using UnityEngine;

namespace GrahamVR
{
	public class GrahamVROfflineRigColourLoader : MonoBehaviour
	{
		private const float PollInterval = 0.25f;

		private Renderer _renderer;

		private string _lastJson;

		private float _nextPoll;

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600026D, RVA 0x3114FA8)
			_renderer = GetComponent<Renderer>();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600026E, RVA 0x3115000)
			if (_renderer == null) return;
			if (Time.unscaledTime < _nextPoll) return;
			_nextPoll = Time.unscaledTime + 0.25f;
			var string2 = PlayerPrefs.GetString("Colour", string.Empty);
			if (System.String.IsNullOrEmpty(string2)) return;
			if (string2 == _lastJson) return;
			_lastJson = string2;
			var color = JsonUtility.FromJson<Color>(string2);
			var materials = _renderer.materials;
			if (materials.Length < 1) return;
			var local = 0;
			var num = materials.Length & 0xFFFFFFFF;
			while (true) {
				var material = materials[local];
				if (material != null) {
					if (material.HasProperty("_ColorMap")) {
						material.color = color;
					}
				}
				if (local + 1 < (int)materials.Length) {
					local++;
					num = materials.Length;
					continue;
				}
				break;
			}
		}
	}
}
