using ExitGames.Client.Photon;
using Photon.Pun;
using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class TrafficModule : GrahamVRAdminModule
	{
		private const int HistorySize = 120;

		private readonly float[] pingHistory;

		private int pingNext;

		private int pingCount;

		private float nextSample;

		private float nextRate;

		private long lastBytesIn;

		private long lastBytesOut;

		private float bytesInPerSecond;

		private float bytesOutPerSecond;

		private float maxPing;

		private int sendRate;

		private int serializationRate;

		private bool visible;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x060011F7, RVA 0x307EFB8)
				return "Network";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x060011F8, RVA 0x307EFF8)
				return "Traffic";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x060011F9, RVA 0x307F038)
				return 10;
			}
		}

		public override void OnTabShown()
		{
			// Rebuilt from native code (token 0x060011FA, RVA 0x307F040)
			visible = true;
			this.Ticking = true;
			sendRate = Photon.Pun.PhotonNetwork.SendRate;
			serializationRate = Photon.Pun.PhotonNetwork.SerializationRate;
			var photonPeer = TrafficModule.Peer();
			if (photonPeer != null) {
				lastBytesIn = photonPeer.BytesIn;
				lastBytesOut = photonPeer.BytesOut;
			}
			nextRate = UnityEngine.Time.unscaledTime + 1f;
		}

		public override void OnTabHidden()
		{
			// Rebuilt from native code (token 0x060011FB, RVA 0x307F164)
			visible = false;
			this.Ticking = false;
		}

		public override void OnPanelClosed()
		{
			// Rebuilt from native code (token 0x060011FC, RVA 0x307F174)
			this.Ticking = false;
		}

		public override void OnPanelOpened()
		{
			// Rebuilt from native code (token 0x060011FD, RVA 0x307F180)
			this.Ticking = visible;
		}

		public override void OnUpdate()
		{
			// Rebuilt from native code (token 0x060011FE, RVA 0x307F18C)
			float now = Time.unscaledTime;
			if (now >= nextSample)
			{
				nextSample = now + 0.25f;
				pingHistory[pingNext] = PhotonNetwork.IsConnected ? PhotonNetwork.GetPing() : 0f;
				pingNext = (pingNext + 1) % HistorySize;
				pingCount = Mathf.Min(pingCount + 1, HistorySize);
				maxPing = 50f;
				for (int i = 0; i < pingCount; i++)
				{
					maxPing = Mathf.Max(maxPing, pingHistory[i] * 1.2f);
				}
			}
			if (now < nextRate)
			{
				return;
			}
			var peer = Peer();
			if (peer != null)
			{
				long bytesIn = peer.BytesIn;
				long bytesOut = peer.BytesOut;
				float elapsed = now - nextRate + 1f;
				bytesInPerSecond = (bytesIn - lastBytesIn) / elapsed;
				bytesOutPerSecond = (bytesOut - lastBytesOut) / elapsed;
				lastBytesIn = bytesIn;
				lastBytesOut = bytesOut;
			}
			nextRate = now + 1f;
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060011FF, RVA 0x307F358)
			double local;
			double num;
			int num2;
			var num3 = pingNext;
			var local2 = (pingCount < 120 ? 0 : num3);
			var grahamVRAdminText = gui.Fmt.Clear();
			if (pingCount < 1) {
				num2 = 0;
			} else {
				var num4 = (double)pingHistory[(int)((num3 + 119) % 120)];
				var num5 = System.Math.Truncate(num4);
				var num6 = num4 - System.Math.Truncate(num4);
				if (pingHistory[(int)((num3 + 119) % 120)] >= 0) {
					if (num6 != 0.5) {
						num = System.Math.Floor((double)pingHistory[(int)((num3 + 119) % 120)] + 0.5);
						num2 = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
					} else {
						local = 1.0;
						num = (((long)num5 & 1) == 0 ? num5 : num5 + local);
						num2 = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
					}
				} else if (num6 != -0.5) {
					num = System.Math.Ceiling((double)pingHistory[(int)((num3 + 119) % 120)] + -0.5);
					num2 = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
				} else {
					local = -1.0;
					num = (((long)num5 & 1) == 0 ? num5 : num5 + local);
					num2 = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
				}
			}
			var grahamVRAdminText2 = grahamVRAdminText.Append(num2).Append(" ms");
			gui.PlotLines("Ping (30 s)", pingHistory, pingCount, local2, 0, maxPing, 56f, grahamVRAdminText2);
			var photonPeer = TrafficModule.Peer();
			if (photonPeer != null) {
				gui.Value("Download", gui.Fmt.Clear().AppendBytes((bytesInPerSecond == float.PositiveInfinity ? -0x8000000000000000 : (long)bytesInPerSecond)).Append("/s"));
				gui.Value("Upload", gui.Fmt.Clear().AppendBytes((bytesOutPerSecond == float.PositiveInfinity ? -0x8000000000000000 : (long)bytesOutPerSecond)).Append("/s"));
				gui.Value("Total in / out", gui.Fmt.Clear().AppendBytes(photonPeer.BytesIn).Append(" / ").AppendBytes(photonPeer.BytesOut));
				gui.Value("Ping variance", photonPeer.RoundTripTimeVariance, " ms");
				gui.Value("Resent reliable", photonPeer.ResentReliableCommands, null);
				gui.Value("Queued in / out", gui.Fmt.Clear().Append(photonPeer.QueuedIncomingCommands).Append(" / ").Append(photonPeer.QueuedOutgoingCommands));
			}
			if (gui.SliderInt("Send rate", ref sendRate, 1, 60, " /s")) {
				Photon.Pun.PhotonNetwork.SendRate = sendRate;
				if (!(serializationRate <= sendRate)) {
					serializationRate = sendRate;
					Photon.Pun.PhotonNetwork.SerializationRate = sendRate;
				}
			}
			if (!gui.SliderInt("Serialization rate", ref serializationRate, 1, 60, " /s")) {
				gui.TextDim("Rates only change what this client sends.");
				return;
			}
			var minResult = System.Math.Min(serializationRate, sendRate);
			serializationRate = minResult;
			Photon.Pun.PhotonNetwork.SerializationRate = minResult;
			gui.TextDim("Rates only change what this client sends.");
		}

		internal static PhotonPeer Peer()
		{
			// Rebuilt from native code (token 0x06001200, RVA 0x307F0FC)
			Photon.Realtime.LoadBalancingPeer loadBalancingPeer;
			if (Photon.Pun.PhotonNetwork.NetworkingClient == null) {
				loadBalancingPeer = null;
			} else {
				loadBalancingPeer = Photon.Pun.PhotonNetwork.NetworkingClient.LoadBalancingPeer;
			}
			return loadBalancingPeer;
		}

		public TrafficModule()
		{
			// Rebuilt from native code (token 0x06001201, RVA 0x307F944)
			pingHistory = new float[120];
			maxPing = 100f;
			sendRate = 30; serializationRate = 15;
		}
	}
}
