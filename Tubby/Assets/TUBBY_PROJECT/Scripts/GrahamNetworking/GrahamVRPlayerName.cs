using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

namespace GrahamVR.Networking
{
	public class GrahamVRPlayerName : MonoBehaviour
	{
		public float Offset;

		public Transform Head;

		[Header("Parts")]
		public TMP_Text NameText;

		public Renderer Panel;

		public Renderer Avatar;

		public TMP_Text Initial;

		[Header("Layout (metres)")]
		public float AvatarSize;

		public float Gap;

		public Vector2 Padding;

		public float MaxNameWidth;

		public float CenterY;

		public Color NoPictureTile;

		[Header("Distance")]
		public float GrowFrom;

		public float MaxGrow;

		public float CullDistance;

		public float ShowWithin;

		public float FadeOver;

		[Header("Staff tag (OWNER / ADMIN / MODERATOR pill above the card)")]
		public float StaffTextScale;

		public Vector2 StaffPadding;

		public float StaffGap;

		[Header("Local player")]
		public bool HideOwnTag;

		private static readonly Dictionary<string, Texture2D> pictures;

		private static readonly int RectId;

		private static readonly int MainTexId;

		private static readonly int FillTopId;

		private static readonly int FillBottomId;

		private static readonly int FadeId;

		private float currentFade;

		private MaterialPropertyBlock fadeBlock;

		private static readonly int BorderId;

		private static readonly int RadiusId;

		private static readonly Color[] OwnerColours;

		private string staffRole;

		private Renderer staffPanel;

		private TMP_Text staffText;

		private MaterialPropertyBlock staffBlock;

		private Vector2 staffSize;

		private PhotonView view;

		private Renderer[] renderers;

		private string lastName;

		private int hiddenState;

		private MaterialPropertyBlock block;

		private Vector3 baseScale;

		private bool gotBase;

		private float currentGrow;

		private string wantedUrl;

		private Texture2D picture;

