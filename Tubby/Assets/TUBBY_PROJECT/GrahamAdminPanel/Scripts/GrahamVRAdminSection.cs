using System;

namespace GrahamVR.Admin
{
	public sealed class GrahamVRAdminSection
	{
		public string Key;

		public string Name;

		public string Tab;

		public string Description;

		public string Keywords;

		public bool Wide;

		public Func<bool> Visible;

		public Action<GrahamVRAdminGui> Draw;

		public object Owner;

		internal int Id;

		internal float Height;

		internal bool Measured;

		internal bool Collapsed;

		internal int DrawnFrame;

		public bool IsVisible
		{
			get
			{
				// Rebuilt from native code (token 0x060010F0, RVA 0x30530B0)
				if ((object)Visible == null) {
					return true;
				}
				return Visible.Invoke();
			}
		}

		internal bool Matches(string query)
		{
			// Rebuilt from native code (token 0x060010F1, RVA 0x30530D0)
			if (GrahamVRAdminSection.Contains(Name, query)) {
				return true;
			}
			if (GrahamVRAdminSection.Contains(Tab, query)) {
				return true;
			}
			if (!GrahamVRAdminSection.Contains(Description, query)) {
				return GrahamVRAdminSection.Contains(Keywords, query);
			}
			return true;
		}

		private static bool Contains(string text, string query)
		{
			// Rebuilt from native code (token 0x060010F2, RVA 0x3053130)
			bool num;
			if (!String.IsNullOrEmpty(text)) {
				num = (int)text.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
			} else {
				num = false;
			}
			return num;
		}
	}
}
