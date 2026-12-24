using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace GrahamVR.Company
{
	public class GrahamVRMenuAvatars
	{
		private const int Size = 128;

		private const float RetrySeconds = 60f;

		private readonly MonoBehaviour host;

		private readonly Dictionary<string, Sprite> cache;

		private readonly Dictionary<string, float> waiting;

		public GrahamVRMenuAvatars(MonoBehaviour host)
		{
			// Rebuilt from native code (token 0x0600141B, RVA 0x30AB160)
			cache = new Dictionary<string, Sprite>();
			waiting = new Dictionary<string, float>();
			this.host = host;
		}

		public Sprite Get(string url)
		{
			// Rebuilt from native code (token 0x0600141C, RVA 0x30AB250)
			Sprite sprite;
			var num = 0f;
			if (String.IsNullOrEmpty(url)) {
				sprite = null;
				return sprite;
			}
			Sprite sprite2 = default;
			if (!cache.TryGetValue(url, out sprite2)) {
				if (waiting.TryGetValue(url, out num)) {
					if (Time.unscaledTime < num) {
						sprite = null;
						return sprite;
					}
				}
				waiting[url] = float.MaxValue;
				host.StartCoroutine(Download(url));
				sprite = null;
				return sprite;
			}
			sprite = sprite2;
			return sprite;
		}

		private IEnumerator Download(string url)
		{
			// Rebuilt from native code (token 0x0600141D, RVA 0x30AB384; iterator 0x06001422, RVA 0x30AB988)
			using (var request = UnityWebRequestTexture.GetTexture(url, false)) {
				request.timeout = 15;
				yield return request.SendWebRequest();
				if (request.result != UnityWebRequest.Result.Success) {
					waiting[url] = Time.unscaledTime + RetrySeconds;
					Debug.LogWarning("[GrahamMenu] Couldn't download a profile picture: " + request.error);
					yield break;
				}
				var content = DownloadHandlerTexture.GetContent(request);
				var circle = MakeCircle(content);
				UnityEngine.Object.Destroy(content);
				cache[url] = Sprite.Create(circle, new Rect(0f, 0f, Size, Size), new Vector2(0.5f, 0.5f), 100f);
				waiting.Remove(url);
			}
		}

		private static Texture2D MakeCircle(Texture2D source)
		{
			// Rebuilt from native code (token 0x0600141E, RVA 0x30AB434)
			var side = Mathf.Min(source.width, source.height);
			var u0 = (source.width - side) / 2f / source.width;
			var v0 = (source.height - side) / 2f / source.height;
			var us = (float)side / source.width;
			var vs = (float)side / source.height;
			var pixels = new Color32[Size * Size];
			for (var y = 0; y < Size; y++) {
				var v = v0 + vs * ((y + 0.5f) / Size);
				var dy = y + 0.5f - 64f;
				for (var x = 0; x < Size; x++) {
					var c = source.GetPixelBilinear(u0 + us * ((x + 0.5f) / Size), v);
					var dx = x + 0.5f - 64f;
					var alpha = Mathf.Clamp01(63f - Mathf.Sqrt(dy * dy + dx * dx) + 0.5f) * c.a;
					pixels[y * Size + x] = new Color(c.r, c.g, c.b, alpha);
				}
			}
			var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) {
				name = "GrahamMenu Avatar",
				wrapMode = TextureWrapMode.Clamp,
				filterMode = FilterMode.Bilinear
			};
			texture.SetPixels32(pixels);
			texture.Apply(false, true);
			return texture;
		}

		public void Clear()
		{
			// Rebuilt from native code (token 0x0600141F, RVA 0x30AB738)
			foreach (var current in cache.Values) {
				if (current == null) {
					continue;
				}
				UnityEngine.Object.Destroy(current.texture);
				UnityEngine.Object.Destroy(current);
			}
			cache.Clear();
			waiting.Clear();
		}
	}
}
