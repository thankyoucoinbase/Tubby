using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GrahamVR.BTM
{
	[CreateAssetMenu(menuName = "Tubby/BTM Monster Catalog")]
	public class GrahamVRBtmMonsterCatalog : ScriptableObject
	{
		[Flags]
		public enum Category
		{
			None = 0,
			Arms = 1,
			Legs = 2,
			Ability = 4
		}

		public enum Ability
		{
			None = 0,
			TwitchDash = 1,
			GroundPound = 2,
			Charge = 3,
			LongPinch = 4
		}

		[Serializable]
		public class Monster
		{
			public string id;

			public string displayName;

			public string itemId;

			public int price;

			public bool isDefault;

			public Category categories;

			[Range(1f, 5f)]
			public int tier;

			[TextArea]
			public string tagline;

			public string abilityName;

			[TextArea]
			public string abilityText;

			public string moves;

			public string size;

			public string reach;

			public string speed;

			public Texture2D render;

			public GameObject model;

			[Header("In the round")]
			public GameObject prefab;

			public float walkSpeed;

			public float reachMultiplier;

			public float pullMultiplier;

			public float sizeMultiplier;

			public Ability ability;

			public Monster()
			{
				// Rebuilt from native code (token 0x06000DDF, RVA 0x3011C2C)
				tier = 1;
				moves = "JOYSTICK (LEGS)";
				size = "NORMAL";
				reach = "NORMAL";
				speed = "3.5 M/S WALK";
				walkSpeed = 3.5f; reachMultiplier = 1f; pullMultiplier = 1f; sizeMultiplier = 1f;
			}
		}

		public List<Monster> monsters;

		private static GrahamVRBtmMonsterCatalog cached;

		public const string PrefKey = "btm_monster";

		public const string PropKey = "btmMon";

		public Monster Default
		{
			get
			{
				// Rebuilt from native code (token 0x06000DD7, RVA 0x3011528)
				Monster monster;
				var list = monsters;
				var monster2 = list.Find(m => {
					if (m == null) {
						return false;
					}
					return m.isDefault != false;
				});
				if (monster2 == null) {
					if (monsters.Count < 1) {
						monster = null;
						return monster;
					}
					return monsters[0];
				}
				monster = monster2;
				return monster;
			}
		}

		public static string SelectedId
		{
			get
			{
				// Rebuilt from native code (token 0x06000DDB, RVA 0x3011880)
				string id;
				var grahamVRBtmMonsterCatalog = GrahamVRBtmMonsterCatalog.Load();
				var string2 = PlayerPrefs.GetString("btm_monster", "");
				if ((bool)grahamVRBtmMonsterCatalog) {
					var monster2 = grahamVRBtmMonsterCatalog.Find(string2);
					if (monster2 != null && GrahamVRBtmMonsterCatalog.Owns(monster2)) {
						id = monster2.id;
						return id;
					}
				}
				if (!(bool)grahamVRBtmMonsterCatalog) {
					id = "";
					return id;
				}
				var default2 = grahamVRBtmMonsterCatalog.Default;
				if (default2 == null) {
					id = "";
					return id;
				}
				id = default2.id;
				return id;
			}
		}

		public static event Action SelectionChanged;

		public static GrahamVRBtmMonsterCatalog Load()
		{
			// Rebuilt from native code (token 0x06000DD5, RVA 0x3011364)
			if (!((bool)GrahamVRBtmMonsterCatalog.cached)) {
				GrahamVRBtmMonsterCatalog.cached = UnityEngine.Resources.Load<GrahamVRBtmMonsterCatalog>("BTM/BtmMonsterCatalog");
			}
			return GrahamVRBtmMonsterCatalog.cached;
		}

		public Monster Find(string id)
		{
			// Rebuilt from native code (token 0x06000DD6, RVA 0x301143C)
			return monsters.Find(m => {
				if (m == null) {
					return false;
				}
				return String.Equals(m.id, id, StringComparison.OrdinalIgnoreCase);
			});
		}

		public static bool Owns(Monster m)
		{
			// Rebuilt from native code (token 0x06000DD8, RVA 0x3011688)
			bool flag;
			if (m == null) {
				flag = false;
				return flag;
			}
			if (!m.isDefault) {
				return GrahamVR.Networking.GrahamVRPlayFab.Owns(m.itemId);
			}
			flag = true;
			return flag;
		}

		public static void Select(string id)
		{
			// Rebuilt from native code (token 0x06000DDC, RVA 0x301199C)
			var grahamVRBtmMonsterCatalog = GrahamVRBtmMonsterCatalog.Load();
			if (!(bool)grahamVRBtmMonsterCatalog) return;
			var monster = grahamVRBtmMonsterCatalog.Find(id);
			if (monster == null) return;
			if (!GrahamVRBtmMonsterCatalog.Owns(monster)) return;
			PlayerPrefs.SetString("btm_monster", monster.id);
			PlayerPrefs.Save();
			GrahamVRBtmMonsterCatalog.PublishSelection();
			GrahamVRBtmMonsterCatalog.SelectionChanged?.Invoke();
		}

		public static void PublishSelection()
		{
			// Rebuilt from native code (token 0x06000DDD, RVA 0x3011A98)
			if (Photon.Pun.PhotonNetwork.LocalPlayer == null) return;
			var localPlayer = Photon.Pun.PhotonNetwork.LocalPlayer;
			var hashtable = new ExitGames.Client.Photon.Hashtable();
			hashtable.Add("btmMon", GrahamVRBtmMonsterCatalog.SelectedId);
			localPlayer.SetCustomProperties(hashtable, null, null);
		}

		public GrahamVRBtmMonsterCatalog()
		{
			// Rebuilt from native code (token 0x06000DDE, RVA 0x3011BA4)
			monsters = new List<Monster>();
		}
	}
}
