using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class LocationsModule : GrahamVRAdminModule
	{
		private const string RespawnTag = "RespawnLoc";

		private readonly List<Transform> points;

		private string[] names;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001322, RVA 0x3093660)
				return "World";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001323, RVA 0x30936A0)
				return "Teleport Locations";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001324, RVA 0x30936E0)
				return 20;
			}
		}

		public override void OnTabShown()
		{
			// Rebuilt from native code (token 0x06001325, RVA 0x30936E8)
			Refresh();
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x06001326, RVA 0x3093B14)
			if (points.Count == 0) {
				gui.TextWrapped("No locations. Add Transforms to GrahamAdminPanel > Teleport Points, or tag objects RespawnLoc.");
			}
			var num = gui.SplitWidth(2);
			for (int local = 0; local < points.Count; local++) {
				var transform = points[local];
				if (!((local & 0x80000001) != 1)) {
					gui.SameLine(-1f);
				}
				gui.PushId(local);
				gui.BeginDisabled(transform == null);
				if (gui.Button(names[local], num)) {
					if (transform != null) {
						this.Rig.TeleportFeet(transform.position);
					}
				}
				gui.EndDisabled();
				gui.PopId();
			}
			if (!gui.Button("Refresh list", 0)) return;
			Refresh();
		}

		private void Refresh()
		{
			// Rebuilt from native code (token 0x06001327, RVA 0x30936EC)
			points.Clear();
			var teleportPoints = Panel.teleportPoints;
			if (teleportPoints != null)
			{
				for (int i = 0; i < teleportPoints.Length; i++)
				{
					if (teleportPoints[i] != null && !points.Contains(teleportPoints[i]))
					{
						points.Add(teleportPoints[i]);
					}
				}
			}
			try
			{
				var tagged = GameObject.FindGameObjectsWithTag(RespawnTag);
				for (int i = 0; i < tagged.Length; i++)
				{
					if (!points.Contains(tagged[i].transform))
					{
						points.Add(tagged[i].transform);
					}
				}
			}
			catch (UnityException)
			{
			}
			names = new string[points.Count];
			for (int i = 0; i < points.Count; i++)
			{
				names[i] = points[i].name;
			}
		}

		public LocationsModule()
		{
			// Rebuilt from native code (token 0x06001328, RVA 0x3093D6C)
			points = new List<Transform>();
			names = new string[0];
		}
	}
}
