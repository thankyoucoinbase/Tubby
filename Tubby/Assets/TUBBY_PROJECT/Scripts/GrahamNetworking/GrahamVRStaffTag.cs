using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace GrahamVR.Networking
{
	public static class GrahamVRStaffTag
	{
		public const string PropertyKey = "staffTag";

		private const string PrefKey = "GrahamVRStaffTagShown";

		public static bool LocalShown
		{
			get
			{
				// Rebuilt from native code (token 0x06000B48, RVA 0x2FC9180)
				return UnityEngine.PlayerPrefs.GetInt("GrahamVRStaffTagShown", 1) == 1;
			}
			set
			{
				// Rebuilt from native code (token 0x06000B49, RVA 0x2FC91D4)
				PlayerPrefs.SetInt("GrahamVRStaffTagShown", value ? 1 : 0);
				if (PhotonNetwork.LocalPlayer == null)
				{
					return;
				}
				PhotonNetwork.LocalPlayer.SetCustomProperties(new Hashtable { ["staffTag"] = value ? 1 : 0 });
			}
		}

		public static string ShownRole(Player player)
		{
			// Rebuilt from native code (token 0x06000B4A, RVA 0x2FC9310)
			string role = GrahamVRModPass.RoleOf(player);
			if (role == null)
			{
				return null;
			}
			if (player.CustomProperties != null && player.CustomProperties.TryGetValue("staffTag", out object shown) && shown is int flag)
			{
				return flag != 0 ? role : null;
			}
			return role;
		}
	}
}
