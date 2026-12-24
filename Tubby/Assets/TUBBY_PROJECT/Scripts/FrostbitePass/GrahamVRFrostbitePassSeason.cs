using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Company
{
	[CreateAssetMenu(menuName = "Tubby/Frostbite Pass Season", fileName = "Frostbite Pass Season")]
	public class GrahamVRFrostbitePassSeason : ScriptableObject
	{
		[Serializable]
		public class Reward
		{
			public bool premium;

			public string displayName;

			public string itemId;

			[Min(0f)]
			public int gold;

			public Sprite icon;

			public bool HasReward
			{
				get
				{
					// Rebuilt from native code (token 0x06001389, RVA 0x309C148)
					bool flag;
					if (!String.IsNullOrEmpty(itemId)) {
						flag = true;
					} else {
						flag = gold > 0;
					}
					return flag;
				}
			}

			public Reward()
			{
				// Rebuilt from native code (token 0x0600138A, RVA 0x309E5C0)
				displayName = "";
				itemId = "";
			}
		}

		[Header("Season")]
		public int season;

		public string endsUtc;

		[Header("Levels")]
		public int xpPerLevel;

		public int levelCostGold;

		public int playXp;

		public int playXpSeconds;

		[Header("Premium (a Meta durable add-on)")]
		public string premiumSku;

		public string premiumItemId;

		[Header("Rewards (one per level, 7 per page)")]
		public List<Reward> rewards;

		public const int PerPage = 7;

		public int Levels
		{
			get
			{
				// Rebuilt from native code (token 0x06001383, RVA 0x309BD04)
				return rewards.Count;
			}
		}

		public int Pages
		{
			get
			{
				// Rebuilt from native code (token 0x06001384, RVA 0x309C20C)
				return (Mathf.Ceil((float)rewards.Count / 7f) != float.PositiveInfinity ? (Mathf.CeilToInt((float)rewards.Count / 7f) > 1 ? Mathf.CeilToInt((float)rewards.Count / 7f) : 1) : 1);
			}
		}

		public DateTime EndsUtc
		{
			get
			{
				// Rebuilt from native code (token 0x06001385, RVA 0x309CFAC)
				DateTime dateTime;
				DateTime dateTime2 = default;
				if (!DateTime.TryParse(endsUtc, System.Globalization.CultureInfo.InvariantCulture, (System.Globalization.DateTimeStyles)0x50, out dateTime2)) {
					dateTime = DateTime.UtcNow.AddDays(30.0);
				} else {
					dateTime = dateTime2;
				}
				return dateTime;
			}
		}

		public int LevelForXp(int xp)
		{
			// Rebuilt from native code (token 0x06001386, RVA 0x309BD4C)
			var levels = this.Levels;
			return ((ulong)(xp / (xpPerLevel > 1 ? xpPerLevel : 1)) <= (ulong)0x7FFFFFFE ? (xp / (xpPerLevel > 1 ? xpPerLevel : 1) + 1 >= (levels > 1 ? levels : 1) ? (levels > 1 ? levels : 1) : xp / (xpPerLevel > 1 ? xpPerLevel : 1) + 1) : 1);
		}

		public string ToTitleDataJson()
		{
			// Rebuilt from native code (token 0x06001387, RVA 0x309E08C)
			var stringBuilder = new System.Text.StringBuilder();
			var stringBuilder2 = stringBuilder.Append("{\n  \"season\": ").Append(season).Append(",\n  \"ends\": \"").Append(endsUtc).Append('"').Append(",\n  \"xpPerLevel\": ").Append(xpPerLevel).Append(",\n  \"levelCost\": ").Append(levelCostGold).Append(",\n  \"premiumItem\": \"").Append(premiumItemId).Append('"').Append(",\n  \"playXp\": ").Append(playXp).Append(",\n  \"playXpSeconds\": ").Append(playXpSeconds).Append(",\n  \"rewards\": [\n");
			for (int local = 0; local < rewards.Count; local++) {
				var reward = rewards[local];
				var stringBuilder3 = stringBuilder.Append("    { \"premium\": ");
				var stringBuilder4 = stringBuilder3.Append((reward.premium == false ? "false" : "true"));
				var stringBuilder5 = stringBuilder4.Append(", \"item\": \"").Append((reward.itemId == null ? "" : reward.itemId)).Append('"').Append(", \"gold\": ").Append(reward.gold).Append(" }");
				stringBuilder5.Append((local + 1 < rewards.Count ? ",\n" : "\n"));
			}
			var stringBuilder7 = stringBuilder.Append("  ]\n}");
			return stringBuilder.ToString();
		}

		public GrahamVRFrostbitePassSeason()
		{
			// Rebuilt from native code (token 0x06001388, RVA 0x309E4B0)
			season = 1;
			endsUtc = "2027-05-13T00:00:00Z";
			premiumSku = "frostbite_pass_s1";
			xpPerLevel = 2900; levelCostGold = 1000; playXp = 100; playXpSeconds = 300;
			premiumItemId = "FROSTBITEPASS_S1";
			rewards = new List<Reward>();
		}
	}
}
