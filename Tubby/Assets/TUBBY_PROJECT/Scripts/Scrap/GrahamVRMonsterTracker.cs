using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.Scrap
{
	public class GrahamVRMonsterTracker : MonoBehaviour
	{
		public const string MonsterTag = "Monster";

		[Header("Top screen")]
		public RectTransform tape;

		public RectTransform monsterMarker;

		public TMP_Text headingText;

		public TMP_Text statusText;

		public Graphic blip;

		public TMP_FontAsset font;

		public float tapeDegrees;

		[Header("Bottom screen")]
		public TMP_Text distanceText;

		[Header("Tracking")]
		public float range;

		public AudioSource audioSource;

		public AudioClip beep;

		public Color green;

		public Color red;

		private static readonly string[] Points;

		private GrahamVRNetGrabbable grab;

		private Transform target;

		private float nextScan;

		private float nextBeep;

		private float blipT;

		private readonly List<(RectTransform rt, float deg)> marks;

		private static AudioClip madeBeep;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000697, RVA 0x2F69284)
			grab = GetComponent<GrahamVRNetGrabbable>();
			UnityEngine.AudioClip audioClip;
			if (!((bool)beep)) {
				if (!(bool)GrahamVRMonsterTracker.madeBeep) {
					var beep2 = GrahamVRMonsterTracker.MakeBeep();
					GrahamVRMonsterTracker.madeBeep = beep2;
					audioClip = beep2;
				} else {
					audioClip = GrahamVRMonsterTracker.madeBeep;
				}
				beep = audioClip;
			}
			BuildTape();
		}

		private void BuildTape()
		{
			// Rebuilt from native code (token 0x06000698, RVA 0x2F69548)
			if (!(bool)tape)
			{
				return;
			}
			Rect rect = tape.rect;
			for (int i = 0; i < 24; i++)
			{
				RectTransform rt;
				if (i % 3 == 0)
				{
					string point = Points[i / 3];
					GameObject go = new GameObject(point, typeof(RectTransform));
					go.transform.SetParent(tape, false);
					TextMeshProUGUI label = go.AddComponent<TextMeshProUGUI>();
					label.text = point;
					if ((bool)font)
					{
						label.font = font;
					}
					label.fontSize = rect.height * (point.Length == 1 ? 0.62f : 0.46f);
					label.alignment = TextAlignmentOptions.Center;
					label.color = i == 0 ? red : green;
					label.raycastTarget = false;
					rt = (RectTransform)go.transform;
					rt.sizeDelta = new Vector2(rect.height * 1.6f, rect.height);
				}
				else
				{
					GameObject go = new GameObject("Tick", typeof(RectTransform), typeof(Image));
					go.transform.SetParent(tape, false);
					Image tick = go.GetComponent<Image>();
					tick.color = new Color(green.r, green.g, green.b, 0.55f);
					tick.raycastTarget = false;
					rt = (RectTransform)go.transform;
					rt.sizeDelta = new Vector2(rect.height * 0.06f, rect.height * 0.3f);
				}
				marks.Add((rt, i * 15f));
			}
			if ((bool)monsterMarker)
			{
				monsterMarker.SetAsLastSibling();
			}
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000699, RVA 0x2F69C30)
			if (Time.time > nextScan)
			{
				nextScan = Time.time + 0.25f;
				target = FindNearest();
			}
			bool found = (bool)target;
			Vector3 fromUp = Vector3.ProjectOnPlane(transform.up, Vector3.up);
			Vector3 fromBack = Vector3.ProjectOnPlane(-transform.forward, Vector3.up);
			Vector3 flat = fromUp.sqrMagnitude > fromBack.sqrMagnitude ? fromUp : fromBack;
			float heading = flat.sqrMagnitude > 0.0001f ? Mathf.Repeat(Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg, 360f) : 0f;
			float pixelsPerDegree = (bool)tape ? tape.rect.width / tapeDegrees : 0f;
			foreach ((RectTransform rt, float deg) in marks)
			{
				float delta = Mathf.DeltaAngle(heading, deg);
				bool visible = Mathf.Abs(delta) < tapeDegrees * 0.5f;
				if (visible != rt.gameObject.activeSelf)
				{
					rt.gameObject.SetActive(visible);
				}
				if (visible)
				{
					rt.anchoredPosition = new Vector2(pixelsPerDegree * delta, 0f);
				}
			}
			if ((bool)headingText)
			{
				headingText.text = "HDG " + Mathf.RoundToInt(heading).ToString("000") + "° " + Points[Mathf.RoundToInt(heading / 45f) % 8];
			}
			blipT = Mathf.MoveTowards(blipT, 0f, Time.deltaTime * 4f);
			if ((bool)blip)
			{
				blip.color = found ? new Color(red.r, red.g, red.b, blipT * 0.75f + 0.25f) : new Color(green.r, green.g, green.b, Mathf.Abs(Mathf.Sin(Time.time * 2f)) * 0.15f + 0.15f);
			}
			if (!found)
			{
				if ((bool)statusText)
				{
					statusText.text = "NO SIGNAL";
					statusText.color = new Color(green.r, green.g, green.b, Mathf.Abs(Mathf.Sin(Time.time * 2.5f)) * 0.5f + 0.5f);
				}
				if ((bool)distanceText)
				{
					distanceText.text = "--- M";
				}
				if ((bool)monsterMarker)
				{
					monsterMarker.gameObject.SetActive(false);
				}
				return;
			}
			Vector3 to = target.position - transform.position;
			float distance = to.magnitude;
			float bearing = Mathf.Repeat(Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, 360f);
			float relative = Mathf.DeltaAngle(heading, bearing);
			if ((bool)monsterMarker)
			{
				monsterMarker.gameObject.SetActive(true);
				float edge = tapeDegrees * 0.5f;
				float clamped = Mathf.Clamp(relative, edge * -0.94f, edge * 0.94f);
				monsterMarker.anchoredPosition = new Vector2(pixelsPerDegree * clamped, monsterMarker.anchoredPosition.y);
			}
			if ((bool)statusText)
			{
				statusText.color = red;
				statusText.text = Mathf.Abs(relative) < 12f ? "AHEAD" : (relative > 0f ? "TURN RIGHT >" : "< TURN LEFT");
			}
			if ((bool)distanceText)
			{
				distanceText.text = (distance < 100f ? distance.ToString("0.0") : Mathf.RoundToInt(distance).ToString()) + " M";
			}
			if (!(bool)grab || !grab.HeldByMe || !(Time.time > nextBeep))
			{
				return;
			}
			float near = Mathf.Clamp01(distance / range);
			blipT = 1f;
			nextBeep = Time.time + Mathf.Lerp(0.08f, 1.5f, near * 0.4f + near * near * 0.6f);
			if ((bool)audioSource && (bool)beep)
			{
				audioSource.pitch = Mathf.Lerp(1.6f, 0.9f, near);
				audioSource.PlayOneShot(beep, 0.55f);
			}
		}

		private Transform FindNearest()
		{
			// Rebuilt from native code (token 0x0600069A, RVA 0x2F6AB7C)
			GameObject[] monsters;
			try
			{
				monsters = GameObject.FindGameObjectsWithTag("Monster");
			}
			catch (UnityException)
			{
				return null;
			}
			if (monsters.Length < 1)
			{
				return null;
			}
			float best = range * range;
			Transform nearest = null;
			foreach (GameObject monster in monsters)
			{
				if (!(bool)monster || !monster.activeInHierarchy)
				{
					continue;
				}
				float d = (monster.transform.position - transform.position).sqrMagnitude;
				if (d < best)
				{
					best = d;
					nearest = monster.transform;
				}
			}
			return nearest;
		}

		private static AudioClip MakeBeep()
		{
			// Rebuilt from native code (token 0x0600069B, RVA 0x2F693D8)
			float[] data = new float[3675];
			for (int i = 0; i < data.Length; i++)
			{
				float fadeIn = Mathf.Min(i / 200f, 1f);
				float fadeOut = Mathf.Clamp01((data.Length - i) / 1837.5f);
				data[i] = Mathf.Sin(i / 44100f * 11058.406f) * 0.6f * (fadeIn * fadeOut);
			}
			AudioClip clip = AudioClip.Create("TrackerBeep", 3675, 1, 44100, false);
			clip.SetData(data, 0);
			return clip;
		}

		public GrahamVRMonsterTracker()
		{
			// Rebuilt from native code (token 0x0600069C, RVA 0x2F6AD70)
			tapeDegrees = 120f;
			range = 150f;
			green = new Color(0.22f, 0.95f, 0.38f, 1f);
			red = new Color(1f, 0.25f, 0.2f, 1f);
			marks = new List<System.ValueTuple<RectTransform, float>>();
		}

		static GrahamVRMonsterTracker()
		{
			// Rebuilt from native code (token 0x0600069D, RVA 0x2F6AE20)
			GrahamVRMonsterTracker.Points = new string[] { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
		}
	}
}
