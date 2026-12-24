namespace GrahamVR.Admin
{
	public static class GrahamAdminTabs
	{
		public const string Player = "Player";

		public const string Movement = "Movement";

		public const string Style = "Style";

		public const string Fun = "Fun";

		public const string World = "World";

		public const string Players = "Players";

		public const string Visuals = "Visuals";

		public const string Network = "Network";

		public const string Debug = "Debug";

		public const string Experimental = "Experimental";

		public const string Favorites = "Favorites";

		public const string Settings = "Settings";

		internal static readonly string[] BuiltIn;

		internal static int GroupOf(string tab)
		{
			// Rebuilt from native code (token 0x060010EE, RVA 0x30503F8)
			switch (tab)
			{
				case Player:
				case Movement:
				case Style:
				case Fun:
					return 0;
				case World:
				case Players:
				case Visuals:
					return 1;
				case Favorites:
				case Settings:
					return 3;
				default:
					return 2;
			}
		}

		static GrahamAdminTabs()
		{
			// Rebuilt from native code (token 0x060010EF, RVA 0x3052E2C)
			GrahamAdminTabs.BuiltIn = new string[] { "Player", "Movement", "Style", "Fun", "World", "Players", "Visuals", "Network", "Debug", "Experimental" };
		}
	}
}
