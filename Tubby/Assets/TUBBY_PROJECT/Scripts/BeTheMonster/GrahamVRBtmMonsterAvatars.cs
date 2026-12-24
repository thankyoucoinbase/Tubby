using System.Collections.Generic;
using GrahamVR.Networking;
using Photon.Realtime;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.Audio;

namespace GrahamVR.BTM
{
	public class GrahamVRBtmMonsterAvatars : MonoBehaviour
	{
		private class Swap
		{
			public string monsterId;

			public GameObject instance;

			public readonly List<Renderer> hidden;

			public readonly List<KeyValuePair<AudioSource, AudioMixerGroup>> voice;

			public Swap()
			{
				// Rebuilt from native code (token 0x06000DD4, RVA 0x3011288)
				hidden = new List<Renderer>();
				voice = new List<KeyValuePair<AudioSource, AudioMixerGroup>>();
			}
		}

		public const string HolderName = "BTM Monsters";

		private readonly Dictionary<Transform, Swap> swaps;

		private readonly Dictionary<Transform, List<KeyValuePair<AudioSource, AudioMixerGroup>>> prey;

		private float nextCheck;

		private static int localMonsterFrame;

		private static GrahamVRBtmMonsterCatalog.Monster localMonster;

		public static GrahamVRBtmMonsterCatalog.Monster LocalMonster
		{
			get
			{
				// Rebuilt from native code (token 0x06000DC7, RVA 0x2FFB50C)
				if (!(GrahamVRBtmMonsterAvatars.localMonsterFrame == Time.frameCount)) {
					GrahamVRBtmMonsterAvatars.localMonster = GrahamVRBtmMonsterAvatars.FindLocalMonster();
					GrahamVRBtmMonsterAvatars.localMonsterFrame = Time.frameCount;
				}
				return GrahamVRBtmMonsterAvatars.localMonster;
			}
		}

		public static GrahamVRBtmMonsterCatalog.Monster MonsterOf(Player p)
		{
			// Rebuilt from native code (token 0x06000DC6, RVA 0x300EB6C)
			GrahamVRBtmMonsterCatalog catalog = GrahamVRBtmMonsterCatalog.Load();
			if (!catalog) {
				return null;
			}
			string id = (p != null && p.CustomProperties.TryGetValue("btmMon", out object v)) ? v as string : null;
			return catalog.Find(id) ?? catalog.Default;
		}

		private static GrahamVRBtmMonsterCatalog.Monster FindLocalMonster()
		{
			// Rebuilt from native code (token 0x06000DC8, RVA 0x300EC84)
			string selectedId;
			GrahamVRBtmMonsterCatalog grahamVRBtmMonsterCatalog;
			GrahamVRBtmMonsterCatalog.Monster monster;
			var instance = GrahamVRBtmRoundManager.Instance;
			if (!GrahamVRBtmTestRoom.LocalTesting) {
				if (!(bool)instance) {
					monster = null;
					return monster;
				}
				if (instance.round.active) {
					if (!instance.LocalIsMonster) {
						monster = null;
						return monster;
					}
					var grahamVRBtmMonsterCatalog2 = GrahamVRBtmMonsterCatalog.Load();
					if (!(bool)grahamVRBtmMonsterCatalog2) {
						monster = null;
						return monster;
					}
					selectedId = GrahamVRBtmMonsterCatalog.SelectedId;
					grahamVRBtmMonsterCatalog = grahamVRBtmMonsterCatalog2;
				} else {
					monster = null;
					return monster;
				}
			} else {
				if (!Photon.Pun.PhotonNetwork.InRoom) {
					monster = null;
					return monster;
				}
				var grahamVRBtmMonsterCatalog3 = GrahamVRBtmMonsterCatalog.Load();
				if (!(bool)grahamVRBtmMonsterCatalog3) {
					monster = null;
					return monster;
				}
				selectedId = GrahamVRBtmTestRoom.TestMonsterId;
				grahamVRBtmMonsterCatalog = grahamVRBtmMonsterCatalog3;
			}
			var monster2 = grahamVRBtmMonsterCatalog.Find(selectedId);
			if (monster2 != null) {
				monster = monster2;
				return monster;
			}
			return grahamVRBtmMonsterCatalog.Default;
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000DC9, RVA 0x300EE40)
			GrahamVRBtmTestRoom.Changed += Recheck;
			if (!(bool)GetComponent<GrahamVRBtmMonsterSize>()) {
				this.gameObject.AddComponent<GrahamVRBtmMonsterSize>();
			}
		}

