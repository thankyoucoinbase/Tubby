using System;
using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class ConsoleModule : GrahamVRAdminModule
	{
		private struct Entry
		{
			public string message;

			public LogType type;

			public float time;

			public int repeat;
		}

		private const int Capacity = 200;

		private readonly Entry[] entries;

		private readonly GrahamVRAdminText line;

		private int next;

		private int count;

		private int infoCount;

		private int warningCount;

		private int errorCount;

		private bool showInfo;

		private bool showWarnings;

		private bool showErrors;

		private bool capture;

		private bool subscribed;

		private static readonly string[] InfoLabels;

		private static readonly string[] WarnLabels;

		private static readonly string[] ErrorLabels;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001182, RVA 0x30766FC)
				return "Debug";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001183, RVA 0x307673C)
				return "Console";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001184, RVA 0x307677C)
				return 40;
			}
		}

		public override bool Wide
		{
			get
			{
				// Rebuilt from native code (token 0x06001185, RVA 0x3076784)
				return true;
			}
		}

		public override string Description
		{
			get
			{
				// Rebuilt from native code (token 0x06001186, RVA 0x307678C)
				return "Unity log messages, newest at the bottom.";
			}
		}

		protected override void OnInit()
		{
			// Rebuilt from native code (token 0x06001187, RVA 0x30767CC)
			Subscribe();
		}

		public override void OnPanelOpened()
		{
			// Rebuilt from native code (token 0x06001188, RVA 0x3076880)
			Subscribe();
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x06001189, RVA 0x3076884)
			if (!subscribed) return;
			UnityEngine.Application.logMessageReceived -= OnLog;
			subscribed = false;
		}

		private void Subscribe()
		{
			// Rebuilt from native code (token 0x0600118A, RVA 0x30767D0)
			if (subscribed) return;
			UnityEngine.Application.logMessageReceived += OnLog;
			subscribed = true;
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x0600118B, RVA 0x3076930)
			var style = gui.Style;
			gui.Toggle(ConsoleModule.Label(ConsoleModule.InfoLabels, infoCount), ref showInfo);
			gui.SameLine(-1f);
			gui.Toggle(ConsoleModule.Label(ConsoleModule.WarnLabels, warningCount), ref showWarnings);
			gui.SameLine(-1f);
			gui.Toggle(ConsoleModule.Label(ConsoleModule.ErrorLabels, errorCount), ref showErrors);
			gui.SameLine(-1f);
			if (gui.Button("Clear", 0)) {
				Clear();
			}
			gui.SameLine(-1f);
			var flag4 = gui.Toggle("Capture", ref capture);
			gui.BeginChild("##console", 190f, true);
			if (count == 0) {
				gui.TextDim("No messages.");
			}
			if (count < 1) {
				gui.EndChild();
				return;
			}
			var local = 0;
			var local2 = 0xC7;
			int num;
			int num2;
			int num3;
			string text;
			int num4;
			float g;
			float r;
			float a;
			float b;
			while (true) {
				var text2 = entries[(local2 + next) % 200].message;
				var num5 = entries[(local2 + next) % 200].repeat;
				if ((entries[(local2 + next) % 200].type | (LogType)4) != (LogType)4 && !(entries[(local2 + next) % 200].type == UnityEngine.LogType.Assert)) {
					if (entries[(local2 + next) % 200].type != UnityEngine.LogType.Warning) {
						if (!showInfo) {
							if (local + 1 < count) {
								local++;
								local2--;
								continue;
							}
							gui.EndChild();
							return;
						}
						num2 = 1;
						num3 = 0;
					} else {
						num = 1;
						if (!showWarnings) {
							if (local + 1 < count) {
								local++;
								local2--;
								continue;
							}
							gui.EndChild();
							return;
						}
						num2 = num;
						num3 = 1;
					}
				} else {
					if (!showErrors) {
						if (local + 1 < count) {
							local++;
							local2--;
							continue;
						}
						break;
					}
					if (entries[(local2 + next) % 200].type == UnityEngine.LogType.Warning) {
						num = 0;
						if (!showWarnings) {
							if (local + 1 < count) {
								local++;
								local2--;
								continue;
							}
							gui.EndChild();
							return;
						}
						num2 = num;
						num3 = 1;
					} else {
						num2 = 0;
						num3 = 0;
					}
				}
				line.length = 0;
				var grahamVRAdminText = line.Append(entries[(local2 + next) % 200].time, 1).PadLeftFrom(0, 7).Append("  ");
				if (text2 != null) {
					text = text2;
				} else {
					text = string.Empty;
				}
				var num6 = text.IndexOf('\n');
				if (num6 >= 0) {
					num4 = num6;
				} else {
					num4 = text.Length;
				}
				line.Append(text, 0, System.Math.Min(num4, 140));
				if (!(num5 < 2)) {
					var grahamVRAdminText3 = line.Append("  (x").Append(num5).Append(')');
				}
				if (num2 == 0) {
					g = style.error.g;
					r = style.error.r;
					a = style.error.a;
					b = style.error.b;
					gui.Text(line, new Color(r, g, b, a));
					if (local + 1 < count) {
						local++;
						local2--;
						continue;
					}
					gui.EndChild();
					return;
				}
				if ((num3 & (1L << 0)) == 0) {
					g = style.text.g;
					r = style.text.r;
					a = style.text.a;
					b = style.text.b;
					gui.Text(line, new Color(r, g, b, a));
					if (local + 1 < count) {
						local++;
						local2--;
						continue;
					}
					gui.EndChild();
					return;
				}
				g = style.warning.g;
				r = style.warning.r;
				a = style.warning.a;
				b = style.warning.b;
				gui.Text(line, new Color(r, g, b, a));
				if (local + 1 < count) {
					local++;
					local2--;
					continue;
				}
				gui.EndChild();
				return;
			}
			gui.EndChild();
		}

		private static string[] MakeLabels(string name)
		{
			// Rebuilt from native code (token 0x0600118C, RVA 0x3076DF4)
			var array = new string[101];
			int num = 0;
			var local = 0;
			while (true) {
				var array2 = new string[] { name, " ", num.ToString(), "###", name };
				array[(int)local] = string.Concat(array2);
				var local2 = num + 1;
				num = local2;
				if (local2 < 100) {
					local = local2;
					continue;
				}
				break;
			}
			array[100] = name + " 99+###" + name;
			return array;
		}

		private static string Label(string[] labels, int value)
		{
			// Rebuilt from native code (token 0x0600118D, RVA 0x3076D88)
			return labels[(int)(value < 0 ? 0 : (value < labels.Length - 1 ? value : labels.Length - 1))];
		}

		private void Clear()
		{
			// Rebuilt from native code (token 0x0600118E, RVA 0x3076DC8)
			var entryArray = entries;
			next = 0; count = 0; infoCount = 0; warningCount = 0;
			errorCount = 0;
			System.Array.Clear(entryArray, 0, entryArray.Length);
		}

		private void OnLog(string message, string stackTrace, LogType type)
		{
			// Rebuilt from native code (token 0x0600118F, RVA 0x3076FE8)
			if (!capture)
			{
				return;
			}
			switch (type)
			{
				case LogType.Error:
				case LogType.Assert:
				case LogType.Exception:
					errorCount++;
					break;
				case LogType.Warning:
					warningCount++;
					break;
				default:
					infoCount++;
					break;
			}
			if (count > 0)
			{
				int last = (next + Capacity - 1) % Capacity;
				if (entries[last].type == type && string.Equals(entries[last].message, message, StringComparison.Ordinal))
				{
					entries[last].repeat++;
					entries[last].time = Time.realtimeSinceStartup;
					return;
				}
			}
			entries[next] = new Entry
			{
				message = message,
				type = type,
				time = Time.realtimeSinceStartup,
				repeat = 1
			};
			next = (next + 1) % Capacity;
			count = Mathf.Min(count + 1, Capacity);
		}

		public ConsoleModule()
		{
			// Rebuilt from native code (token 0x06001190, RVA 0x30771E0)
			entries = new Entry[200];
			line = new GrahamVRAdminText(160);
			showInfo = true; showWarnings = true; showErrors = true; capture = true;
		}

		static ConsoleModule()
		{
			// Rebuilt from native code (token 0x06001191, RVA 0x307728C)
			ConsoleModule.InfoLabels = ConsoleModule.MakeLabels("Info");
			ConsoleModule.WarnLabels = ConsoleModule.MakeLabels("Warn");
			ConsoleModule.ErrorLabels = ConsoleModule.MakeLabels("Error");
		}
	}
}
