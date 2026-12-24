using TMPro;
using UnityEngine;

namespace GrahamVR.Company
{
	public class GrahamVRMenuCameraPage : GrahamVRMenuPage
	{
		[SerializeField]
		private TextMeshProUGUI stateValue;

		[SerializeField]
		private TextMeshProUGUI statusText;

		[SerializeField]
		private GrahamVRMenuButton toggleButton;

		[SerializeField]
		private GrahamVRMenuButton resetButton;

		protected override float RefreshInterval
		{
			get
			{
				// Rebuilt from native code (token 0x06001441, RVA 0x30ACD9C)
				return 0.25f;
			}
		}

		protected override void BuildUI(RectTransform root)
		{
			// Rebuilt from native code (token 0x06001442, RVA 0x30ACDA4)
			Menu.CreateText("Title", root, "Camera", new Vector2(0f, 165f), new Vector2(560f, 44f), 32f, GrahamVRMenuTheme.Cyan, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.Strong, true).characterSpacing = 4f;
			Menu.CreateText("Lead", root, "Record and stream with the LIV camera", new Vector2(0f, 128f), new Vector2(560f, 22f), 14f, GrahamVRMenuTheme.CyanSoft, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.None, false);
			var card = Menu.CreateRect("Camera Card", root, new Vector2(0f, 30f), new Vector2(600f, 150f));
			Menu.AddFrame(card, out _, out var fill, out _);
			fill.color = GrahamVRMenuTheme.WithAlpha(GrahamVRMenuTheme.Cyan, 0.035f);
			Menu.CreateText("State Label", card, "CAMERA", new Vector2(-200f, 28f), new Vector2(160f, 16f), 11f, GrahamVRMenuTheme.CyanDim, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.None, false).characterSpacing = 8f;
			stateValue = Menu.CreateText("State", card, "OFF", new Vector2(-200f, -8f), new Vector2(160f, 44f), 34f, GrahamVRMenuTheme.Cyan, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.Strong, true);
			Menu.CreateLine("Divider", card, new Vector2(-105f, 0f), new Vector2(1.5f, 110f), GrahamVRMenuTheme.Line);
			var hints = new string[] { "Grab a side handle with grip to move it.", "Let go and it floats right there.", "Lost it? Reset Position brings it back.", "Put Away also stops a recording/stream." };
			for (var i = 0; i < hints.Length; i++) {
				Menu.CreateText("Hint " + (i + 1), card, hints[i], new Vector2(95f, 42f + i * -28f), new Vector2(370f, 20f), 12f, GrahamVRMenuTheme.CyanSoft, TextAlignmentOptions.Left, GrahamVRMenu.TextGlow.None, false);
			}
			toggleButton = Menu.CreateButton("Spawn", root, "Spawn Camera", new Vector2(-150f, -95f), new Vector2(270f, 56f), GrahamVRMenuButton.Style.Primary, 16f);
			resetButton = Menu.CreateButton("Reset Position", root, "Reset Position", new Vector2(150f, -95f), new Vector2(270f, 56f), GrahamVRMenuButton.Style.Card, 16f);
			statusText = Menu.CreateText("Status", root, "Spawn it - it appears beside this menu", new Vector2(0f, -150f), new Vector2(560f, 18f), 12f, GrahamVRMenuTheme.CyanDim, TextAlignmentOptions.Center, GrahamVRMenu.TextGlow.None, false);
		}

		protected override void OnBind()
		{
			// Rebuilt from native code (token 0x06001443, RVA 0x30AD584)
			toggleButton.onPressed.AddListener(() => {
				if (GrahamVRLiveCamera.Instance != null) {
					GrahamVRLiveCamera.Instance.Toggle();
				}
				this.Refresh();
			});
			resetButton.onPressed.AddListener(() => {
				if (GrahamVRLiveCamera.Instance != null) {
					GrahamVRLiveCamera.Instance.ResetPosition();
				}
				this.Refresh();
			});
		}

		public override void Refresh()
		{
			// Rebuilt from native code (token 0x06001444, RVA 0x30AD66C)
			bool flag;
			int num;
			string text;
			var instance = GrahamVRLiveCamera.Instance;
			if (instance == null || !instance.HasTablet) {
				flag = false;
				num = 0;
				text = "N/A";
			} else {
				var isOn = instance.IsOn;
				flag = isOn;
				num = 1;
				text = (isOn ? "ON" : "OFF");
			}
			stateValue.text = text;
			toggleButton.label.text = (flag ? "Put Away" : "Spawn Camera");
			toggleButton.Selected = flag;

			toggleButton.interactable = num != 0;
			resetButton.Interactable = num != 0;
			string text2;

			if ((num & (flag ? 1 : 0)) != 1) {
				text2 = (num != 0 ? "Spawn it - it appears beside this menu" : "Camera not available");
			} else {
				text2 = (instance.IsHeld ? "You're holding the camera" : "The camera is out - grab a side handle to move it");
			}
			statusText.text = text2;
		}

		public GrahamVRMenuCameraPage()
		{
			// Rebuilt from native code (token 0x06001445, RVA 0x30AD8BC): base constructor only
		}
	}
}
