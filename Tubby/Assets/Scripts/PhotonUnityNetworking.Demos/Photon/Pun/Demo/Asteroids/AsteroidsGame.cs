using UnityEngine;

namespace Photon.Pun.Demo.Asteroids
{
	public class AsteroidsGame
	{
		public const float ASTEROIDS_MIN_SPAWN_TIME = 5f;

		public const float ASTEROIDS_MAX_SPAWN_TIME = 10f;

		public const float PLAYER_RESPAWN_TIME = 4f;

		public const int PLAYER_MAX_LIVES = 3;

		public const string PLAYER_LIVES = "PlayerLives";

		public const string PLAYER_READY = "IsPlayerReady";

		public const string PLAYER_LOADED_LEVEL = "PlayerLoadedLevel";

		public static Color GetColor(int colorChoice)
		{
			// Rebuilt from native code (token 0x0600028D, RVA 0x577FE9C)
			float num = default;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			float num5 = default;
			float num6 = default;
			switch (colorChoice) {
				case 0:
					num4 = 1f;
					num5 = 0;
					num6 = 0;
					return new Color(num4, num5, num6, 1f);
				case 1:
					num4 = 0;
					num5 = 1f;
					num6 = 0;
					return new Color(num4, num5, num6, 1f);
				case 2:
					num2 = 0;
					num3 = 0;
					num4 = num2;
					num5 = num3;
					num6 = 1f;
					return new Color(num4, num5, num6, 1f);
				case 3:
					return new Color(1f, 0.92156863f, 0.015686275f, 1f);
				case 4:
					num = 0;
					num2 = num;
					num3 = 1f;
					num4 = num2;
					num5 = num3;
					num6 = 1f;
					return new Color(num4, num5, num6, 1f);
				case 5:
					return new Color(0.5f, 0.5f, 0.5f, 1f);
				case 6:
					num2 = 1f;
					num3 = 0;
					num4 = num2;
					num5 = num3;
					num6 = 1f;
					return new Color(num4, num5, num6, 1f);
				case 7:
					num = 1f;
					num2 = num;
					num3 = 1f;
					num4 = num2;
					num5 = num3;
					num6 = 1f;
					return new Color(num4, num5, num6, 1f);
			}
			num4 = 0;
			num5 = 0;
			num6 = 0;
			return new Color(num4, num5, num6, 1f);
		}
	}
}
