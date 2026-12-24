using System.Collections.Generic;
using GrahamVR.Networking;
using TMPro;
using UnityEngine;

namespace GrahamVR.Quests
{
	public class GrahamVRQuestBoard : MonoBehaviour
	{
		public TMP_Text[] rows;

		public TMP_Text[] subs;

		public GrahamVRQuestClaimButton[] buttons;

		public TMP_Text resetText;

		public float refreshSeconds;

		private float nextRefresh;

		private int lastMinutes;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x0600071E, RVA 0x2F723F4)
			GrahamVRQuests.Updated += Show;
			Show();
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x0600071F, RVA 0x2F72A28)
			GrahamVRQuests.Updated -= Show;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000720, RVA 0x2F72BA4)
			if (Time.realtimeSinceStartup >= nextRefresh && GrahamVRPlayFab.LoggedIn)
			{
				nextRefresh = Time.realtimeSinceStartup + refreshSeconds;
				GrahamVRQuests.Refresh();
			}
			if (!(bool)resetText || !(GrahamVRQuests.FetchedAt > 0f))
			{
				return;
			}
			int left = Mathf.Max(GrahamVRQuests.EndsIn - (int)(Time.realtimeSinceStartup - GrahamVRQuests.FetchedAt), 0);
			if (left / 60 == lastMinutes)
			{
				return;
			}
			lastMinutes = left / 60;
			resetText.text = "New quests in <color=#FFE24A>" + left / 86400 + "d " + left / 3600 % 24 + "h " + left / 60 % 60 + "m</color>";
		}

		private static string Extra(GrahamVRQuests.Quest q)
		{
			// Rebuilt from native code (token 0x06000721, RVA 0x2F73158)
			if (!System.String.IsNullOrEmpty(q.itemName)) {
				return " + <color=#C77DFF>" + q.itemName + "</color>";
			}
			return "";
		}

		private void Show()
		{
			// Rebuilt from native code (token 0x06000722, RVA 0x2F72578)
			List<GrahamVRQuests.Quest> list = GrahamVRQuests.List;
			for (int i = 0; i < rows.Length; i++)
			{
				GrahamVRQuests.Quest q = i < list.Count ? list[i] : null;
				if ((bool)rows[i])
				{
					rows[i].text = q != null ? q.text : (i == 0 ? "Loading quests..." : "");
				}
				if (i < subs.Length && (bool)subs[i])
				{
					subs[i].text = q == null ? "" : (q.claimed ? "<color=#7CFF7C>Claimed! Come back next week.</color>" : (q.Done ? "Done! Hold your hand in the cube to claim <color=#FFE24A>" + q.gold + " GOLD</color>" + Extra(q) : "Finish it to earn <color=#FFE24A>" + q.gold + " GOLD</color>" + Extra(q) + "!"));
				}
				if (i < buttons.Length && (bool)buttons[i])
				{
					buttons[i].Set(q);
				}
			}
		}

		public GrahamVRQuestBoard()
		{
			// Rebuilt from native code (token 0x06000723, RVA 0x2F7343C)
			rows = new TMP_Text[5];
			subs = new TMP_Text[5];
			buttons = new GrahamVRQuestClaimButton[5];
			refreshSeconds = 120f;
			lastMinutes = -1;
		}
	}
}
