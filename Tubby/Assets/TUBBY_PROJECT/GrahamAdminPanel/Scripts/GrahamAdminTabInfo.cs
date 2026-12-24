using System.Collections.Generic;

namespace GrahamVR.Admin
{
	public sealed class GrahamAdminTabInfo
	{
		public string Name;

		public GrahamAdminIcon Icon;

		public int Group;

		public readonly List<GrahamVRAdminSection> Sections;

		public GrahamAdminTabInfo()
		{
			// Rebuilt from native code (token 0x060010F4, RVA 0x3050370)
			Sections = new List<GrahamVRAdminSection>();
		}
	}
}
