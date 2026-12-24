using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace GrahamVR.Networking
{
	public static class GrahamVRDeviceChecks
	{
		public const int FridaMemory = 1;

		public const int FridaThread = 2;

		public const int FridaPort = 4;

		public const int SuFile = 8;

		public const int Debugger = 16;

		public static Task<int> Scan()
		{
			// Rebuilt from native code (token 0x060008C7, RVA 0x2F9F874)
			return Task.Run(() => {
				int flags = InProcess();
				if (PortOpen(27042)) {
					flags |= FridaPort;
				}
				foreach (string path in new string[] { "/system/bin/su", "/system/xbin/su", "/sbin/su", "/data/local/tmp/su", "/data/adb/magisk", "/data/adb/ksu" }) {
					try {
						if (File.Exists(path) || Directory.Exists(path)) {
							flags |= SuFile;
							break;
						}
					} catch {
					}
				}
				foreach (string line in Lines("/proc/self/status")) {
					if (line.StartsWith("TracerPid:", StringComparison.Ordinal)) {
						if (line.Substring(10).Trim() != "0") {
							flags |= Debugger;
						}
						break;
					}
				}
				return flags;
			});
		}

		public static string OsPatch()
		{
			// Rebuilt from native code (token 0x060008C8, RVA 0x2F9F988)
			string text = default;
			string static2;
			try {
				using (var androidJavaClass2 = new UnityEngine.AndroidJavaClass("android.os.Build$VERSION")) {
					static2 = androidJavaClass2.GetStatic<string>("SECURITY_PATCH");
				}
				text = (static2 == null ? "" : static2);
			} catch {
				text = "";
			}
			return text;
		}

		public static IEnumerator Watch()
		{
			// Rebuilt from native code (token 0x060008C9, RVA 0x2F9FC00; MoveNext 0x2FA0B5C)
			while (true) {
				yield return new UnityEngine.WaitForSecondsRealtime(45f);
				Task<int> scan = Task.Run(new Func<int>(InProcess));
				while (!scan.IsCompleted) {
					yield return null;
				}
				if (!scan.IsFaulted && scan.Result != 0) {
					Photon.Pun.PhotonNetwork.AuthValues = null;
					Photon.Pun.PhotonNetwork.Disconnect();
					yield break;
				}
			}
		}

		private static int InProcess()
		{
			// Rebuilt from native code (token 0x060008CA, RVA 0x2F9FC80)
			int flags = 0;
			foreach (string line in Lines("/proc/self/maps")) {
				if (IsFrida(line)) {
					flags |= FridaMemory;
					break;
				}
			}
			try {
				foreach (string task in Directory.GetDirectories("/proc/self/task")) {
					foreach (string line in Lines(task + "/comm")) {
						if (line.StartsWith("gum-js", StringComparison.Ordinal) || line.StartsWith("pool-frida", StringComparison.Ordinal)) {
							return flags | FridaThread;
						}
					}
				}
			} catch {
			}
			return flags;
		}

		private static bool IsFrida(string s)
		{
			// Rebuilt from native code (token 0x060008CB, RVA 0x2FA036C)
			bool num;
			if (s.IndexOf("frida-", StringComparison.OrdinalIgnoreCase) < 0) {
				if (s.IndexOf("frida_", StringComparison.OrdinalIgnoreCase) < 0) {
					if (s.IndexOf("libfrida", StringComparison.OrdinalIgnoreCase) < 0) {
						num = (int)s.IndexOf("re.frida", StringComparison.OrdinalIgnoreCase) >= 0;
						return num;
					}
				}
			}
			num = true;
			return num;
		}

		private static List<string> Lines(string path)
		{
			// Rebuilt from native code (token 0x060008CC, RVA 0x2FA0078)
			var list = new List<string>();
			try {
				using (var streamReader2 = new System.IO.StreamReader(new System.IO.FileStream(path, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.ReadWrite))) {
					while (true) {
						var text = streamReader2.ReadLine();
						if (text == null) {
							break;
						}
						list.Add(text);
					}
				}
			} catch {
			}
			return list;
		}

		private static bool PortOpen(int port)
		{
			// Rebuilt from native code (token 0x060008CD, RVA 0x2FA045C)
			bool connected;
			bool flag = false;
			try {
				using (var tcpClient2 = new System.Net.Sockets.TcpClient()) {
					if (!tcpClient2.ConnectAsync("127.0.0.1", port).Wait(300)) {
						connected = false;
					} else {
						connected = tcpClient2.Connected;
					}
				}
				flag = connected;
			} catch {
				flag = false;
			}
			return flag;
		}
	}
}
