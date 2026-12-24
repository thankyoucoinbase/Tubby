using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace GrahamVR.Scrap
{
	public class GrahamVRScrapRecycler : MonoBehaviour
	{
		public static readonly List<GrahamVRScrapRecycler> All;

		[Header("Sound")]
		public AudioSource audioSource;

		public AudioClip recycleSound;

		public AudioClip[] crunches;

		public int crunchCount;

		public float crunchGap;

		public AudioClip payout;

		[Header("Popup")]
		public Transform popupPoint;

		public TMP_FontAsset font;

		public Color mineColour;

		public Color otherColour;

		public float popupSize;

		public float popupRise;

		public float popupTime;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060006E7, RVA 0x2F6F560)
			GrahamVRScrapRecycler.All.Add(this);
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x060006E8, RVA 0x2F6F634)
			GrahamVRScrapRecycler.All.Remove(this);
		}

		public static GrahamVRScrapRecycler Nearest(Vector3 p)
		{
			// Rebuilt from native code (token 0x060006E9, RVA 0x2F6F6B4)
			float best = float.MaxValue;
			GrahamVRScrapRecycler nearest = null;
			foreach (GrahamVRScrapRecycler recycler in All)
			{
				float d = (recycler.transform.position - p).sqrMagnitude;
				if (d < best)
				{
					best = d;
					nearest = recycler;
				}
			}
			return nearest;
		}

		public void Feed(Collider c)
		{
			// Rebuilt from native code (token 0x060006EA, RVA 0x2F6C1DC)
			GrahamVRScrap grahamVRScrap;
			if (!(bool)c.attachedRigidbody) {
				grahamVRScrap = c.GetComponentInParent<GrahamVRScrap>();
			} else {
				grahamVRScrap = c.attachedRigidbody.GetComponent<GrahamVRScrap>();
			}
			if (!(bool)grahamVRScrap) return;
			if (!grahamVRScrap.Consumed) {
				grahamVRScrap.Recycle(this);
			}
		}

		public void PlayRecycle(GrahamVRScrap s, bool mine)
		{
			// Rebuilt from native code (token 0x060006EB, RVA 0x2F6BE20)
			StartCoroutine(Grind(s.kind, mine));
			var text = s.value.ToString();
			var text2 = "+" + text + (mine ? " SCRAP" : "");
			float b;
			float a;
			float r;
			float g;
			if (!mine) {
				b = otherColour.b;
				a = otherColour.a;
				r = otherColour.r;
				g = otherColour.g;
			} else {
				b = mineColour.b;
				a = mineColour.a;
				r = mineColour.r;
				g = mineColour.g;
			}
			Popup(text2, new Color(r, g, b, a));
		}

		private void PlayAt(AudioClip clip, float pitch, float vol)
		{
			// Rebuilt from native code (token 0x060006EC, RVA 0x2F6FC48)
			var gameObject = new GameObject("Recycle Sound");
			gameObject.transform.position = audioSource.transform.position;
			var audioSource2 = gameObject.AddComponent<AudioSource>();
			audioSource2.clip = clip;
			audioSource2.pitch = pitch;
			audioSource2.volume = audioSource.volume * vol;
			audioSource2.spatialBlend = audioSource.spatialBlend;
			audioSource2.rolloffMode = audioSource.rolloffMode;
			audioSource2.minDistance = audioSource.minDistance;
			audioSource2.maxDistance = audioSource.maxDistance;
			audioSource2.outputAudioMixerGroup = audioSource.outputAudioMixerGroup;
			audioSource2.Play();
			Destroy(gameObject, clip.length / (pitch < 0.1f ? 0.1f : pitch) + 0.1f);
		}

		private IEnumerator Grind(GrahamVRScrap.Kind kind, bool mine)
		{
			// Rebuilt from native code (token 0x060006ED, RVA 0x2F6F88C)
			if (!(bool)audioSource)
			{
				yield break;
			}
			if ((bool)recycleSound)
			{
				audioSource.pitch = 1f;
				float pitch = kind == GrahamVRScrap.Kind.GoldBar ? 0.88f : 1f;
				PlayAt(recycleSound, UnityEngine.Random.Range(0.96f, 1.04f) * pitch, 1f);
				yield return new WaitForSeconds(0.6f);
				if (mine && (bool)payout)
				{
					audioSource.PlayOneShot(payout);
				}
				yield break;
			}
			if (crunches == null || crunches.Length == 0)
			{
				yield break;
			}
			int n = kind == GrahamVRScrap.Kind.GoldBar ? crunchCount + 2 : crunchCount;
			for (int i = 0; i < n; i++)
			{
				audioSource.pitch = UnityEngine.Random.Range(0.62f, 0.85f);
				audioSource.PlayOneShot(crunches[UnityEngine.Random.Range(0, crunches.Length)], UnityEngine.Random.Range(0.7f, 1f));
				yield return new WaitForSeconds(crunchGap * UnityEngine.Random.Range(0.8f, 1.3f));
			}
			if (mine && (bool)payout)
			{
				audioSource.pitch = 1f;
				audioSource.PlayOneShot(payout);
			}
		}

		private void Popup(string text, Color colour)
		{
			// Rebuilt from native code (token 0x060006EE, RVA 0x2F6F914)
			GameObject go = new GameObject("Scrap Popup");
			Vector3 at = (bool)popupPoint ? popupPoint.position : transform.position + Vector3.up * 2f;
			go.transform.position = at + new Vector3(UnityEngine.Random.Range(-0.15f, 0.15f), 0f, UnityEngine.Random.Range(-0.15f, 0.15f));
			TextMeshPro label = go.AddComponent<TextMeshPro>();
			if ((bool)font)
			{
				label.font = font;
			}
			label.text = text;
			label.fontSize = popupSize;
			label.fontStyle = FontStyles.Bold;
			label.alignment = TextAlignmentOptions.Center;
			label.color = colour;
			label.outlineWidth = 0.2f;
			label.outlineColor = new Color32(0, 0, 0, 200);
			label.rectTransform.sizeDelta = new Vector2(3f, 0.6f);
			StartCoroutine(Float(label));
		}

		private IEnumerator Float(TextMeshPro t)
		{
			// Rebuilt from native code (token 0x060006EF, RVA 0x2F6FE9C)
			Vector3 start = t.transform.position;
			float k = 0f;
			while (k < 1f)
			{
				if (!(bool)t)
				{
					yield break;
				}
				float ease = 1f - (1f - k) * (1f - k);
				t.transform.position = start + Vector3.up * popupRise * ease;
				float scale = k < 0.12f ? Mathf.Lerp(0.4f, 1.15f, k / 0.12f) : Mathf.Lerp(1.15f, 1f, (k - 0.12f) * 4f);
				t.transform.localScale = Vector3.one * scale;
				Camera cam = Camera.main;
				if ((bool)cam)
				{
					t.transform.rotation = Quaternion.LookRotation(t.transform.position - cam.transform.position);
				}
				t.alpha = k < 0.65f ? 1f : 1f - Mathf.Clamp01((k - 0.65f) / 0.35f);
				yield return null;
				k += Time.deltaTime / popupTime;
			}
			if ((bool)t)
			{
				Destroy(t.gameObject);
			}
		}

		public GrahamVRScrapRecycler()
		{
			// Rebuilt from native code (token 0x060006F0, RVA 0x2F6FF4C)
			mineColour = new Color(1f, 0.72f, 0.2f, 1f);
			otherColour = new Color(0.85f, 0.85f, 0.88f, 1f);
			crunchCount = 4; crunchGap = 0.07f;
			popupTime = 1.4f;
			popupSize = 1.2f; popupRise = 0.7f;
		}

		static GrahamVRScrapRecycler()
		{
			// Rebuilt from native code (token 0x060006F1, RVA 0x2F6FF94)
			GrahamVRScrapRecycler.All = new List<GrahamVRScrapRecycler>();
		}
	}
}