		private Coroutine loading;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000A95, RVA 0x2FBEFE0)
			view = GetComponentInParent<PhotonView>();
			renderers = GetComponentsInChildren<Renderer>(true);
			if (gotBase) return;
			baseScale = this.transform.localScale;
			gotBase = true;
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000A96, RVA 0x2FBF0B4)
			lastName = null;
			hiddenState = -1;
			currentGrow = -1f;
			currentFade = -1f;
			if (String.IsNullOrEmpty(wantedUrl)) return;
			if (picture != null) return;
			if (!IsHidden()) {
				loading = StartCoroutine(LoadPicture(wantedUrl));
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000A97, RVA 0x2FBF2AC)
			loading = null;
		}

		private bool IsHidden()
		{
			// Rebuilt from native code (token 0x06000A98, RVA 0x2FBF194)
			bool flag;
			if (HideOwnTag) {
				if (view != null) {
					flag = view.IsMine;
					return flag;
				}
			}
			flag = false;
			return flag;
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000A99, RVA 0x2FBF2C0)
			bool num;
			Transform transform;
			float num2;
			float num3;
			float num4;
			float num5;
			if (!IsHidden()) {
				if (Head != null) {
					var position = Head.position;
					this.transform.position = new Vector3(position.x + Offset * Vector3.up.x, position.y + Offset * Vector3.up.y, position.z + Vector3.up.z * Offset);
					var manager = GrahamVRNetworkManager.Manager;
					if (manager == null || manager.Head == null) {
						if (Camera.main == null) {
							transform = null;
						} else {
							transform = Camera.main.transform;
						}
					} else {
						transform = manager.Head;
					}
					if (transform != null) {
						var position2 = this.transform.position;
						var position3 = transform.position;
						var local = (position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y));
						var local2 = (CullDistance > 0 ? (ShowWithin + (FadeOver < 0.1f ? 0.1f : FadeOver) < CullDistance ? ShowWithin + (FadeOver < 0.1f ? 0.1f : FadeOver) : CullDistance) : ShowWithin + (FadeOver < 0.1f ? 0.1f : FadeOver));
						if (hiddenState != 2) {
							if (!(local > (local2 * local2))) {
								if (hiddenState != 0) {
									SetVisible(true);
									currentFade = -1f;
								}
							} else {
								SetVisible(false);
								hiddenState = 2;
								return;
							}
						} else {
							if (local > (local2 * 0.95f * (local2 * 0.95f))) {
								return;
							}
							SetVisible(true);
							currentFade = -1f;
						}
						var local3 = (((local2 - Mathf.Sqrt(local)) / (FadeOver < 0.1f ? 0.1f : FadeOver)) > 1f ? 1f : (local2 - Mathf.Sqrt(local)) / (FadeOver < 0.1f ? 0.1f : FadeOver)) * 10f;
						var num6 = (double)((local2 - Mathf.Sqrt(local)) / (FadeOver < 0.1f ? 0.1f : FadeOver) < 0 ? 0 : local3);
						var num7 = System.Math.Truncate(num6);
						var num8 = num6 - System.Math.Truncate(num6);
						if (((local2 - Mathf.Sqrt(local)) / (FadeOver < 0.1f ? 0.1f : FadeOver) < 0 ? 0 : local3) >= 0) {
							if (num8 != 0.5) {
								num3 = Mathf.Floor(((local2 - Mathf.Sqrt(local)) / (FadeOver < 0.1f ? 0.1f : FadeOver) < 0 ? 0 : local3) + 0.5f);
							} else {
								num2 = 1f;
								num3 = (((long)num7 & 1) == 0 ? (float)num7 : (float)num7 + num2);
							}
						} else if (num8 != -0.5) {
							num3 = Mathf.Ceil(((local2 - Mathf.Sqrt(local)) / (FadeOver < 0.1f ? 0.1f : FadeOver) < 0 ? 0 : local3) + -0.5f);
						} else {
							num2 = -1f;
							num3 = (((long)num7 & 1) == 0 ? (float)num7 : (float)num7 + num2);
						}
						if (!(num3 / 10f == currentFade)) {
							SetFade(num3 / 10f);
						}
						if (NameText != null) {
							if (NameText.text != lastName) {
								Fit();
							}
						}
						if (!(!((position2.x - position3.x) * (position2.x - position3.x) + (position2.z - position3.z) * (position2.z - position3.z) > 1e-06f))) {
							this.transform.rotation = Quaternion.Slerp(this.transform.rotation, Quaternion.LookRotation(new Vector3(position2.x - position3.x, 0, position2.z - position3.z)), Time.deltaTime * 10f);
						}
						var num9 = (double)((Mathf.Sqrt(local) / System.Math.Max(GrowFrom, 0.01f)) < 1f ? 10f : (Mathf.Sqrt(local) / System.Math.Max(GrowFrom, 0.01f) > MaxGrow ? MaxGrow : Mathf.Sqrt(local) / System.Math.Max(GrowFrom, 0.01f)) * 10f);
						num7 = System.Math.Truncate(num9);
						var num10 = num9 - System.Math.Truncate(num9);
						if (((Mathf.Sqrt(local) / System.Math.Max(GrowFrom, 0.01f)) < 1f ? 10f : (Mathf.Sqrt(local) / System.Math.Max(GrowFrom, 0.01f) > MaxGrow ? MaxGrow : Mathf.Sqrt(local) / System.Math.Max(GrowFrom, 0.01f)) * 10f) >= 0) {
							if (num10 != 0.5) {
								var local4 = ((Mathf.Sqrt(local) / System.Math.Max(GrowFrom, 0.01f)) < 1f ? 10f : (Mathf.Sqrt(local) / System.Math.Max(GrowFrom, 0.01f) > MaxGrow ? MaxGrow : Mathf.Sqrt(local) / System.Math.Max(GrowFrom, 0.01f)) * 10f) + 0.5f;
								num5 = Mathf.Floor(local4);
							} else {
								num4 = 1f;
								num5 = (((long)num7 & 1) == 0 ? (float)num7 : (float)num7 + num4);
							}
						} else if (num10 != -0.5) {
							var local5 = ((Mathf.Sqrt(local) / System.Math.Max(GrowFrom, 0.01f)) < 1f ? 10f : (Mathf.Sqrt(local) / System.Math.Max(GrowFrom, 0.01f) > MaxGrow ? MaxGrow : Mathf.Sqrt(local) / System.Math.Max(GrowFrom, 0.01f)) * 10f) + -0.5f;
							num5 = Mathf.Ceil(local5);
						} else {
							num4 = -1f;
							num5 = (((long)num7 & 1) == 0 ? (float)num7 : (float)num7 + num4);
						}
						if (!(num5 / 10f == currentGrow)) {
							currentGrow = num5 / 10f;
							this.transform.localScale = new Vector3(num5 / 10f * baseScale.x, num5 / 10f * baseScale.y, num5 / 10f * baseScale.z);
						}
						if (staffRole == null || staffPanel == null) {
							return;
						}
						ColourStaffTag();
						return;
					}
					return;
				}
				if (hiddenState == 0) return;
				num = true;
				SetVisible(num);
				return;
			}
			if (hiddenState == 1) return;
			num = false;
			SetVisible(num);
		}

		public void SetStaffTag(string role)
		{
			// Rebuilt from native code (token 0x06000A9A, RVA 0x2FB47E4)
			string text;
			if (role == "owner") {
				text = role;
			} else if (role == "admin") {
				text = role;
			} else {
				text = ((role != "moderator") ? null : role);
			}
			if (text != staffRole) {
				staffRole = text;
				if (text != null) {
					if (staffPanel == null) {
						BuildStaffTag();
					}
				}
				if (staffPanel == null) {
					staffRole = null;
					return;
				}
				if (staffText != null) {
					staffPanel.gameObject.SetActive(text != null);
					staffText.gameObject.SetActive(text != null);
					if (text == null) {
						return;
					}
					staffText.text = text.ToUpperInvariant();
					var flag = text == "owner";
					staffText.color = new Color((flag ? 0.07f : 1f), (flag ? 0.04f : 1f), (flag ? 0.02f : 1f), 1f);
					Fit();
					ColourStaffTag();
					currentFade = -1f;
					return;
				}
				staffRole = null;
			}
		}

		private void BuildStaffTag()
		{
			// Rebuilt from native code (token 0x06000A9B, RVA 0x2FC0464)
			if (Panel == null) return;
			if (NameText == null) return;
			staffPanel = Instantiate(Panel, Panel.transform.parent);
			staffPanel.name = "StaffTagPanel";
			staffText = Instantiate(NameText, NameText.transform.parent);
			staffText.name = "StaffTagText";
			staffText.enableAutoSizing = false;
			staffText.fontSize = StaffTextScale * NameText.fontSize;
			staffText.fontStyle = FontStyles.Bold;
			staffText.characterSpacing = 10f;
			staffText.enableWordWrapping = false;
			staffText.alignment = TextAlignmentOptions.Center;
			staffText.rectTransform.pivot = new Vector2(0.5f, 0.5f);
			staffBlock = new MaterialPropertyBlock();
			renderers = GetComponentsInChildren<Renderer>(true);
			var num = hiddenState;
			staffPanel.enabled = num == 0;
			var componentsInChildren = staffText.GetComponentsInChildren<Renderer>(true);
			for (int local = 0; local < componentsInChildren.Length; local++) {
				componentsInChildren[local].enabled = num == 0;
			}
			currentFade = -1f;
		}

		private void FitStaffTag(float cardHeight)
		{
			// Rebuilt from native code (token 0x06000A9C, RVA 0x2FC07BC)
			if (staffRole == null) return;
			if (staffPanel == null) return;
			float local;
			float local2;
			if (staffText != null) {
				staffText.ForceMeshUpdate(false, false);
				var renderedValues = staffText.GetRenderedValues(false);
				if ((ulong)(BitConverter.SingleToInt32Bits(renderedValues.x) & 0x7FFFFFFF) >= (ulong)0x7F800001 || renderedValues.x <= 0 || (ulong)(BitConverter.SingleToInt32Bits(renderedValues.y) & 0x7FFFFFFF) >= (ulong)0x7F800001 || renderedValues.y <= 0) {
					local = 0.2f;
					local2 = 0.05f;
				} else {
					local = renderedValues.x;
					local2 = renderedValues.y;
				}
				var local3 = local + (StaffPadding.x + StaffPadding.x);
				var local4 = local2 + (StaffPadding.y + StaffPadding.y);
				staffSize = new Vector2(local + (StaffPadding.x + StaffPadding.x), local2 + (StaffPadding.y + StaffPadding.y));
				var local5 = 0.5f * local4 + (cardHeight * 0.5f + CenterY + StaffGap);
				staffPanel.transform.localPosition = new Vector3(0, local5, 0.004f);
				staffPanel.transform.localScale = new Vector3(staffSize.x, staffSize.y, 1f);
				staffText.transform.localPosition = new Vector3(0, local5, 0);
			}
		}

		private void ColourStaffTag()
		{
			// Rebuilt from native code (token 0x06000A9D, RVA 0x2FC0080)
			float local;
			float local2;
			float local3;
			float num;
			float local4;
			float num2;
			float num3;
			float local5;
			float local6;
			float local7;
			float num4;
			float local8;
			var time = Time.time;
			if (staffRole != "owner") {
				if (staffRole != "admin") {
					local = 0.3f;
					local2 = 0.75f;
					num = 1f;
					local3 = 0.86f;
					local4 = 0.08f;
					num2 = 1f;
					num3 = 1f;
					local5 = 0.16f;
					local6 = 0.62f;
					local7 = 0.92f;
					num4 = 1f;
					local8 = 0.45f;
				} else {
					var num5 = Mathf.Sin(time * 2.2f);
					local = ((num5 * 0.5f + 0.5f) < 0 ? 0 : (num5 * 0.5f + 0.5f > 1f ? 1f : num5 * 0.5f + 0.5f)) * 0.04f + 0.02f;
					local2 = 1f;
					num = ((num5 * 0.5f + 0.5f) < 0 ? 0 : (num5 * 0.5f + 0.5f > 1f ? 1f : num5 * 0.5f + 0.5f)) * 0.10000001f + 0.2f;
					local3 = ((num5 * 0.5f + 0.5f) < 0 ? 0 : (num5 * 0.5f + 0.5f > 1f ? 1f : num5 * 0.5f + 0.5f)) * 0.04f + 0.1f;
					local4 = ((num5 * 0.5f + 0.5f) < 0 ? 0 : (num5 * 0.5f + 0.5f > 1f ? 1f : num5 * 0.5f + 0.5f)) * 0.22999996f + 0.55f;
					num2 = ((num5 * 0.5f + 0.5f) < 0 ? 0 : (num5 * 0.5f + 0.5f > 1f ? 1f : num5 * 0.5f + 0.5f)) * 0 + 1f;
					num3 = ((num5 * 0.5f + 0.5f) < 0 ? 0 : (num5 * 0.5f + 0.5f > 1f ? 1f : num5 * 0.5f + 0.5f)) * 0 + 1f;
					local5 = ((num5 * 0.5f + 0.5f) < 0 ? 0 : (num5 * 0.5f + 0.5f > 1f ? 1f : num5 * 0.5f + 0.5f)) * 0.050000012f + 0.95f;
					local6 = ((num5 * 0.5f + 0.5f) < 0 ? 0 : (num5 * 0.5f + 0.5f > 1f ? 1f : num5 * 0.5f + 0.5f)) * 0.22f + 0.16f;
					local7 = 0.75f;
					num4 = 0.7f;
					local8 = 0.55f;
				}
			} else {
				var color = GrahamVRPlayerName.Cycle(GrahamVRPlayerName.OwnerColours, time * 0.22f);
				var color2 = GrahamVRPlayerName.Cycle(GrahamVRPlayerName.OwnerColours, time * 0.22f + 0.3f);
				var num6 = Mathf.Sin(time * 3f);
				local = color2.g;
				local2 = 1f;
				num = color.b;
				local3 = color2.b;
				local4 = color2.r;
				num2 = color.a;
				num3 = color2.a;
				local5 = color.r;
				local6 = color.g;
				local7 = 1f;
				num4 = 1f;
				local8 = num6 * 0.4f + 0.6f;
			}
			staffPanel.GetPropertyBlock(staffBlock);
			staffBlock.SetTexture(GrahamVRPlayerName.MainTexId, Texture2D.whiteTexture);
			staffBlock.SetColor(GrahamVRPlayerName.FillTopId, new Color(local5, local6, num, num2));
			staffBlock.SetColor(GrahamVRPlayerName.FillBottomId, new Color(local4, local, local3, num3));
			staffBlock.SetColor(GrahamVRPlayerName.BorderId, new Color(local2, local7, num4, local8));
			staffBlock.SetFloat(GrahamVRPlayerName.RadiusId, staffSize.y * 0.5f);
			staffBlock.SetVector(GrahamVRPlayerName.RectId, new Vector4(staffSize.x, staffSize.y, 0, 0));
			staffPanel.SetPropertyBlock(staffBlock);
		}

		private void SetFade(float fade)
		{
			// Rebuilt from native code (token 0x06000A9E, RVA 0x2FBFA90)
			currentFade = fade;
			if (fadeBlock == null) {
				fadeBlock = new MaterialPropertyBlock();
			}
			FadeQuad(Panel, fade);
			FadeQuad(Avatar, fade);
			FadeQuad(staffPanel, fade);
			if (NameText != null) {
				NameText.alpha = fade;
			}
			if (Initial != null) {
				Initial.alpha = fade;
			}
			if (staffText == null) return;
			staffText.alpha = fade;
		}

		private void FadeQuad(Renderer r, float fade)
		{
			// Rebuilt from native code (token 0x06000A9F, RVA 0x2FC0A78)
			if (r != null) {
				r.GetPropertyBlock(fadeBlock);
				fadeBlock.SetFloat(GrahamVRPlayerName.FadeId, fade);
				r.SetPropertyBlock(fadeBlock);
			}
		}

		private static Color Cycle(Color[] colours, float t)
		{
			// Rebuilt from native code (token 0x06000AA0, RVA 0x2FC09B4)
			var local = ((((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length == float.PositiveInfinity ? -0x80000000 : (int)(((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length)) < (colours.Length - 1) ? (((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length == float.PositiveInfinity ? -0x80000000 : (int)(((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length)) : colours.Length - 1) + 1;
			var local2 = ((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length - (float)((((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length == float.PositiveInfinity ? -0x80000000 : (int)(((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length)) < (colours.Length - 1) ? (((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length == float.PositiveInfinity ? -0x80000000 : (int)(((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length)) : colours.Length - 1);
			var num = colours[((((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length == float.PositiveInfinity ? -0x80000000 : (int)(((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length)) < (colours.Length - 1) ? (((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length == float.PositiveInfinity ? -0x80000000 : (int)(((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length)) : colours.Length - 1)].r;
			var num2 = colours[((((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length == float.PositiveInfinity ? -0x80000000 : (int)(((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length)) < (colours.Length - 1) ? (((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length == float.PositiveInfinity ? -0x80000000 : (int)(((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length)) : colours.Length - 1)].g;
			var num3 = colours[((((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length == float.PositiveInfinity ? -0x80000000 : (int)(((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length)) < (colours.Length - 1) ? (((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length == float.PositiveInfinity ? -0x80000000 : (int)(((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length)) : colours.Length - 1)].b;
			var num4 = colours[((((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length == float.PositiveInfinity ? -0x80000000 : (int)(((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length)) < (colours.Length - 1) ? (((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length == float.PositiveInfinity ? -0x80000000 : (int)(((t - Mathf.Floor(t)) < 0 ? 0 : (t - Mathf.Floor(t) > 1f ? 1f : t - Mathf.Floor(t))) * (float)colours.Length)) : colours.Length - 1)].a;
			return new Color(num + (colours[local - local / colours.Length * colours.Length].r - num) * (local2 < 0 ? 0 : (local2 > 1f ? 1f : local2)), num2 + (colours[local - local / colours.Length * colours.Length].g - num2) * (local2 < 0 ? 0 : (local2 > 1f ? 1f : local2)), num3 + (colours[local - local / colours.Length * colours.Length].b - num3) * (local2 < 0 ? 0 : (local2 > 1f ? 1f : local2)), num4 + (colours[local - local / colours.Length * colours.Length].a - num4) * (local2 < 0 ? 0 : (local2 > 1f ? 1f : local2)));
		}

		private void SetVisible(bool visible)
		{
			// Rebuilt from native code (token 0x06000AA1, RVA 0x2FBF984)
			var rendererArray2 = renderers;
			hiddenState = ((true & !visible) ? 1 : 0);
			Renderer[] rendererArray;
			if (rendererArray2 != null) {
				rendererArray = rendererArray2;
			} else {
				Awake();
				rendererArray = renderers;
			}
			if (!(rendererArray.Length < 1)) {
				var local = 0;
				var num = rendererArray.Length & 0xFFFFFFFF;
				while (true) {
					var renderer = rendererArray[local];
					if (renderer != null) {
						renderer.enabled = visible;
					}
					if (local + 1 < (int)rendererArray.Length) {
						local++;
						num = rendererArray.Length;
						continue;
					}
					break;
				}
			}
			if (!visible) return;
			Fit();
		}

		public void SetAvatar(string url, string playerName)
		{
			// Rebuilt from native code (token 0x06000AA2, RVA 0x2FB4570)
			if (Initial != null)
			{
				string trimmed = (playerName ?? "").Trim();
				Initial.text = trimmed.Length > 0 ? trimmed.Substring(0, 1).ToUpperInvariant() : "?";
			}
			if (string.IsNullOrEmpty(url))
			{
				url = null;
			}
			if (url == wantedUrl)
			{
				return;
			}
			wantedUrl = url;
			picture = null;
			if (loading != null)
			{
				StopCoroutine(loading);
				loading = null;
			}
			if (url != null)
			{
				if (pictures.TryGetValue(url, out Texture2D cached) && cached != null)
				{
					picture = cached;
				}
				else if (isActiveAndEnabled && !IsHidden())
				{
					loading = StartCoroutine(LoadPicture(url));
				}
			}
			ApplyPicture();
		}

		private IEnumerator LoadPicture(string url)
		{
			// Rebuilt from native code (token 0x06000AA3, RVA 0x2FBF224)
			using (UnityWebRequest req = UnityWebRequestTexture.GetTexture(url))
			{
				req.timeout = 15;
				yield return req.SendWebRequest();
				if (req.result != UnityWebRequest.Result.Success)
				{
					Debug.LogWarning("[Graham Networking] Couldn't load a profile picture: " + req.error);
					loading = null;
					yield break;
				}
				Texture2D content = DownloadHandlerTexture.GetContent(req);
				Texture2D texture = new Texture2D(content.width, content.height, TextureFormat.RGBA32, true);
				texture.SetPixels32(content.GetPixels32());
				texture.wrapMode = TextureWrapMode.Clamp;
				texture.filterMode = FilterMode.Trilinear;
				texture.anisoLevel = 2;
				texture.Apply(true, true);
				UnityEngine.Object.Destroy(content);
				pictures[url] = texture;
				if (wantedUrl == url)
				{
					picture = texture;
					ApplyPicture();
				}
			}
			loading = null;
		}

		private void ApplyPicture()
		{
			// Rebuilt from native code (token 0x06000AA4, RVA 0x2FC0B74)
			if (Initial != null) {
				Initial.gameObject.SetActive(picture == null);
			}
			Texture2D whiteTexture;
			float num;
			float num2;
			float num3;
			float num4;
			float num5;
			float num6;
			float num7;
			float num8;
			if (Avatar != null) {
				if (block == null) {
					block = new MaterialPropertyBlock();
				}
				Avatar.GetPropertyBlock(block);
				var materialPropertyBlock = block;
				var mainTexId = GrahamVRPlayerName.MainTexId;
				if (picture == null) {
					whiteTexture = Texture2D.whiteTexture;
				} else {
					whiteTexture = picture;
				}
				materialPropertyBlock.SetTexture(mainTexId, whiteTexture);
				if (picture != null) {
					num = 1f;
					num2 = 1f;
					num3 = 1f;
					num4 = 1f;
				} else {
					num = NoPictureTile.g;
					num2 = NoPictureTile.r;
					num3 = NoPictureTile.a;
					num4 = NoPictureTile.b;
				}
				block.SetColor(GrahamVRPlayerName.FillTopId, new Color(num2, num, num4, num3));
				var materialPropertyBlock2 = block;
				var fillBottomId = GrahamVRPlayerName.FillBottomId;
				if (picture == null) {
					num5 = num2 * 0.8f;
					num6 = num * 0.8f;
					num7 = num4 * 0.8f;
					num8 = num3 * 0.8f;
				} else {
					num5 = 1f;
					num6 = 1f;
					num7 = 1f;
					num8 = 1f;
				}
				materialPropertyBlock2.SetColor(fillBottomId, new Color(num5, num6, num7, num8));
				block.SetVector(GrahamVRPlayerName.RectId, new Vector4(AvatarSize, AvatarSize, 0, 0));
				Avatar.SetPropertyBlock(block);
			}
		}

		public void Fit()
		{
			// Rebuilt from native code (token 0x06000AA5, RVA 0x2FBFC24)
			float x;
			if (NameText != null) {
				lastName = NameText.text;
				var rectTransform = NameText.rectTransform;
				rectTransform.pivot = new Vector2(0, 0.5f);
				rectTransform.sizeDelta = new Vector2(MaxNameWidth, rectTransform.sizeDelta.y);
				NameText.alignment = TextAlignmentOptions.Left;
				NameText.ForceMeshUpdate(false, false);
				var renderedValues = NameText.GetRenderedValues(false);
				if (!String.IsNullOrEmpty(NameText.text) && !((ulong)(BitConverter.SingleToInt32Bits(renderedValues.x) & 0x7FFFFFFF) > (ulong)(0x7F800000)) && !(renderedValues.x < 0)) {
					x = renderedValues.x;
				} else {
					x = 0.1f;
				}
				var num = AvatarSize;
				var x_2 = Padding.x;
				var y = Padding.y;
				var local = (x < MaxNameWidth ? x : MaxNameWidth);
				var local2 = num + x_2 + Gap;
				if (block == null) {
					block = new MaterialPropertyBlock();
				}
				if (Panel != null) {
					Panel.transform.localPosition = new Vector3(0, CenterY, 0.004f);
					Panel.transform.localScale = new Vector3(x_2 + (local + local2), num + (y + y), 1f);
					Panel.GetPropertyBlock(block);
					block.SetVector(GrahamVRPlayerName.RectId, new Vector4(x_2 + (local + local2), num + (y + y), 0, 0));
					Panel.SetPropertyBlock(block);
				}
				var local3 = (x_2 + (local + local2)) * -0.5f + Padding.x + AvatarSize * 0.5f;
				if (Avatar != null) {
					Avatar.transform.localPosition = new Vector3(local3, CenterY, 0.002f);
					Avatar.transform.localScale = new Vector3(AvatarSize, AvatarSize, 1f);
				}
				if (Initial != null) {
					Initial.transform.localPosition = new Vector3(local3, CenterY, 0.001f);
				}
				NameText.transform.localPosition = new Vector3((x_2 + (local + local2)) * -0.5f + Padding.x + AvatarSize + Gap, CenterY, 0);
				FitStaffTag(num + (y + y));
				ApplyPicture();
			}
		}

		public GrahamVRPlayerName()
		{
			// Rebuilt from native code (token 0x06000AA6, RVA 0x2FC0EE4)
			MaxNameWidth = 0.75f; CenterY = 0.08f; NoPictureTile = new Color(0.2f, 0.23f, 0.28f, 1f); GrowFrom = 4f; MaxGrow = 2.2f;
			Offset = 0.3f;
			AvatarSize = 0.15f; Gap = 0.035f; Padding = new Vector2(0.03f, 0.03f);
			CullDistance = 30f; ShowWithin = 8f; FadeOver = 3f; StaffTextScale = 0.55f;
			StaffGap = 0.02f;
			StaffPadding = new Vector2(0.035f, 0.018f);
			HideOwnTag = true;
			hiddenState = -1;
			currentFade = -1f;
			currentGrow = -1f;
			baseScale = Vector3.one;
		}

		static GrahamVRPlayerName()
		{
			// Rebuilt from native code (token 0x06000AA7, RVA 0x2FC0FC0)
			GrahamVRPlayerName.pictures = new Dictionary<string, Texture2D>();
			GrahamVRPlayerName.RectId = Shader.PropertyToID("_Rect");
			GrahamVRPlayerName.MainTexId = Shader.PropertyToID("_MainTex");
			GrahamVRPlayerName.FillTopId = Shader.PropertyToID("_FillTop");
			GrahamVRPlayerName.FillBottomId = Shader.PropertyToID("_FillBottom");
			GrahamVRPlayerName.FadeId = Shader.PropertyToID("_Fade");
			GrahamVRPlayerName.BorderId = Shader.PropertyToID("_Border");
			GrahamVRPlayerName.RadiusId = Shader.PropertyToID("_Radius");
			var colorArray = new Color[4];
			colorArray[0].r = 1f; colorArray[0].g = 0.8f; colorArray[0].b = 0.12f; colorArray[0].a = 1f;
			colorArray[1].r = 1f; colorArray[1].g = 0.42f; colorArray[1].b = 0.1f; colorArray[1].a = 1f;
			colorArray[2].r = 1f; colorArray[2].g = 0.22f; colorArray[2].b = 0.62f; colorArray[2].a = 1f;
			colorArray[3].r = 0.62f; colorArray[3].g = 0.36f; colorArray[3].b = 1f; colorArray[3].a = 1f;
			GrahamVRPlayerName.OwnerColours = colorArray;
		}
	}
}
