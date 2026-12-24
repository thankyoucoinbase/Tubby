using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.Company
{
	public class GrahamVRMenuOptionsPage : GrahamVRMenuPage
	{
		private static readonly string[] Keys;

		private static readonly string[] Names;

		[SerializeField]
		private TextMeshProUGUI[] values;

		[SerializeField]
		private GrahamVRMenuButton[] prevButtons;

		[SerializeField]
		private GrahamVRMenuButton[] nextButtons;

		private GrahamVRSelfGore selfGore;

		private TextMeshProUGUI selfGoreValue;

		protected override void BuildUI(RectTransform root)
		{
			// Rebuilt from native code (token 0x0600146A, RVA 0x30B0A30)
			values = new TextMeshProUGUI[Keys.Length];
			prevButtons = new GrahamVRMenuButton[Keys.Length];
			nextButtons = new GrahamVRMenuButton[Keys.Length];
			for (int i = 0; i < Keys.Length; i++)
			{
				RectTransform row = Menu.CreateRect(Names[i] + " Row", root, new Vector2(0f, 120f - i * 40f), new Vector2(560f, 34f));
				Menu.AddFrame(row, out Image glow, out Image fill, out Image border);
				fill.color = GrahamVRMenuTheme.WithAlpha(GrahamVRMenuTheme.Cyan, 0.03f);
				border.color = GrahamVRMenuTheme.WithAlpha(GrahamVRMenuTheme.Cyan, 0.25f);
				Menu.CreateText("Name", row, Names[i], new Vector2(-130f, 0f), new Vector2(260f, 24f), 15f, GrahamVRMenuTheme.CyanSoft, TextAlignmentOptions.Left).characterSpacing = 2f;
				prevButtons[i] = Menu.CreateButton("Prev", row, "<", new Vector2(100f, 0f), new Vector2(36f, 28f), GrahamVRMenuButton.Style.Card, 15f);
				values[i] = Menu.CreateText("Value", row, "", new Vector2(176f, 0f), new Vector2(110f, 24f), 15f, GrahamVRMenuTheme.Cyan, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.Soft, true);
				nextButtons[i] = Menu.CreateButton("Next", row, ">", new Vector2(252f, 0f), new Vector2(36f, 28f), GrahamVRMenuButton.Style.Card, 15f);
			}
			Menu.CreateText("Note", root, "Saved automatically. Same settings as the loading screen.", new Vector2(0f, 120f - Keys.Length * 40f - 4f), new Vector2(560f, 16f), 11f, GrahamVRMenuTheme.CyanDim);
		}

		private void AddSelfGoreRow()
		{
			// Rebuilt from native code (token 0x0600146B, RVA 0x30B1060)
			selfGore = Object.FindFirstObjectByType<GrahamVRSelfGore>(FindObjectsInactive.Include);
			if (selfGore == null) return;
			if (values.Length == 0 || values[values.Length - 1] == null) return;
			RectTransform last = (RectTransform)values[values.Length - 1].transform.parent;
			GameObject row = Instantiate(last.gameObject, last.parent);
			row.name = "Self Gore Row";
			((RectTransform)row.transform).anchoredPosition = last.anchoredPosition + new Vector2(0f, -40f);
			Transform label = row.transform.Find("Name");
			if (label)
			{
				label.GetComponent<TextMeshProUGUI>().text = "Self Gore";
			}
			selfGoreValue = row.transform.Find("Value").GetComponent<TextMeshProUGUI>();
			GrahamVRMenuButton prev = row.transform.Find("Prev").GetComponent<GrahamVRMenuButton>();
			GrahamVRMenuButton next = row.transform.Find("Next").GetComponent<GrahamVRMenuButton>();
			prev.onPressed.AddListener(() =>
			{
				selfGore.Toggle();
				Refresh();
			});
			next.onPressed.AddListener(() =>
			{
				selfGore.Toggle();
				Refresh();
			});
			RectTransform note = last.parent.Find("Note") as RectTransform;
			if (note)
			{
				note.anchoredPosition += new Vector2(0f, -40f);
			}
		}

		protected override void OnBind()
		{
			// Rebuilt from native code (token 0x0600146C, RVA 0x30B1574)
			AddSelfGoreRow();
			for (int local = 4; (local - 4 < GrahamVRMenuOptionsPage.Keys.Length) && local - 4 < values.Length; local++) {
				string key = GrahamVRMenuOptionsPage.Keys[local - 4];
				if (prevButtons[local - 4] != null) {
					prevButtons[local - 4].onPressed.AddListener(() => {
						GrahamVR.Networking.GrahamVRSettingsMenu.Step(key, -1);
						this.Refresh();
					});
				}
				if (nextButtons[local - 4] != null) {
					nextButtons[local - 4].onPressed.AddListener(() => {
						GrahamVR.Networking.GrahamVRSettingsMenu.Step(key, 1);
						this.Refresh();
					});
				}
			}
			GrahamVR.Networking.GrahamVRSettingsData.Changed += OnChanged;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x0600146D, RVA 0x30B188C)
			GrahamVR.Networking.GrahamVRSettingsData.Changed -= OnChanged;
		}

		private void OnChanged()
		{
			// Rebuilt from native code (token 0x0600146E, RVA 0x30B1930)
			if (!this.isActiveAndEnabled) return;
			this.Refresh();
		}

		public override void Refresh()
		{
			// Rebuilt from native code (token 0x0600146F, RVA 0x30B1960)
			bool flag = default;
			var turn = GrahamVR.Networking.GrahamVRSettingsData.Turn;
			var turn2 = GrahamVR.Networking.GrahamVRSettingsData.Turn;
			for (int local = 4; (local - 4 < GrahamVRMenuOptionsPage.Keys.Length) && local - 4 < (int)values.Length; local++) {
				if (!(values[local - 4] == null)) {
					values[local - 4].text = GrahamVR.Networking.GrahamVRSettingsMenu.ValueOf(GrahamVRMenuOptionsPage.Keys[local - 4]);
					if (GrahamVRMenuOptionsPage.Keys[local - 4] == "snap") {
						flag = turn == GrahamVR.Networking.GrahamVRSettingsData.TurnMode.Snap;
					} else {
						flag = !(GrahamVRMenuOptionsPage.Keys[local - 4] == "turnspeed") | (turn2 == GrahamVR.Networking.GrahamVRSettingsData.TurnMode.Smooth);
					}
					values[local - 4].alpha = (flag ? 1f : 0.35f);
				}
			}
			if (selfGoreValue == null) return;
			if (selfGore == null) return;
			selfGoreValue.text = (!selfGore.On ? "Off" : "On");
		}

		public GrahamVRMenuOptionsPage()
		{
			// Rebuilt from native code (token 0x06001470, RVA 0x30B1CB4)
			values = new TextMeshProUGUI[0];
			prevButtons = new GrahamVRMenuButton[0];
			nextButtons = new GrahamVRMenuButton[0];
		}

		static GrahamVRMenuOptionsPage()
		{
			// Rebuilt from native code (token 0x06001471, RVA 0x30B1D6C)
			GrahamVRMenuOptionsPage.Keys = new string[] { "graphics", "turn", "snap", "turnspeed", "volume", "haptics", "fps" };
			GrahamVRMenuOptionsPage.Names = new string[] { "Graphics", "Turning", "Snap Angle", "Turn Speed", "Volume", "Haptics", "Show FPS" };
		}
	}
}
