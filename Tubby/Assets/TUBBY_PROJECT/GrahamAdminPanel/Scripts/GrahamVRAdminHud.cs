using UnityEngine;

namespace GrahamVR.Admin
{
	public sealed class GrahamVRAdminHud
	{
		private const float CanvasWidth = 600f;

		private const float CanvasHeight = 400f;

		private readonly GameObject gameObject;

		private readonly Transform transform;

		private readonly GrahamVRAdminDrawList draw;

		private readonly Material material;

		private readonly GrahamVRAdminText line;

		private const float NoticeSeconds = 4f;

		private const float NoticeIn = 0.28f;

		private const float NoticeOut = 0.4f;

		private string notice;

		private float noticeStart;

		private float noticeUntil;

		private float nextBuild;

		private float topSpeed;

		public bool ShowFps;

		public bool ShowFrameTime;

		public bool ShowSpeed;

		public bool ShowNetwork;

		public float Distance;

		public float MetersPerUnit;

		internal Material Material
		{
			get
			{
				// Rebuilt from native code (token 0x06001026, RVA 0x30431CC)
				return material;
			}
		}

		private bool AnyLine
		{
			get
			{
				// Rebuilt from native code (token 0x06001028, RVA 0x3043580)
				if (ShowFps || ShowSpeed) {
					return true;
				}
				return ShowNetwork;
			}
		}

		public bool NeedsTick
		{
			get
			{
				// Rebuilt from native code (token 0x06001029, RVA 0x30435A8)
				if (ShowFps || ShowSpeed || ShowNetwork || notice != null) {
					return true;
				}
				return gameObject.activeSelf;
			}
		}

		public float TopSpeed
		{
			get
			{
				// Rebuilt from native code (token 0x0600102A, RVA 0x30435E8)
				return topSpeed;
			}
		}

		public GrahamVRAdminHud(Material source, GrahamAdminFont font, int layer)
		{
			// Rebuilt from native code (token 0x06001027, RVA 0x30431D4)
			line = new GrahamVRAdminText(0x80);
			ShowFrameTime = true;
			Distance = 0.6f; MetersPerUnit = 7e-04f;
			gameObject = new GameObject("GrahamAdminPanel HUD");
			gameObject.layer = layer;
			transform = gameObject.transform;
			draw = new GrahamVRAdminDrawList("GrahamAdminPanel HUD");
			draw.Font = font;
			draw.SetCanvas(600f, 400f, 10f);
			material = new UnityEngine.Material(source);
			material.name = "GrahamAdminPanel HUD";
			material.renderQueue = 3200;
			material.SetFloat("_ZTest", 8f);
			material.SetFloat("_Fade", 1f);
			if (!(font == null || !font.Valid)) {
				material.mainTexture = font.Atlas;
			}
			gameObject.AddComponent<MeshFilter>().sharedMesh = draw.Mesh;
			var meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = material;
			GrahamVRAdminPanel.ConfigureRenderer(meshRenderer);
			gameObject.SetActive(false);
		}

		public void ResetTopSpeed()
		{
			// Rebuilt from native code (token 0x0600102B, RVA 0x30435F0)
			topSpeed = 0f;
		}

		public void Notify(string message)
		{
			// Rebuilt from native code (token 0x0600102C, RVA 0x30435F8)
			notice = message;
			var unscaledTime = Time.unscaledTime;
			nextBuild = 0f;
			noticeStart = unscaledTime; noticeUntil = unscaledTime + 4f;
		}

