namespace GrahamVR.Admin.Modules
{
	public sealed class MemoryModule : GrahamVRAdminModule
	{
		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x0600116F, RVA 0x307591C)
				return "Debug";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001170, RVA 0x307595C)
				return "Memory";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001171, RVA 0x307599C)
				return 10;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x06001172, RVA 0x30759A4)
			var fmt = gui.Fmt;
			fmt.length = 0;
			fmt.AppendBytes(UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong());
			gui.Value("Allocated", fmt);
			var fmt2 = gui.Fmt;
			fmt2.length = 0;
			fmt2.AppendBytes(UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong());
			gui.Value("Reserved", fmt2);
			var fmt3 = gui.Fmt;
			fmt3.length = 0;
			var grahamVRAdminText3 = fmt3.AppendBytes(UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong()).Append(" / ");
			fmt3.AppendBytes(UnityEngine.Profiling.Profiler.GetMonoHeapSizeLong());
			gui.Value("Managed heap", fmt3);
			gui.Value("GC collections", System.GC.CollectionCount(0), null);
			var fmt4 = gui.Fmt;
			fmt4.length = 0;
			var grahamVRAdminText5 = fmt4.Append((int)UnityEngine.SystemInfo.systemMemorySize).Append(" MB");
			gui.Value("System memory", fmt4);
			var num = gui.SplitWidth(2);
			if (gui.ConfirmButton("Force GC", num)) {
				System.GC.Collect();
			}
			gui.SameLine(-1f);
			if (!gui.ConfirmButton("Unload unused assets", num)) return;
			UnityEngine.Resources.UnloadUnusedAssets();
		}
	}
}
