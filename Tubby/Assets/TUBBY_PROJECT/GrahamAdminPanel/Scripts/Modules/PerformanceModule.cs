using System;
using Unity.Profiling;
using Unity.XR.Oculus;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR.Admin.Modules
{
	public sealed class PerformanceModule : GrahamVRAdminModule
	{
		private ProfilerRecorder mainThread;

		private ProfilerRecorder gcAlloc;

		private ProfilerRecorder drawCalls;

		private ProfilerRecorder batches;

		private ProfilerRecorder setPass;

		private ProfilerRecorder triangles;

		private bool recording;

		private bool oculusMetrics;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001162, RVA 0x3074E90)
				return "Debug";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001163, RVA 0x3074ED0)
				return "Performance";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001164, RVA 0x3074F10)
				return 0;
			}
		}

		public override bool Wide
		{
			get
			{
				// Rebuilt from native code (token 0x06001165, RVA 0x3074F18)
				return true;
			}
		}

		public override string Description
		{
			get
			{
				// Rebuilt from native code (token 0x06001166, RVA 0x3074F20)
				return "Frame rate, frame time and memory.";
			}
		}

		public override void OnTabShown()
		{
			// Rebuilt from native code (token 0x06001167, RVA 0x3074F60)
			StartRecorders();
		}

		public override void OnTabHidden()
		{
			// Rebuilt from native code (token 0x06001168, RVA 0x30751C4)
			StopRecorders();
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x06001169, RVA 0x30752B0)
			StopRecorders();
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x0600116A, RVA 0x30752B4)
			var stats = Panel.Stats;
			var style = gui.Style;
			var overlay = gui.Fmt.Clear().Append(stats.AverageMs, 1).Append(" ms avg  ").Append(stats.WorstMs, 1).Append(" worst");
			float budget = 1000f / Mathf.Max(stats.TargetFps, 1f);
			gui.PlotHistogram("Frame time", stats.FrameMs, stats.Count, stats.Oldest, 0f, budget * 2f, 60f, overlay);
			gui.Value("FPS", gui.Fmt.Clear().Append(stats.Fps, 1).Append(" / ").Append(stats.TargetFps, 0), stats.FpsColor(style));
			gui.Value("Frame budget", budget, 1, " ms");
			RecorderValue(gui, "Main thread", mainThread, 1e-06f, 2, " ms");
			RecorderValue(gui, "GC alloc / frame", gcAlloc, 1f, 0, " B");
			RecorderValue(gui, "Draw calls", drawCalls, 1f, 0, null);
			RecorderValue(gui, "Batches", batches, 1f, 0, null);
			RecorderValue(gui, "SetPass calls", setPass, 1f, 0, null);
			RecorderValue(gui, "Triangles", triangles, 1f, 0, null);
			if (!drawCalls.Valid || drawCalls.LastValue == 0)
			{
				gui.TextDim("Render counters need a Development Build (or the editor).");
			}
			if (!oculusMetrics)
			{
				return;
			}
			gui.SeparatorText("Quest");
			try
			{
				gui.Value("CPU / GPU level", gui.Fmt.Clear().Append(Stats.AdaptivePerformance.CPULevel).Append(" / ").Append(Stats.AdaptivePerformance.GPULevel));
				gui.Value("GPU time", Stats.AdaptivePerformance.GPUAppTime * 1000f, 2, " ms");
				gui.Value("GPU utilization", Stats.PerfMetrics.GPUUtilization * 100f, 0, " %");
				gui.Value("CPU utilization", Stats.PerfMetrics.CPUUtilizationAverage * 100f, 0, " %");
			}
			catch (Exception)
			{
				oculusMetrics = false;
			}
		}

		private void StartRecorders()
		{
			// Rebuilt from native code (token 0x0600116B, RVA 0x3074F64)
			if (recording)
			{
				return;
			}
			recording = true;
			mainThread = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 15);
			gcAlloc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
			drawCalls = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
			batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
			setPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
			triangles = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
			if (Application.platform != RuntimePlatform.Android)
			{
				oculusMetrics = false;
				return;
			}
			oculusMetrics = XRSettings.isDeviceActive;
			if (!oculusMetrics)
			{
				return;
			}
			try
			{
				Stats.PerfMetrics.EnablePerfMetrics(true);
			}
			catch (Exception)
			{
				oculusMetrics = false;
			}
		}

		private void StopRecorders()
		{
			// Rebuilt from native code (token 0x0600116C, RVA 0x30751C8)
			if (!recording)
			{
				return;
			}
			recording = false;
			mainThread.Dispose();
			gcAlloc.Dispose();
			drawCalls.Dispose();
			batches.Dispose();
			setPass.Dispose();
			triangles.Dispose();
			if (!oculusMetrics)
			{
				return;
			}
			try
			{
				Stats.PerfMetrics.EnablePerfMetrics(false);
			}
			catch (Exception)
			{
			}
		}

		private static void RecorderValue(GrahamVRAdminGui gui, string label, ProfilerRecorder recorder, float scale, int decimals, string suffix)
		{
			// Rebuilt from native code (token 0x0600116D, RVA 0x3075850)
			if (!recorder.Valid) {
				gui.Value(label, "n/a");
				return;
			}
			gui.Value(label, (float)recorder.LastValue * scale, decimals, suffix);
		}
	}
}
