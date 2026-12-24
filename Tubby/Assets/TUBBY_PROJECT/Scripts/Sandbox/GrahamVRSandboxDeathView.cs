using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace GrahamVR
{
	[DefaultExecutionOrder(10000)]
	public class GrahamVRSandboxDeathView : MonoBehaviour
	{
		public const float CutTime = 0.16f;

		private Transform view;

		private Transform offset;

		private Transform follow;

		private Transform title;

		private Vector3 offsetLocalPos;

		private Quaternion offsetLocalRot;

		private Func<Transform> killer;

		private Transform corpse;

		private Vector3 watchFrom;

		private bool watching;

		private float turned;

		private Rigidbody[] frozen;

		private bool[] wasKinematic;

		private GrahamVRContinuousMovementPhysics movement;

		private GrahamVRFollowXPosition[] followers;

		private Vector3[] followerLocal;

		private readonly List<Renderer> hidden;

		private TextMeshPro big;

		private TextMeshPro small;

		private Renderer grey;

		private Material greyMaterial;

		private SpriteRenderer band;

		private bool still;

		private bool ending;

		private bool awake;

		public static GrahamVRSandboxDeathView Active { get; private set; }

		public int Stage { get; private set; }

		public Transform Riding
		{
			get
			{
				// Rebuilt from native code (token 0x060003E5, RVA 0x3143C90)
				return follow;
			}
		}

		public static GrahamVRSandboxDeathView Begin(Transform ride, Transform corpse, Func<Transform> killer, string line, TMP_FontAsset font, float rideSeconds, float watchSeconds)
		{
			// Rebuilt from native code (token 0x060003E6, RVA 0x3141F8C)
			GrahamVRSandboxDeathView grahamVRSandboxDeathView = default;
			if (GrahamVRSandboxDeathView.Active != null) {
			} else if (GrahamVR.Company.GrahamVRLocalPlayer.Head == null) {
			} else if (GrahamVR.Company.GrahamVRLocalPlayer.Head.parent != null) {
				GrahamVRSeat.ReleaseLocal(false);
				var objectsByType = UnityEngine.Object.FindObjectsByType<GrahamVRGrabPhysics>(FindObjectsSortMode.None);
				for (int local = 0; local < objectsByType.Length; local++) {
					objectsByType[local].ForceRelease();
				}
				var gameObject = new GameObject("Sandbox Death View").AddComponent<GrahamVRSandboxDeathView>();
				GrahamVRSandboxDeathView.Active = gameObject;
				gameObject.follow = ride;
				gameObject.corpse = corpse;
				gameObject.killer = killer;
				gameObject.Freeze();
				gameObject.BuildTitle(line, font);
				gameObject.StartCoroutine(gameObject.Run(rideSeconds, watchSeconds));
				grahamVRSandboxDeathView = gameObject;
				return grahamVRSandboxDeathView;
			}
			grahamVRSandboxDeathView = GrahamVRSandboxDeathView.Active;
			return grahamVRSandboxDeathView;
		}

		private IEnumerator Run(float rideSeconds, float watchSeconds)
		{
			// Rebuilt from native code (token 0x060003E7, RVA 0x3144674)
			var combat = GrahamVRSandboxCombat.Instance;
			bool falling = watchSeconds <= 0f;
			for (float t = 0f; t < rideSeconds; t += Time.deltaTime) {
				if (!falling) {
					if (combat != null) {
						combat.DeathRed = Mathf.SmoothStep(0f, 0.42f, t / 0.9f);
					}
				} else {
					Grey(Mathf.Clamp01((t - 0.15f) / 0.35f));
					Title(Mathf.Clamp01((t - 0.35f) / 0.15f));
				}
				yield return null;
			}
			if (falling) yield break;
			bool someone = killer != null && killer() != null;
			float body = someone ? watchSeconds * 0.55f : watchSeconds;
			yield return Change(1);
			for (float t = 0f; t < body; t += Time.deltaTime) {
				Title(Mathf.Clamp01((t - 0.35f) / 0.15f));
				yield return null;
			}
			if (!someone) yield break;
			yield return Change(2);
		}

		private IEnumerator Change(int to)
		{
			// Rebuilt from native code (token 0x060003E8, RVA 0x3144720)
			// Iterator rebuilt from _Change_d__32.MoveNext.
			GrahamVR.Networking.GrahamVRScreenFade.Out(0.16f);
			yield return new WaitForSecondsRealtime(0.19999999f);
			if (GrahamVRSandboxCombat.Instance != null) {
				GrahamVRSandboxCombat.Instance.DeathRed = 0f;
			}
			this.Grey(1f);
			if (to != 1) {
				this.CutToKiller();
			} else {
				this.CutToBody();
			}
			yield return null;
			GrahamVR.Networking.GrahamVRScreenFade.InAfterLoad(0.16f);
		}

		private void Grey(float k)
		{
			// Rebuilt from native code (token 0x060003E9, RVA 0x31447C4)
			if (grey != null) {
				grey.enabled = k > 0;
				greyMaterial.SetFloat("_Amount", k);
				return;
			}
			var shader = UnityEngine.Resources.Load<Shader>("GrahamVRDeathGrey");
			if (shader == null) return;
			if (view != null) {
				var primitive = GameObject.CreatePrimitive(PrimitiveType.Quad);
				primitive.name = "Death Grey";
				UnityEngine.Object.Destroy(primitive.GetComponent<Collider>());
				primitive.transform.SetParent(view, false);
				primitive.transform.localPosition = new Vector3(0, 0, 0.5f);
				primitive.transform.localScale = new Vector3(6f, 6f, 1f);
				grey = primitive.GetComponent<Renderer>();
				var renderer = grey;
				var material = new Material(shader);
				greyMaterial = material;
				renderer.sharedMaterial = material;
				grey.sortingOrder = 30040;
				grey.enabled = k > 0;
				greyMaterial.SetFloat("_Amount", k);
			}
		}

		private void Title(float k)
		{
			// Rebuilt from native code (token 0x060003EA, RVA 0x3144A9C)
			if (title != null) {
				title.gameObject.SetActive(k > 0);
				big.transform.localScale = new Vector3(((1f - k) * ((1f - k) * 0.6f) + 1f) * Vector3.one.x, ((1f - k) * ((1f - k) * 0.6f) + 1f) * Vector3.one.y, ((1f - k) * ((1f - k) * 0.6f) + 1f) * Vector3.one.z);
				var color = big.color;
				big.color = new Color(color.r, color.g, color.b, k);
				var color2 = small.color;
				small.color = new Color(color2.r, color2.g, color2.b, k);
				var color3 = band.color;
				band.color = new Color(color3.r, color3.g, color3.b, k * 0.62f);
			}
		}

		private void BuildTitle(string line, TMP_FontAsset font)
		{
			// Rebuilt from native code (token 0x060003EB, RVA 0x3144170)
			title = new GameObject("Wasted").transform;
			title.SetParent(view, false);
			title.localPosition = new Vector3(0, -0.03f, 0.9f);
			title.localScale = new Vector3(Vector3.one.x * 0.135f, Vector3.one.y * 0.135f, Vector3.one.z * 0.135f);
			var gameObject = new GameObject("Band");
			gameObject.transform.SetParent(title, false);
			gameObject.transform.localPosition = new Vector3(0, -0.12f, 0.02f);
			gameObject.transform.localScale = new Vector3(60f, 2.5f, 1f);
			band = gameObject.AddComponent<SpriteRenderer>();
			band.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
			band.color = new Color(0.09f, 0.09f, 0.09f, 0);
			band.sortingOrder = 0x755D;
			band.material.SetFloat("unity_GUIZTestMode", 8f);
			big = Text("Big", font, new Vector3(0, 0.12f, 0), 15f, new Color(0.86f, 0.1f, 0.07f, 0), "wasted");
			big.characterSpacing = -6f;
			big.fontMaterial.SetFloat("_FaceDilate", 0.38f);
			big.fontMaterial.EnableKeyword("OUTLINE_ON");
			big.fontMaterial.SetFloat("_OutlineWidth", 0.12f);
			big.fontMaterial.SetColor("_OutlineColor", new Color(0.12f, 0.01f, 0.01f, 1f));
			big.UpdateMeshPadding();
			small = Text("Line", font, new Vector3(0, -0.98f, 0), 2.8f, new Color(1f, 1f, 1f, 0), line);
			title.gameObject.SetActive(false);
		}

		private TextMeshPro Text(string name, TMP_FontAsset font, Vector3 at, float size, Color colour, string text)
		{
			// Rebuilt from native code (token 0x060003EC, RVA 0x3144C5C)
			var gameObject = new GameObject(name);
			gameObject.transform.SetParent(title, false);
			gameObject.transform.localPosition = at;
			var textMeshPro = gameObject.AddComponent<TextMeshPro>();
			if (font != null) {
				textMeshPro.font = font;
			}
			textMeshPro.fontStyle = FontStyles.Bold;
			textMeshPro.fontSize = size;
			textMeshPro.alignment = TextAlignmentOptions.Center;
			textMeshPro.enableWordWrapping = false;
			textMeshPro.rectTransform.sizeDelta = new Vector2(14f, 2f);
			textMeshPro.color = colour;
			textMeshPro.text = text;
			textMeshPro.sortingOrder = 30050;
			textMeshPro.fontMaterial.SetFloat("unity_GUIZTestMode", 8f);
			return textMeshPro;
		}

		private static Vector3 Spot(Vector3 target, Vector3 from)
		{
			// Rebuilt from native code (token 0x060003ED, RVA 0x3144EBC)
			float num;
			float num2;
			float num3;
			var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
			if (local < Mathf.Epsilon) {
				num = from.x - target.x;
				num2 = from.y - target.y;
				num3 = from.z - target.z;
			} else {
				num = from.x - target.x - Vector3.up.x * ((from.z - target.z) * Vector3.up.z + ((from.x - target.x) * Vector3.up.x + (from.y - target.y) * Vector3.up.y)) / local;
				num2 = from.y - target.y - Vector3.up.y * ((from.z - target.z) * Vector3.up.z + ((from.x - target.x) * Vector3.up.x + (from.y - target.y) * Vector3.up.y)) / local;
				num3 = from.z - target.z - Vector3.up.z * ((from.z - target.z) * Vector3.up.z + ((from.x - target.x) * Vector3.up.x + (from.y - target.y) * Vector3.up.y)) / local;
			}
			float num4;
			float num5;
			float num6;
			if (!(num * num + num2 * num2 + num3 * num3 < 0.05f)) {
				num4 = num;
				num5 = num2;
				num6 = num3;
			} else {
				num4 = Vector3.forward.x;
				num5 = Vector3.forward.y;
				num6 = Vector3.forward.z;
			}
			float x;
			float y;
			float z;
			if (!(Mathf.Sqrt(num6 * num6 + (num4 * num4 + num5 * num5)) > 1e-05f)) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				x = num4 / Mathf.Sqrt(num6 * num6 + (num4 * num4 + num5 * num5));
				y = num5 / Mathf.Sqrt(num6 * num6 + (num4 * num4 + num5 * num5));
				z = num6 / Mathf.Sqrt(num6 * num6 + (num4 * num4 + num5 * num5));
			}
			var local2 = target.z + z * 2.3f + Vector3.up.z * 0.55f;
			var local3 = target.x + x * 2.3f + Vector3.up.x * 0.55f;
			float num8 = target.y + y * 2.3f + Vector3.up.y * 0.55f;
			var local4 = target.x + x * 2.3f + Vector3.up.x * 0.55f - target.x;
			var local5 = target.y + y * 2.3f + Vector3.up.y * 0.55f - target.y;
			float x_2;
			float y_2;
			float z_2;
			if (!(Mathf.Sqrt((local2 - target.z) * (local2 - target.z) + (local4 * local4 + local5 * local5)) > 1e-05f)) {
				x_2 = Vector3.zero.x;
				y_2 = Vector3.zero.y;
				z_2 = Vector3.zero.z;
			} else {
				x_2 = local4 / Mathf.Sqrt((local2 - target.z) * (local2 - target.z) + (local4 * local4 + local5 * local5));
				y_2 = local5 / Mathf.Sqrt((local2 - target.z) * (local2 - target.z) + (local4 * local4 + local5 * local5));
				z_2 = (local2 - target.z) / Mathf.Sqrt((local2 - target.z) * (local2 - target.z) + (local4 * local4 + local5 * local5));
			}
			float z_3;
			float x_3;
			float y_3;
			float num7;
			if (!Physics.SphereCast(target, 0.15f, new Vector3(x_2, y_2, z_2), out var raycastHit, Mathf.Sqrt((local2 - target.z) * (local2 - target.z) + (local4 * local4 + local5 * local5)), 1, QueryTriggerInteraction.Ignore)) {
				num7 = local2;
			} else {
				if (!(Mathf.Sqrt((local2 - target.z) * (local2 - target.z) + (local4 * local4 + local5 * local5)) > 1e-05f)) {
					z_3 = Vector3.zero.z;
					x_3 = Vector3.zero.x;
					y_3 = Vector3.zero.y;
				} else {
					z_3 = (local2 - target.z) / Mathf.Sqrt((local2 - target.z) * (local2 - target.z) + (local4 * local4 + local5 * local5));
					x_3 = local4 / Mathf.Sqrt((local2 - target.z) * (local2 - target.z) + (local4 * local4 + local5 * local5));
					y_3 = local5 / Mathf.Sqrt((local2 - target.z) * (local2 - target.z) + (local4 * local4 + local5 * local5));
				}
				var distance = raycastHit.distance;
				local3 = target.x + x_3 * (distance + -0.1f < 0.5f ? 0.5f : distance + -0.1f);
				num8 = target.y + y_3 * (distance + -0.1f < 0.5f ? 0.5f : distance + -0.1f);
				num7 = target.z + z_3 * (distance + -0.1f < 0.5f ? 0.5f : distance + -0.1f);
			}
			return new Vector3(local3, num8, num7);
		}

		private Vector3 Target()
		{
			// Rebuilt from native code (token 0x060003EE, RVA 0x3145358)
			Transform who = killer != null ? killer() : null;
			if (who != null) {
				return who.position;
			}
			return (corpse != null ? corpse : view).position;
		}

		private void CutToBody()
		{
			// Rebuilt from native code (token 0x060003EF, RVA 0x3145424)
			Vector3 body = (corpse != null ? corpse : view).position;
			Vector3 away = Vector3.ProjectOnPlane(-view.forward, Vector3.up).normalized;
			if (away.sqrMagnitude < 0.5f) {
				away = Vector3.back;
			}
			Vector3 from = body + away * 1.5f + Vector3.up * 1.7f;
			Vector3 ray = from - body;
			if (Physics.SphereCast(body + Vector3.up * 0.2f, 0.12f, ray.normalized, out var hit, ray.magnitude, 1, QueryTriggerInteraction.Ignore)) {
				from = body + ray.normalized * Mathf.Max(hit.distance, 0.7f);
			}
			Stage = 1;
			follow = null;
			watching = true;
			still = true;
			watchFrom = from;
			Face(body - from, 7f);
		}

		private void CutToKiller()
		{
			// Rebuilt from native code (token 0x060003F0, RVA 0x3145CBC)
			Transform transform;
			var vector3 = Target();
			if (corpse == null) {
				transform = view;
			} else {
				transform = corpse;
			}
			watchFrom = GrahamVRSandboxDeathView.Spot(vector3, transform.position);
			Stage = 2;
			if (title != null) {
				title.localPosition = new Vector3(0, -0.36f, 0.9f);
			}
			watching = true;
			still = false;
			var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
			float num;
			float num2;
			float num3;
			if (local < Mathf.Epsilon) {
				num = vector3.x - watchFrom.x;
				num2 = vector3.y - watchFrom.y;
				num3 = vector3.z - watchFrom.z;
			} else {
				var local2 = (vector3.z - watchFrom.z) * Vector3.up.z + ((vector3.x - watchFrom.x) * Vector3.up.x + (vector3.y - watchFrom.y) * Vector3.up.y);
				num = vector3.x - watchFrom.x - Vector3.up.x * local2 / local;
				num2 = vector3.y - watchFrom.y - Vector3.up.y * local2 / local;
				num3 = vector3.z - watchFrom.z - Vector3.up.z * local2 / local;
			}
			Face(new Vector3(num, num2, num3), 0);
		}

		private void Face(Vector3 want, float roll)
		{
			// Rebuilt from native code (token 0x060003F1, RVA 0x31459D4)
			float x;
			float y;
			float z;
			if (!(want.z * want.z + (want.x * want.x + want.y * want.y) < 0.01f)) {
				if (!(Mathf.Sqrt(want.z * want.z + (want.x * want.x + want.y * want.y)) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = want.x / Mathf.Sqrt(want.z * want.z + (want.x * want.x + want.y * want.y));
					y = want.y / Mathf.Sqrt(want.z * want.z + (want.x * want.x + want.y * want.y));
					z = want.z / Mathf.Sqrt(want.z * want.z + (want.x * want.x + want.y * want.y));
				}
				var quaternion = Quaternion.LookRotation(new Vector3(x, y, z));
				var quaternion2 = Quaternion.Euler(0f, 0f, roll);
				var quaternion3 = Quaternion.Inverse(view.rotation);
				var local = (quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z) * quaternion3.w;
				var local2 = (quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z) * quaternion3.z;
				var local3 = (quaternion.y * quaternion2.z + (quaternion.w * quaternion2.x + quaternion.x * quaternion2.w) - quaternion.z * quaternion2.y) * quaternion3.x;
				var local4 = (quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z) * quaternion3.y;
				var local5 = (quaternion.x * quaternion2.y + (quaternion.w * quaternion2.z + quaternion.z * quaternion2.w) - quaternion.y * quaternion2.x) * quaternion3.w;
				var local6 = (quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z) * quaternion3.x;
				var local7 = (quaternion.z * quaternion2.x + (quaternion.w * quaternion2.y + quaternion.y * quaternion2.w) - quaternion.x * quaternion2.z) * quaternion3.w;
				var local8 = (quaternion.y * quaternion2.z + (quaternion.w * quaternion2.x + quaternion.x * quaternion2.w) - quaternion.z * quaternion2.y) * quaternion3.w;
				var local9 = (quaternion.z * quaternion2.x + (quaternion.w * quaternion2.y + quaternion.y * quaternion2.w) - quaternion.x * quaternion2.z) * quaternion3.y;
				var local10 = (quaternion.y * quaternion2.z + (quaternion.w * quaternion2.x + quaternion.x * quaternion2.w) - quaternion.z * quaternion2.y) * quaternion3.y;
				var local11 = (quaternion.x * quaternion2.y + (quaternion.w * quaternion2.z + quaternion.z * quaternion2.w) - quaternion.y * quaternion2.x) * quaternion3.x;
				var local12 = (quaternion.z * quaternion2.x + (quaternion.w * quaternion2.y + quaternion.y * quaternion2.w) - quaternion.x * quaternion2.z) * quaternion3.z;
				var local13 = (quaternion.z * quaternion2.x + (quaternion.w * quaternion2.y + quaternion.y * quaternion2.w) - quaternion.x * quaternion2.z) * quaternion3.x;
				var local14 = (quaternion.x * quaternion2.y + (quaternion.w * quaternion2.z + quaternion.z * quaternion2.w) - quaternion.y * quaternion2.x) * quaternion3.y;
				var local15 = (quaternion.x * quaternion2.y + (quaternion.w * quaternion2.z + quaternion.z * quaternion2.w) - quaternion.y * quaternion2.x) * quaternion3.z;
				var local16 = (quaternion.y * quaternion2.z + (quaternion.w * quaternion2.x + quaternion.x * quaternion2.w) - quaternion.z * quaternion2.y) * quaternion3.z;
				var rotation = offset.rotation;
				var local17 = (local11 + (local4 + local7) - local16) * rotation.z + ((local - local3 - local9 - local15) * rotation.x + (local12 + (local6 + local8) - local14) * rotation.w) - (local10 + (local2 + local5) - local13) * rotation.y;
				var local18 = (local10 + (local2 + local5) - local13) * rotation.x + ((local - local3 - local9 - local15) * rotation.y + (local11 + (local4 + local7) - local16) * rotation.w) - (local12 + (local6 + local8) - local14) * rotation.z;
				var local19 = (local12 + (local6 + local8) - local14) * rotation.y + ((local - local3 - local9 - local15) * rotation.z + (local10 + (local2 + local5) - local13) * rotation.w) - (local11 + (local4 + local7) - local16) * rotation.x;
				var local20 = (local - local3 - local9 - local15) * rotation.w - (local12 + (local6 + local8) - local14) * rotation.x - (local11 + (local4 + local7) - local16) * rotation.y - (local10 + (local2 + local5) - local13) * rotation.z;
				offset.rotation = new Quaternion(local17, local18, local19, local20);
			}
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x060003F2, RVA 0x3145EEC)
			if (view == null || offset == null) return;
			if (follow == null && Stage == 0 && !ending && corpse != null) {
				follow = corpse;
			}
			if (follow != null) {
				offset.position += follow.position + Vector3.up * 0.1f - view.position;
				return;
			}
			if (!watching) return;
			if (!still) {
				Vector3 target = Target();
				Vector3 flat = Vector3.ProjectOnPlane(watchFrom - target, Vector3.up);
				if (flat.magnitude > 3.4f) {
					Vector3 want = target + flat.normalized * 2.6f + Vector3.up * (watchFrom.y - target.y);
					watchFrom = Vector3.Lerp(watchFrom, want, 1f - Mathf.Exp(Time.deltaTime * -3f));
				}
			}
			offset.position += watchFrom - view.position;
		}

		private void Freeze()
		{
			// Rebuilt from native code (token 0x060003F3, RVA 0x3143C98)
			GrahamVRFollowXPosition[] grahamVRFollowXPositionArray = default;
			view = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			offset = view.parent;
			var localPosition = offset.localPosition;
			offsetLocalPos = localPosition;
			var localRotation = offset.localRotation;
			offsetLocalRot = localRotation;
			var root = GrahamVR.Company.GrahamVRLocalPlayer.Root;
			if (root == null) {
				grahamVRFollowXPositionArray = new GrahamVRFollowXPosition[0];
			} else {
				grahamVRFollowXPositionArray = root.GetComponentsInChildren<GrahamVRFollowXPosition>(true);
			}
			followers = grahamVRFollowXPositionArray;
			followerLocal = new Vector3[followers.Length];
			var local = 0;
			for (int local2 = 0; local2 < followers.Length; local2++) {
				var localPosition2 = followers[local2].transform.localPosition;
				var local3 = local;
				followerLocal[local3 / 12].x = localPosition2.x; followerLocal[local3 / 12].y = localPosition2.y;
				followerLocal[local3 / 12].z = localPosition2.z;
				local = local + 12;
			}
			if (root != null) {
				var componentsInChildren = root.GetComponentsInChildren<Renderer>();
				for (int local4 = 0; local4 < componentsInChildren.Length; local4++) {
					var renderer = componentsInChildren[(int)local4];
					if (!renderer.forceRenderingOff) {
						if (!renderer.transform.IsChildOf(view)) {
							renderer.forceRenderingOff = true;
							hidden.Add(renderer);
						}
					}
				}
			}
			movement = GrahamVR.Company.GrahamVRLocalPlayer.Movement;
			if (movement != null) {
				movement.enabled = false;
			}
			frozen = GrahamVR.Company.GrahamVRLocalPlayer.Bodies;
			wasKinematic = new bool[frozen.Length];
			for (int local5 = 0; local5 < (int)frozen.Length; local5++) {
				if (frozen[local5] != null) {
					var rigidbodyArray = frozen;
					wasKinematic[local5] = frozen[local5].isKinematic;
					rigidbodyArray[local5].isKinematic = true;
				}
			}
		}

		public IEnumerator End(Vector3 feet, float yaw)
		{
			// Rebuilt from native code (token 0x060003F4, RVA 0x31422BC)
			this.StopAllCoroutines();
			this.ending = true;
			this.follow = null;
			this.watching = false;
			this.Back();
			if (this.title != null) {
				UnityEngine.Object.Destroy(this.title.gameObject);
			}
			if (this.grey != null) {
				UnityEngine.Object.Destroy(this.grey.gameObject);
			}
			var quaternion = Quaternion.Euler(0f, yaw, 0f);
			GrahamVR.Company.GrahamVRLocalPlayer.TeleportTo(feet, quaternion);
			var head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			var body = GrahamVR.Company.GrahamVRLocalPlayer.Body;
			float num;
			float num2;
			float num3;
			if (head != null) {
				if (body != null) {
					var position = head.position;
					var position2 = body.position;
					var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
					if (local < Mathf.Epsilon) {
						num = position.x - position2.x;
						num2 = position.y - position2.y;
						num3 = position.z - position2.z;
					} else {
						var local2 = (position.z - position2.z) * Vector3.up.z + ((position.x - position2.x) * Vector3.up.x + (position.y - position2.y) * Vector3.up.y);
						num = position.x - position2.x - Vector3.up.x * local2 / local;
						num2 = position.y - position2.y - Vector3.up.y * local2 / local;
						num3 = position.z - position2.z - Vector3.up.z * local2 / local;
					}
					if (!(!(num * num + num2 * num2 + num3 * num3 > 1e-04f))) {
						GrahamVR.Company.GrahamVRLocalPlayer.TeleportTo(new Vector3(feet.x - num, feet.y - num2, feet.z - num3), quaternion);
					}
				}
			}
			yield return null;
			yield return null;
			this.Wake();
			GrahamVR.Company.GrahamVRLocalPlayer.SetVelocity(Vector3.zero);
			GrahamVRSandboxDeathView.Active = null;
			UnityEngine.Object.Destroy(this.gameObject);
		}

		private void Back()
		{
			// Rebuilt from native code (token 0x060003F5, RVA 0x3146340)
			if (offset != null) {
				offset.localPosition = offsetLocalPos;
				offset.localRotation = offsetLocalRot;
			}
			if (followers == null) return;
			var local = 0;
			for (int local2 = 4; local2 - 4 < (int)followers.Length; local2++) {
				if (followers[local2 - 4] != null) {
					followers[local2 - 4].transform.localPosition = new Vector3(followerLocal[local / 12].x, followerLocal[local / 12].y, followerLocal[local / 12].z);
				}
				local = local + 12;
			}
		}

		private void Wake()
		{
			// Rebuilt from native code (token 0x060003F6, RVA 0x31464A0)
			if (awake) return;
			awake = true;
			if (frozen != null) {
				for (int local = 0; local < (int)frozen.Length; local++) {
					if (frozen[local] != null) {
						frozen[local].isKinematic = wasKinematic[local];
					}
				}
			}
			if (movement != null) {
				movement.enabled = true;
			}
			foreach (var current in hidden) {
				if (current == null) {
					continue;
				}
				current.forceRenderingOff = false;
			}
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060003F7, RVA 0x314671C)
			if (GrahamVRSandboxDeathView.Active == this) {
				GrahamVRSandboxDeathView.Active = null;
				Back();
			}
			Wake();
			if (title != null) {
				UnityEngine.Object.Destroy(title.gameObject);
			}
			if (grey != null) {
				UnityEngine.Object.Destroy(grey.gameObject);
			}
			if (greyMaterial == null) return;
			Destroy(greyMaterial);
		}

		public GrahamVRSandboxDeathView()
		{
			// Rebuilt from native code (token 0x060003F8, RVA 0x3146918)
			hidden = new List<Renderer>();
		}
	}
}
