namespace GrahamVR.Admin.Modules
{
	public sealed class DeviceModule : GrahamVRAdminModule
	{
		private string device;

		private string os;

		private string cpu;

		private string gpu;

		private string api;

		private string unity;

		private string xr;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001174, RVA 0x3075C6C)
				return "Debug";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001175, RVA 0x3075CAC)
				return "Device";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001176, RVA 0x3075CEC)
				return 20;
			}
		}

		public override bool DefaultOpen
		{
			get
			{
				// Rebuilt from native code (token 0x06001177, RVA 0x3075CF4)
				return false;
			}
		}

		protected override void OnInit()
		{
			// Rebuilt from native code (token 0x06001178, RVA 0x3075CFC)
			device = UnityEngine.SystemInfo.deviceModel;
			os = UnityEngine.SystemInfo.operatingSystem;
			var processorCount = UnityEngine.SystemInfo.processorCount;
			cpu = UnityEngine.SystemInfo.processorType + " x" + processorCount.ToString();
			gpu = UnityEngine.SystemInfo.graphicsDeviceName;
			api = UnityEngine.SystemInfo.graphicsDeviceVersion;
			unity = UnityEngine.Application.unityVersion + "  (" + ((UnityEngine.RuntimePlatform)UnityEngine.Application.platform).ToString() + ")";
		}

		public override void OnPanelOpened()
		{
			// Rebuilt from native code (token 0x06001179, RVA 0x3075EB8)
			string text;
			if (!UnityEngine.XR.XRSettings.isDeviceActive) {
				text = "none";
			} else {
				text = UnityEngine.XR.XRSettings.loadedDeviceName;
			}
			xr = text;
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x0600117A, RVA 0x3075F28)
			gui.Value("Device", device);
			gui.Value("OS", os);
			gui.Value("CPU", cpu);
			gui.Value("GPU", gpu);
			gui.Value("Graphics API", api);
			gui.Value("Unity", unity);
			gui.Value("XR device", xr);
			var batteryLevel = UnityEngine.SystemInfo.batteryLevel;
			var fmt = gui.Fmt;
			string num;
			if (!(batteryLevel < 0)) {
				fmt.length = 0;
				fmt.Append(batteryLevel * 100f, 0);
				num = " %";
			} else {
				fmt.length = 0;
				num = "n/a";
			}
			fmt.Append(num);
			gui.Value("Battery", fmt);
			gui.Value("Scene", UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
			gui.Value("Uptime", UnityEngine.Time.realtimeSinceStartup, 0, " s");
			gui.Value("Panel tools", Panel.Modules.Count, null);
		}
	}
}