		private void Recheck()
		{
			// Rebuilt from native code (token 0x06000DCA, RVA 0x300EF68)
			nextCheck = 0f;
			GrahamVRBtmMonsterAvatars.localMonsterFrame = -1;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000DCB, RVA 0x300EFCC)
			if (Time.time < nextCheck) {
				return;
			}
			nextCheck = Time.time + 0.25f;
			GrahamVRBtmRoundManager gm = GrahamVRBtmRoundManager.Instance;
			GrahamVRNetworkManager nm = GrahamVRNetworkManager.Manager;
			List<Transform> monsters = new List<Transform>();
			if (gm && gm.round.active && Photon.Pun.PhotonNetwork.InRoom && nm != null) {
				foreach (int actor in gm.round.monsters) {
					GrahamVRNetworkPlayer p = nm.GetPlayerByActorId(actor);
					if (!p) {
						continue;
					}
					Transform holder = p.transform.Find(HolderName);
					if (!holder) {
						continue;
					}
					GrahamVRBtmMonsterCatalog.Monster m = actor == GrahamVRBtmRoundManager.LocalActor ? LocalMonster : MonsterOf(Photon.Pun.PhotonNetwork.CurrentRoom.GetPlayer(actor));
					if (m == null) {
						continue;
					}
					Transform inst = holder.Find(m.id);
					if (inst) {
						monsters.Add(p.transform);
						Ensure(p.transform, holder, inst.gameObject, m.id);
					}
				}
			}
			if (GrahamVRBtmTestRoom.LocalTesting && Photon.Pun.PhotonNetwork.InRoom && nm != null) {
				GrahamVRNetworkPlayer p = nm.GetPlayerByActorId(GrahamVRBtmRoundManager.LocalActor);
				Transform holder = p ? p.transform.Find(HolderName) : null;
				GrahamVRBtmMonsterCatalog.Monster m = LocalMonster;
				Transform inst = (holder && m != null) ? holder.Find(m.id) : null;
				if (inst && !monsters.Contains(p.transform)) {
					monsters.Add(p.transform);
					Ensure(p.transform, holder, inst.gameObject, m.id);
				}
			}
			if (Photon.Pun.PhotonNetwork.InRoom && nm != null) {
				GrahamVRBtmMonsterCatalog catalog = GrahamVRBtmMonsterCatalog.Load();
				foreach (Player player in Photon.Pun.PhotonNetwork.PlayerList) {
					if (player.IsLocal || !player.CustomProperties.TryGetValue("btmTest", out object v) || !(v is string testId) || testId == "") {
						continue;
					}
					if (gm && gm.round.active && (System.Array.IndexOf(gm.round.monsters, player.ActorNumber) >= 0 || System.Array.IndexOf(gm.round.survivors, player.ActorNumber) >= 0)) {
						continue;
					}
					GrahamVRNetworkPlayer p = nm.GetPlayerByActorId(player.ActorNumber);
					Transform holder = p ? p.transform.Find(HolderName) : null;
					GrahamVRBtmMonsterCatalog.Monster m = catalog ? catalog.Find(testId) : null;
					Transform inst = (holder && m != null) ? holder.Find(m.id) : null;
					if (inst && !monsters.Contains(p.transform)) {
						monsters.Add(p.transform);
						Ensure(p.transform, holder, inst.gameObject, m.id);
					}
				}
			}
			foreach (Transform root in new List<Transform>(swaps.Keys)) {
				if (!root || !monsters.Contains(root)) {
					Restore(root);
				}
			}
			UpdatePrey(nm, monsters);
		}

		private void UpdatePrey(GrahamVRNetworkManager nm, List<Transform> monsters)
		{
			// Rebuilt from native code (token 0x06000DCC, RVA 0x3010654)
			bool num;
			if (!Photon.Pun.PhotonNetwork.InRoom || nm == null) {
				num = false;
			} else {
				num = GrahamVRBtmMonsterAvatars.LocalMonster != null;
			}
			foreach (var current in new List<Transform>(prey.Keys)) {
				if (!num || !(bool)current || !current.gameObject.activeInHierarchy || monsters.Contains(current)) {
					FreePrey(current);
				}
			}
			if (!num) return;
			List<KeyValuePair<AudioSource, AudioMixerGroup>> list = default;
			foreach (var current2 in nm.Players) {
				if (!((bool)current2) || current2.photonView.IsMine || monsters.Contains(current2.transform)) {
					continue;
				}
				if (!prey.TryGetValue(current2.transform, out list)) {
					var dictionary = prey;
					var transform = current2.transform;
					var list3 = new List<KeyValuePair<AudioSource, AudioMixerGroup>>();
					list = list3;
					dictionary[transform] = list3;
				}
				GrahamVRBtmMonsterVoice.Apply(current2.transform, "Prey", list);
			}
		}

		private void FreePrey(Transform root)
		{
			// Rebuilt from native code (token 0x06000DCD, RVA 0x3010C08)
			List<KeyValuePair<AudioSource, AudioMixerGroup>> list = default;
			if (!prey.TryGetValue(root, out list)) return;
			prey.Remove(root);
			GrahamVRBtmMonsterVoice.Restore(list);
		}

		internal static VRIK FindActiveIk(Transform root)
		{
			// Rebuilt from native code (token 0x06000DCE, RVA 0x30009BC)
			VRIK vrik;
			int num;
			int num2;
			int num3;
			VRIK vrik2;
			int num4;
			int num5;
			VRIK vrik3;
			bool enabled;
			var componentsInChildren = root.GetComponentsInChildren<VRIK>(false);
			if (componentsInChildren.Length < 1) {
				vrik3 = null;
			} else {
				VRIK vrik4 = null;
				var local = 0;
				var local2 = 0;
				while (true) {
					var vrik5 = componentsInChildren[(int)local];
					if (!vrik5.gameObject.activeInHierarchy) {
						vrik2 = vrik4;
						num4 = local;
						num5 = local2;
					} else if ((bool)vrik5.transform.parent && vrik5.transform.parent.name == "BTM Monsters") {
						vrik2 = vrik4;
						num4 = local;
						num5 = local2;
					} else {
						var componentsInChildren2 = vrik5.GetComponentsInChildren<SkinnedMeshRenderer>(false);
						if (componentsInChildren2.Length < 1) {
							vrik = vrik4;
							num = local;
							num2 = local2;
							num3 = 0;
						} else {
							var vrik6 = vrik4;
							var local3 = local;
							var local4 = local2;
							var local5 = 0;
							var local6 = 0;
							while (true) {
								enabled = componentsInChildren2[local6].enabled;
								if (local6 + 1 < componentsInChildren2.Length) {
									local5 += (enabled ? 1 : 0);
									local6++;
									continue;
								}
								break;
							}
							vrik = vrik6;
							num = local3;
							num2 = local4;
							num3 = local5 + (enabled ? 1 : 0);
						}
						if (!(num3 > num2) && vrik != null) {
							vrik2 = vrik;
							num4 = num;
							num5 = num2;
						} else {
							vrik2 = vrik5;
							num4 = num;
							num5 = num3;
						}
					}
					if (num4 + 1 < componentsInChildren.Length) {
						vrik4 = vrik2;
						local = num4 + 1;
						local2 = num5;
						continue;
					}
					break;
				}
				vrik3 = vrik2;
			}
			return vrik3;
		}

		private void Ensure(Transform root, Transform holder, GameObject inst, string id)
		{
			// Rebuilt from native code (token 0x06000DCF, RVA 0x300FB94)
			if (swaps.TryGetValue(root, out Swap swap) && swap.monsterId == id && swap.instance == inst && inst.activeSelf) {
				return;
			}
			Restore(root);
			swap = new Swap { monsterId = id, instance = inst };
			foreach (Transform child in holder) {
				if (child.gameObject != inst) {
					child.gameObject.SetActive(false);
				}
			}
			VRIK ik = FindActiveIk(root);
			if (ik) {
				inst.transform.SetPositionAndRotation(ik.transform.position, ik.transform.rotation);
			}
			inst.SetActive(true);
			VRIK instIk = inst.GetComponent<VRIK>();
			if (instIk && instIk.solver.initiated) {
				instIk.solver.Reset();
			}
			foreach (Renderer r in root.GetComponentsInChildren<Renderer>(false)) {
				if (r.transform.IsChildOf(holder) || r is ParticleSystemRenderer || r.GetComponentInParent<Canvas>() || r.GetComponent<TMPro.TMP_Text>()) {
					continue;
				}
				if ((r is SkinnedMeshRenderer || (ik && r.transform.IsChildOf(ik.transform))) && r.enabled) {
					r.enabled = false;
					swap.hidden.Add(r);
				}
			}
			FreePrey(root);
			GrahamVRBtmMonsterVoice.Apply(root, id, swap.voice);
			swaps[root] = swap;
		}

		private void Restore(Transform root)
		{
			// Rebuilt from native code (token 0x06000DD0, RVA 0x3010418)
			Swap swap = default;
			if (!swaps.TryGetValue(root, out swap)) return;
			swaps.Remove(root);
			if ((bool)swap.instance) {
				swap.instance.SetActive(false);
			}
			foreach (var current in swap.hidden) {
				if (!(bool)current) {
					continue;
				}
				current.enabled = true;
			}
			GrahamVRBtmMonsterVoice.Restore(swap.voice);
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000DD1, RVA 0x3010CAC)
			GrahamVRBtmTestRoom.Changed -= Recheck;
			foreach (var current in new List<Transform>(swaps.Keys)) {
				Restore(current);
			}
			foreach (var current2 in new List<Transform>(prey.Keys)) {
				FreePrey(current2);
			}
		}

		public GrahamVRBtmMonsterAvatars()
		{
			// Rebuilt from native code (token 0x06000DD2, RVA 0x3010F9C)
			swaps = new Dictionary<Transform, Swap>();
			prey = new Dictionary<Transform, List<KeyValuePair<AudioSource, AudioMixerGroup>>>();
		}

		static GrahamVRBtmMonsterAvatars()
		{
			// Rebuilt from native code (token 0x06000DD3, RVA 0x3011078)
			GrahamVRBtmMonsterAvatars.localMonsterFrame = -1;
		}
	}
}