		internal void LateTick(Transform head, GrahamVRAdminStats stats, GrahamVRAdminStyle style, GrahamVRAdminRig rig)
		{
			// Rebuilt from native code (token 0x0600102D, RVA 0x304362C)
			int num;
			if (notice == null || !(Time.unscaledTime < noticeUntil)) {
				notice = null;
				num = 0;
			} else {
				num = 1;
			}
			float num2;
			float num3;
			if (ShowFps || ShowSpeed || (((!ShowNetwork ? 1 : 0) & ~num) & (1L << 0)) == 0) {
				if (head != null) {
					if (!gameObject.activeSelf) {
						gameObject.SetActive(true);
						nextBuild = 0f;
					}
					if (rig == null) {
						num2 = 0;
					} else if (!ShowSpeed) {
						num2 = 0;
					} else if (!rig.Refresh()) {
						num2 = 0;
					} else {
						var velocity = rig.Velocity;
						topSpeed = (topSpeed > Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) ? topSpeed : Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)));
						num2 = Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y));
					}
					var transform2 = transform;
					var position = head.position;
					var vector3 = head.rotation * new Vector3(0, 0, Distance);
					transform2.SetPositionAndRotation(new Vector3(position.x + vector3.x, position.y + vector3.y, position.z + vector3.z), head.rotation);
					transform.localScale = new Vector3(MetersPerUnit * Vector3.one.x, MetersPerUnit * Vector3.one.y, Vector3.one.z * MetersPerUnit);
					var unscaledTime = Time.unscaledTime;
					if ((num & (1L << 0)) != 0) {
						if (unscaledTime - noticeStart < 0.28f) {
							num3 = unscaledTime - noticeStart;
							nextBuild = unscaledTime + 0.25f;
							Build(stats, style, (num != 0), num2);
							return;
						}
						if (noticeUntil - unscaledTime < 0.4f) {
							num3 = noticeUntil - unscaledTime;
							nextBuild = unscaledTime + 0.25f;
							Build(stats, style, (num != 0), num2);
							return;
						}
					}
					if (unscaledTime < nextBuild) return;
					num3 = nextBuild;
					nextBuild = unscaledTime + 0.25f;
					Build(stats, style, (num != 0), num2);
					return;
				}
			}
			if (!gameObject.activeSelf) return;
			gameObject.SetActive(false);
		}

		internal void Destroy()
		{
			// Rebuilt from native code (token 0x0600102E, RVA 0x30442F4)
			Object.Destroy(gameObject);
			Object.Destroy(draw.Mesh);
			Object.Destroy(material);
		}

		private void Build(GrahamVRAdminStats stats, GrahamVRAdminStyle style, bool hasNotice, float speed)
		{
			// Rebuilt from native code (token 0x0600102F, RVA 0x3043E24)
			var fontSize = style.fontSize;
			var num3 = 40f;
			draw.Clear();
			double local;
			double num;
			if (ShowFps) {
				var grahamVRAdminText2 = line.Clear();
				var num4 = (double)stats.Fps;
				var num5 = System.Math.Truncate(num4);
				var num6 = num4 - System.Math.Truncate(num4);
				if (stats.Fps >= 0) {
					if (num6 != 0.5) {
						num = System.Math.Floor((double)stats.Fps + 0.5);
					} else {
						local = 1.0;
						num = (((long)num5 & 1) == 0 ? num5 : num5 + local);
					}
				} else if (num6 != -0.5) {
					num = System.Math.Ceiling((double)stats.Fps + -0.5);
				} else {
					local = -1.0;
					num = (((long)num5 & 1) == 0 ? num5 : num5 + local);
				}
				var grahamVRAdminText3 = grahamVRAdminText2.Append((num == double.PositiveInfinity ? -0x80000000 : (int)num)).Append(" fps");
				if (!ShowFrameTime) {
					Row(ref num3, fontSize + 12f, fontSize, style, stats.FpsColor(style));
				} else {
					var grahamVRAdminText4 = line.Append("  ").Append(stats.AverageMs, 1).Append(" ms");
					Row(ref num3, fontSize + 12f, fontSize, style, stats.FpsColor(style));
				}
			}
			if (ShowSpeed) {
				var grahamVRAdminText5 = line.Clear().Append(speed, 1).Append(" m/s  top ").Append(topSpeed, 1);
				Row(ref num3, fontSize + 12f, fontSize, style, style.text);
			}
			GrahamVRAdminText grahamVRAdminText;
			string num2;
			if (ShowNetwork) {
				line.Clear();
				if (!Photon.Pun.PhotonNetwork.InRoom || Photon.Pun.PhotonNetwork.CurrentRoom == null) {
					grahamVRAdminText = line;
					num2 = (Photon.Pun.PhotonNetwork.IsConnected ? "not in a room" : "offline");
					grahamVRAdminText.Append(num2);
					Row(ref num3, fontSize + 12f, fontSize, style, style.text);
				} else {
					grahamVRAdminText = line.Append(Photon.Pun.PhotonNetwork.CurrentRoom.Name).Append("  ").Append(Photon.Pun.PhotonNetwork.CurrentRoom.PlayerCount).Append('/').Append(Photon.Pun.PhotonNetwork.CurrentRoom.MaxPlayers).Append("  ").Append(Photon.Pun.PhotonNetwork.GetPing());
					num2 = " ms";
					grahamVRAdminText.Append(num2);
					Row(ref num3, fontSize + 12f, fontSize, style, style.text);
				}
			}
			if (!hasNotice) {
				draw.Upload();
				return;
			}
			DrawNotice(style, fontSize);
			draw.Upload();
		}

		private void DrawNotice(GrahamVRAdminStyle style, float size)
		{
			// Rebuilt from native code (token 0x06001030, RVA 0x3044674)
			var unscaledTime = Time.unscaledTime;
			var num = GrahamVRAdminGui.EaseOut((((unscaledTime - noticeStart) / 0.28f) < 0 ? 0 : ((unscaledTime - noticeStart) / 0.28f > 1f ? 1f : (unscaledTime - noticeStart) / 0.28f)));
			var local = (((noticeUntil - unscaledTime) / 0.4f) < 0 ? 0 : ((noticeUntil - unscaledTime) / 0.4f > 1f ? 1f : (noticeUntil - unscaledTime) / 0.4f));
			line.Clear().Append(notice);
			var num2 = draw.Measure(line.Chars, 0, line.Length, size);
			var rect = GrahamVRAdminGui.Scale(new Rect((600f - System.Math.Min(num2 + 62f, 560f)) * 0.5f, (1f - num) * 14f + 264f, System.Math.Min(num2 + 62f, 560f), size + 22f), (num < 0 ? 0.92f : (num > 1f ? 1f : num) * 0.07999998f + 0.92f));
			var grahamVRAdminDrawList = draw;
			grahamVRAdminDrawList.Alpha = num * local;
			var color32 = GrahamVRAdminDrawList.ToVertex(style.shadow);
			grahamVRAdminDrawList.Shadow(new Rect(rect.x + 2f, rect.y + 5f, rect.width + -4f, rect.height), rect.height * 0.5f, 14f, color32);
			var grahamVRAdminDrawList2 = draw;
			var color322 = GrahamVRAdminDrawList.ToVertex(style.popupBg);
			grahamVRAdminDrawList2.RoundRect(rect, rect.height * 0.5f, color322);
			var grahamVRAdminDrawList3 = draw;
			var color323 = GrahamVRAdminDrawList.ToVertex(style.border);
			grahamVRAdminDrawList3.RoundRectBorder(rect, rect.height * 0.5f, 1f, color323);
			var grahamVRAdminDrawList4 = draw;
			var color324 = GrahamVRAdminGui.Fade(GrahamVRAdminDrawList.ToVertex(style.accent), 0.22f);
			grahamVRAdminDrawList4.Circle(new Vector2(rect.x + rect.height * 0.5f + 2f, rect.y + rect.height * 0.5f), 11f, color324);
			var grahamVRAdminDrawList5 = draw;
			var color325 = GrahamVRAdminDrawList.ToVertex(style.accentBright);
			GrahamVRAdminIcons.Draw(grahamVRAdminDrawList5, GrahamAdminIcon.Bell, new Vector2(rect.x + rect.height * 0.5f + 2f, rect.y + rect.height * 0.5f), 13f, color325);
			var grahamVRAdminDrawList6 = draw;
			var chars = line.Chars;
			var length = line.Length;
			var color326 = GrahamVRAdminDrawList.ToVertex(style.text);
			grahamVRAdminDrawList6.TextInRect(new Rect(rect.x + rect.height * 0.5f + 2f + 18f, rect.y, rect.width + rect.x - (rect.x + rect.height * 0.5f + 2f) + -18f + rect.height * 0.5f * -0.6f, rect.height), chars, 0, length, color326, size, 0);
			draw.Alpha = 1f;
		}

		private void Row(ref float y, float height, float size, GrahamVRAdminStyle style, Color color)
		{
			// Rebuilt from native code (token 0x06001031, RVA 0x3044408)
			var num = draw.Measure(line.Chars, 0, line.Length, size);
			var num2 = y;
			var grahamVRAdminDrawList = draw;
			var color32 = GrahamVRAdminDrawList.ToVertex(style.popupBg);
			grahamVRAdminDrawList.RoundRect(new Rect(40f, num2, num + 30f, height), height * 0.5f, color32);
			var grahamVRAdminDrawList2 = draw;
			var color322 = GrahamVRAdminDrawList.ToVertex(style.border);
			grahamVRAdminDrawList2.RoundRectBorder(new Rect(40f, num2, num + 30f, height), height * 0.5f, 1f, color322);
			var grahamVRAdminDrawList3 = draw;
			var color323 = GrahamVRAdminDrawList.ToVertex(color);
			grahamVRAdminDrawList3.Circle(new Vector2(51f, height * 0.5f + num2), 3f, color323);
			draw.Text(60f, draw.CenteredBaseline(num2, height, size), line.Chars, 0, line.Length, GrahamVRAdminDrawList.ToVertex(color), size);
			y = height + 5f + y;
		}
	}
}
