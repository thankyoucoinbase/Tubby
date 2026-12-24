using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace GrahamVR.Networking
{
	public static class GrahamVRModPass
	{
		[Serializable]
		private class Header
		{
			public string alg;
		}

		[Serializable]
		private class Claims
		{
			public string typ;

			public string sub;

			public string role;

			public long exp;
		}

		public const string PropertyKey = "modPass";

		private static RSA key;

		private static readonly Dictionary<string, (string role, long exp)> checkedPasses;

		public static string LocalPass { get; private set; }

		public static string LocalRole { get; private set; }

		public static bool LocalIsModerator
		{
			get
			{
				// Rebuilt from native code (token 0x06000994, RVA 0x2FAB898)
				if (GrahamVRModPass.LocalRole == null) {
					return false;
				}
				return GrahamVRModPass.IsModerator(PhotonNetwork.LocalPlayer);
			}
		}

		public static void OnAuthResponse(Dictionary<string, object> data)
		{
			// Rebuilt from native code (token 0x06000995, RVA 0x2FAB9DC)
			LocalPass = null;
			LocalRole = null;
			if (data != null && data.TryGetValue("modPass", out object value) && value is string pass && Check(pass, PhotonNetwork.AuthValues?.UserId, out string role)) {
				LocalPass = pass;
				LocalRole = role;
			}
			Hashtable props = new Hashtable();
			props["modPass"] = LocalPass;
			props["staffTag"] = GrahamVRStaffTag.LocalShown;
			PhotonNetwork.LocalPlayer.SetCustomProperties(props);
		}

		public static bool IsModerator(Player player)
		{
			// Rebuilt from native code (token 0x06000996, RVA 0x2FAB97C)
			return GrahamVRModPass.RoleOf(player) != null;
		}

		public static bool IsAdmin(Player player)
		{
			// Rebuilt from native code (token 0x06000997, RVA 0x2FAC33C)
			if (GrahamVRModPass.RoleOf(player) != "admin") {
				return GrahamVRModPass.RoleOf(player) == "owner";
			}
			return true;
		}

		public static bool IsOwner(Player player)
		{
			// Rebuilt from native code (token 0x06000998, RVA 0x2FAC3FC)
			return GrahamVRModPass.RoleOf(player) == "owner";
		}

		public static string RoleOf(Player player)
		{
			// Rebuilt from native code (token 0x06000999, RVA 0x2FAC22C)
			if (player == null || String.IsNullOrEmpty(player.UserId)) return null;
			string pass = player.CustomProperties != null && player.CustomProperties.TryGetValue("modPass", out object value) ? value as string : null;
			return Check(pass, player.UserId, out string role) ? role : null;
		}

		private static bool Check(string pass, string userId, out string role)
		{
			// Rebuilt from native code (token 0x0600099A, RVA 0x2FABD4C)
			role = null;
			if (String.IsNullOrEmpty(pass) || String.IsNullOrEmpty(userId) || pass.Length > 2048) return false;
			long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			string cacheKey = userId + "|" + pass;
			if (checkedPasses.TryGetValue(cacheKey, out (string role, long exp) cached)) {
				if (cached.exp <= now) return false;
				role = cached.role;
				return role != null;
			}
			string[] parts = pass.Split('.');
			if (parts.Length != 3 || !VerifySignature(parts)) {
				checkedPasses[cacheKey] = (null, long.MaxValue);
				return false;
			}
			Claims claims;
			try {
				claims = JsonUtility.FromJson<Claims>(Encoding.UTF8.GetString(B64(parts[1])));
			} catch {
				return false;
			}
			bool ok = claims != null && claims.typ == "tubby-mod" && claims.sub == userId && claims.exp > now && (claims.role == "moderator" || claims.role == "admin" || claims.role == "owner");
			checkedPasses[cacheKey] = ok ? (claims.role, claims.exp) : (null, long.MaxValue);
			if (!ok) return false;
			role = claims.role;
			return true;
		}

		private static bool VerifySignature(string[] parts)
		{
			// Rebuilt from native code (token 0x0600099B, RVA 0x2FAC470)
			try {
				Header header = JsonUtility.FromJson<Header>(Encoding.UTF8.GetString(B64(parts[0])));
				if (header == null || header.alg != "RS256") return false;
				if (key == null) {
					GrahamVRSecureLoginSettings settings = Resources.Load<GrahamVRSecureLoginSettings>("SecureLogin");
					if (settings == null || String.IsNullOrEmpty(settings.SigningKeyN)) {
						Debug.LogWarning("[Mod Pass] No public key in SecureLogin settings.");
						return false;
					}
					key = RSA.Create();
					key.ImportParameters(new RSAParameters {
						Modulus = B64(settings.SigningKeyN),
						Exponent = B64(settings.SigningKeyE)
					});
				}
				byte[] data = Encoding.ASCII.GetBytes(parts[0] + "." + parts[1]);
				return key.VerifyData(data, B64(parts[2]), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
			} catch (Exception e) {
				Debug.LogWarning("[Mod Pass] " + e.Message);
				return false;
			}
		}

		private static byte[] B64(string s)
		{
			// Rebuilt from native code (token 0x0600099C, RVA 0x2FAC9AC)
			string num;
			string text;
			var text2 = s.Replace('-', '+').Replace('_', '/');
			if (text2.Length % 4 == 2) {
				num = "==";
				text = text2 + num;
				return Convert.FromBase64String(text);
			}
			if (text2.Length % 4 != 3) {
				text = text2;
				return Convert.FromBase64String(text);
			}
			num = "=";
			text = text2 + num;
			return Convert.FromBase64String(text);
		}

		static GrahamVRModPass()
		{
			// Rebuilt from native code (token 0x0600099D, RVA 0x2FACAA0)
			GrahamVRModPass.checkedPasses = new Dictionary<string, System.ValueTuple<string, long>>();
		}
	}
}
