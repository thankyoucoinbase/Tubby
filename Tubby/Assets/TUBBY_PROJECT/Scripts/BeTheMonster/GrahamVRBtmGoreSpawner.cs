using System;
using System.Collections;
using System.Collections.Generic;
using GrahamVR.Networking;
using UnityEngine;

namespace GrahamVR.BTM
{
	public class GrahamVRBtmGoreSpawner : MonoBehaviour
	{
		public string prefabPath;

		public int maxCorpses;

		public float flingSpeed;

		private GameObject prefab;

		private readonly List<GameObject> corpses;

		private GrahamVRBtmRoundManager gm;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000D95, RVA 0x3008AB4)
			prefab = UnityEngine.Resources.Load<GameObject>(prefabPath);
			GrahamVRGoreRagdoll grahamVRGoreRagdoll;
			if (!(bool)prefab) {
				grahamVRGoreRagdoll = null;
			} else {
				grahamVRGoreRagdoll = prefab.GetComponent<GrahamVRGoreRagdoll>();
			}
			if ((bool)grahamVRGoreRagdoll) {
				if ((bool)grahamVRGoreRagdoll.assets) {
					if (GrahamVRGoreFX.A == null) {
						GrahamVRGoreFX.A = grahamVRGoreRagdoll.assets;
					}
				}
			}
			var grahamVRBtmRoundManager2 = GetComponent<GrahamVRBtmRoundManager>();
			GrahamVRBtmRoundManager grahamVRBtmRoundManager;
			if ((object)grahamVRBtmRoundManager2 != null) {
				grahamVRBtmRoundManager = grahamVRBtmRoundManager2;
			} else {
				grahamVRBtmRoundManager = GrahamVRBtmRoundManager.Instance;
			}
			gm = grahamVRBtmRoundManager;
			if (!(bool)gm) return;
			gm.PlayerKilled += OnKilled;
			var grahamVRBtmRoundManager4 = gm;
			var action2 = new Action<int[], int[], string>(OnRoundStarted);
			grahamVRBtmRoundManager4.RoundStarted += action2;
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000D96, RVA 0x3008DA8)
			if (!(bool)gm) return;
			gm.PlayerKilled -= OnKilled;
			var grahamVRBtmRoundManager2 = gm;
			var action2 = new Action<int[], int[], string>(OnRoundStarted);
			grahamVRBtmRoundManager2.RoundStarted -= action2;
		}

		private void OnKilled(int victim, int killer)
		{
			// Rebuilt from native code (token 0x06000D97, RVA 0x3008ED0)
			if (!prefab) {
				return;
			}
			GrahamVRNetworkManager manager = GrahamVRNetworkManager.Manager;
			GrahamVRNetworkPlayer player = manager != null ? manager.GetPlayerByActorId(victim) : null;
			if (!player) {
				return;
			}
			RootMotion.FinalIK.VRIK ik = GrahamVRBtmMonsterAvatars.FindActiveIk(player.transform);
			Transform at = (ik && ik.references.pelvis) ? ik.references.pelvis : (player.Head ? player.Head : player.Body);
			if (!at) {
				return;
			}
			GrahamVRNetworkPlayer killerPlayer = manager.GetPlayerByActorId(killer);
			Vector3 dir = (killerPlayer && killerPlayer.Head) ? Vector3.ProjectOnPlane(at.position - killerPlayer.Head.position, Vector3.up).normalized : -at.forward;
			if (dir.sqrMagnitude < 0.01f) {
				dir = Vector3.forward;
			}
			GrahamVRBtmGoreBody body = GrahamVRBtmGoreBody.Get(victim);
			if (!body) {
				body = GrahamVRBtmGoreBody.Fallen(victim);
			}
			if (body) {
				body.Die(killerPlayer ? dir * 1.5f : Vector3.zero);
				body.gameObject.name = "BTM Corpse " + victim.ToString();
				if (!body.GetComponent<GrahamVRBtmCorpseSink>()) {
					body.gameObject.AddComponent<GrahamVRBtmCorpseSink>();
				}
				if (!corpses.Contains(body.gameObject)) {
					corpses.Add(body.gameObject);
				}
				GrahamVRBtmBruises.Died(victim, body.gameObject);
			} else {
				GameObject corpse = Instantiate(prefab, at.position, Quaternion.LookRotation(-dir));
				corpse.name = "BTM Corpse " + victim.ToString();
				foreach (Rigidbody rb in corpse.GetComponentsInChildren<Rigidbody>()) {
					rb.linearVelocity = dir * flingSpeed + Vector3.up * flingSpeed * 0.5f;
				}
				corpses.Add(corpse);
				corpse.AddComponent<GrahamVRBtmCorpseSink>();
				GrahamVRBtmBruises.Died(victim, corpse);
				GrahamVRGoreRagdoll rag = corpse.GetComponent<GrahamVRGoreRagdoll>();
				if (rag) {
					if (TryColour(player, out Color colour)) {
						rag.Paint(colour);
					}
					if (GrahamVRBtmDismember.Instance) {
						int mask = GrahamVRBtmDismember.Instance.MaskOf(victim);
						if (mask != 0) {
							StartCoroutine(Wound(rag, mask));
						}
					}
				}
			}
			Trim();
		}

		private void Trim()
		{
			// Rebuilt from native code (token 0x06000D98, RVA 0x3009A58)
			var list = corpses;
			list.RemoveAll(c => !(bool)c);
			while (corpses.Count > maxCorpses) {
				if ((bool)corpses[0]) {
					GrahamVRBtmCorpseSink.Sink(corpses[0], 0);
				}
				corpses.RemoveAt(0);
			}
		}

		private static bool TryColour(GrahamVRNetworkPlayer p, out Color c)
		{
			// Rebuilt from native code (token 0x06000D99, RVA 0x3009C30)
			c = Color.white;
			if (!p.photonView) {
				return false;
			}
			Photon.Pun.PhotonView view = p.photonView;
			if (view.Owner != null && view.Owner.CustomProperties.TryGetValue("Colour", out object value) && value is string json) {
				Color colour = JsonUtility.FromJson<Color>(json);
				c = new Color(colour.r, colour.g, colour.b, 1f);
				return true;
			}
			return false;
		}

		private IEnumerator Wound(GrahamVRGoreRagdoll corpse, int mask)
		{
			// Rebuilt from native code (token 0x06000D9A, RVA 0x3009E04)
			yield return new WaitForFixedUpdate();
			if (!corpse) {
				yield break;
			}
			GrahamVRGoreRagdoll.Limb[] limbs = new GrahamVRGoreRagdoll.Limb[] { corpse.armL, corpse.armR, corpse.legL, corpse.legR, corpse.head };
			for (int i = 0; i < limbs.Length; i++) {
				if ((mask >> i & 1) != 0 && limbs[i] != null && !limbs[i].severed) {
					corpse.Sever(limbs[i], false);
				}
			}
			if ((mask & 32) != 0) {
				corpse.SplitTorso();
			}
		}

		private void OnRoundStarted(int[] s, int[] m, string map)
		{
			// Rebuilt from native code (token 0x06000D9B, RVA 0x3009EA8)
			Clear();
		}

		private void Clear()
		{
			// Rebuilt from native code (token 0x06000D9C, RVA 0x3009EAC)
			foreach (var current in corpses) {
				if (!(bool)current) {
					continue;
				}
				UnityEngine.Object.Destroy(current);
			}
			var count = corpses.Count;
			corpses.Clear();
			if (!(count < 1)) {
			}
			GrahamVRBtmGoreBody.RemoveFallen();
		}

		public GrahamVRBtmGoreSpawner()
		{
			// Rebuilt from native code (token 0x06000D9D, RVA 0x300A090)
			prefabPath = "Gore/GoreTubby";
			maxCorpses = 4; flingSpeed = 4f;
			corpses = new List<GameObject>();
		}
	}
}
