using System.IO;
using UnityEngine.SceneManagement;

namespace GrahamVR.Admin.Modules
{
	public sealed class SceneModule : GrahamVRAdminModule
	{
		private string[] sceneNames;

		private int selected;

		private string activeName;

		private int activeIndex;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001329, RVA 0x3093E24)
				return "World";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x0600132A, RVA 0x3093E64)
				return "Scene";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x0600132B, RVA 0x3093EA4)
				return 30;
			}
		}

		protected override void OnInit()
		{
			// Rebuilt from native code (token 0x0600132C, RVA 0x3093EAC)
			int count = SceneManager.sceneCountInBuildSettings;
			sceneNames = new string[count];
			for (int i = 0; i < count; i++)
			{
				sceneNames[i] = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
			}
		}

		public override void OnTabShown()
		{
			// Rebuilt from native code (token 0x0600132D, RVA 0x3093FE0)
			var activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
			activeName = activeScene.name;
			var buildIndex = activeScene.buildIndex;
			activeIndex = buildIndex;
			if (buildIndex < 0) return;
			selected = buildIndex;
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x0600132E, RVA 0x3094080)
			gui.Value("Active scene", activeName);
			gui.Value("Build index", activeIndex, null);
			if (Photon.Pun.PhotonNetwork.InRoom) {
				gui.Text("You're in a room: loading a scene can desync you. Leave first.", gui.Style.warning);
			}
			int buildIndex;
			if (gui.ConfirmButton("Reload scene", 0)) {
				var activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
				if (activeScene.buildIndex < 0) {
					buildIndex = 0;
				} else {
					activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
					buildIndex = activeScene.buildIndex;
				}
				UnityEngine.SceneManagement.SceneManager.LoadScene(buildIndex);
			}
			if (sceneNames.Length == 0) {
				gui.TextDim("No scenes in Build Settings.");
				return;
			}
			var flag = gui.Dropdown("Scene##pick", ref selected, sceneNames, -1);
			if (!gui.ConfirmButton("Load selected", 0)) return;
			UnityEngine.SceneManagement.SceneManager.LoadScene((selected < 0 ? 0 : (selected < sceneNames.Length - 1 ? selected : sceneNames.Length - 1)));
		}

		public SceneModule()
		{
			// Rebuilt from native code (token 0x0600132F, RVA 0x3094310)
			sceneNames = new string[0];
			activeName = string.Empty;
			activeIndex = -1;
		}
	}
}
