using ExitGames.Client.Photon;

namespace GrahamVR.Admin.Modules
{
	public sealed class LatencySimulationModule : GrahamVRAdminModule
	{
		private bool enabledSim;

		private int lagOut;

		private int lagIn;

		private int jitterOut;

		private int jitterIn;

		private int lossOut;

		private int lossIn;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001202, RVA 0x307F9BC)
				return "Network";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001203, RVA 0x307F9FC)
				return "Latency Simulation";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001204, RVA 0x307FA3C)
				return 20;
			}
		}

		public override void OnPanelOpened()
		{
			// Rebuilt from native code (token 0x06001205, RVA 0x307FA44)
			var photonPeer = TrafficModule.Peer();
			if (photonPeer == null) return;
			var networkSimulationSettings = photonPeer.NetworkSimulationSettings;
			enabledSim = photonPeer.IsSimulationEnabled;
			lagOut = networkSimulationSettings.OutgoingLag;
			lagIn = networkSimulationSettings.IncomingLag;
			jitterOut = networkSimulationSettings.OutgoingJitter;
			jitterIn = networkSimulationSettings.IncomingJitter;
			lossOut = networkSimulationSettings.OutgoingLossPercentage;
			lossIn = networkSimulationSettings.IncomingLossPercentage;
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x06001206, RVA 0x307FAF4)
			string text;
			var photonPeer = TrafficModule.Peer();
			if (photonPeer == null) {
				text = "No Photon client.";
				gui.TextDim(text);
				return;
			}
			var flag4 = gui.Toggle("Simulate bad network", ref enabledSim);
			var flag5 = gui.SliderInt("Lag out", ref lagOut, 0, 500, " ms");
			var flag6 = gui.SliderInt("Lag in", ref lagIn, 0, 500, " ms");
			var flag7 = gui.SliderInt("Jitter out", ref jitterOut, 0, 200, " ms");
			var flag8 = gui.SliderInt("Jitter in", ref jitterIn, 0, 200, " ms");
			var flag9 = gui.SliderInt("Loss out", ref lossOut, 0, 50, " %");
			var flag10 = gui.SliderInt("Loss in", ref lossIn, 0, 50, " %");
			var num = gui.SplitWidth(4);
			bool flag;
			if (!gui.Button("Good", num)) {
				flag = ((flag4 | flag5) | (flag6 | flag7)) | ((flag8 | flag9) | flag10);
			} else {
				lossOut = 0;
				lossIn = 0;
				enabledSim = true;
				lagOut = 30;
				lagIn = 30;
				jitterOut = 5;
				jitterIn = 5;
				flag = true;
			}
			gui.SameLine(-1f);
			bool flag2;
			if (!gui.Button("Wi-Fi", num)) {
				flag2 = flag;
			} else {
				enabledSim = true;
				lagOut = 80;
				lagIn = 80;
				jitterOut = 30;
				jitterIn = 30;
				lossOut = 2;
				lossIn = 2;
				flag2 = true;
			}
			gui.SameLine(-1f);
			bool flag3;
			if (!gui.Button("Awful", num)) {
				flag3 = flag2;
			} else {
				enabledSim = true;
				lagOut = 250;
				lagIn = 250;
				jitterOut = 90;
				jitterIn = 90;
				lossOut = 8;
				lossIn = 8;
				flag3 = true;
			}
			gui.SameLine(-1f);
			if (!gui.Button("Off##sim", num)) {
				if (flag3) {
					Apply(photonPeer);
				}
			} else {
				enabledSim = false;
				lagOut = 0;
				lagIn = 0;
				lossOut = 0;
				lossIn = 0;
				jitterOut = 0;
				jitterIn = 0;
				Apply(photonPeer);
			}
			var networkSimulationSettings = photonPeer.NetworkSimulationSettings;
			gui.Value("Lost packets out / in", gui.Fmt.Clear().Append(networkSimulationSettings.LostPackagesOut).Append(" / ").Append(networkSimulationSettings.LostPackagesIn));
			text = "Only this client's traffic. Lag applies to each direction, so ping grows by in + out.";
			gui.TextDim(text);
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x06001207, RVA 0x3080010)
			if (!enabledSim) return;
			enabledSim = false;
			var photonPeer = TrafficModule.Peer();
			if (photonPeer == null) return;
			photonPeer.IsSimulationEnabled = false;
		}

		private void Preset(int lag, int jitter, int loss)
		{
			// Rebuilt from native code (token 0x06001208, RVA 0x307FF54)
			lagOut = lag; lagIn = lag;
			enabledSim = true;
			jitterOut = jitter; jitterIn = jitter;
			lossOut = loss; lossIn = loss;
		}

		private void Apply(PhotonPeer peer)
		{
			// Rebuilt from native code (token 0x06001209, RVA 0x307FF6C)
			var networkSimulationSettings = peer.NetworkSimulationSettings;
			networkSimulationSettings.OutgoingLag = lagOut;
			networkSimulationSettings.IncomingLag = lagIn;
			networkSimulationSettings.OutgoingJitter = jitterOut;
			networkSimulationSettings.IncomingJitter = jitterIn;
			networkSimulationSettings.OutgoingLossPercentage = lossOut;
			networkSimulationSettings.IncomingLossPercentage = lossIn;
			peer.IsSimulationEnabled = enabledSim;
		}
	}
}
