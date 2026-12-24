using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace GrahamVR.Bots
{
	[DisallowMultipleComponent]
	public class GrahamVRMonsterAura : MonoBehaviour
	{
		public float full;

		public float fade;

		public PostProcessProfile profile;

		[Range(0f, 1f)]
		public float strength;

		private const float RiseSpeed = 2.2f;

		private const float FallSpeed = 1.4f;

		private static readonly List<GrahamVRMonsterAura> all;

		private static PostProcessVolume volume;

		private static float weight;

		private static int lastFrame;

		private static bool killing;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060007BB, RVA 0x2F82808)
			if (!GrahamVRMonsterAura.all.Contains(this)) {
				GrahamVRMonsterAura.all.Add(this);
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x060007BC, RVA 0x2F8292C)
			GrahamVRMonsterAura.all.Remove(this);
			if (GrahamVRMonsterAura.all.Count != 0) return;
			GrahamVRMonsterAura.weight = 0f;
			GrahamVRMonsterAura.killing = false;
			if (GrahamVRMonsterAura.volume == null) return;
			GrahamVRMonsterAura.volume.weight = 0f;
		}

		public static void SetKilling(bool on)
		{
			// Rebuilt from native code (token 0x060007BD, RVA 0x2F82494)
			if (on) {
				if (!GrahamVRMonsterAura.killing) {
					GrahamVR.Quests.GrahamVRQuests.Report("caught");
				}
			}
			GrahamVRMonsterAura.killing = on;
		}

		private static void Build()
		{
			// Rebuilt from native code (token 0x060007BE, RVA 0x2F82A50)
			if (volume != null) return;
			PostProcessProfile shared = null;
			foreach (var aura in all) {
				if (aura != null && aura.profile != null) {
					shared = aura.profile;
					break;
				}
			}
			if (shared == null) return;
			var go = new GameObject("Monster Aura (post process)") { hideFlags = HideFlags.DontSave };
			DontDestroyOnLoad(go);
			volume = go.AddComponent<PostProcessVolume>();
			volume.sharedProfile = shared;
			volume.isGlobal = true;
			volume.weight = 0f;
			volume.priority = 50f;
		}

		private static void Drive()
		{
			// Rebuilt from native code (token 0x060007BF, RVA 0x2F82D9C)
			Build();
			if (volume == null) return;
			float scale = 1f;
			foreach (var aura in all) {
				if (aura != null) {
					scale = Mathf.Clamp01(aura.strength);
					break;
				}
			}
			float target;
			if (killing) {
				target = 1f;
			} else {
				var eye = Eye();
				if (eye == null) {
					target = 0f;
				} else {
					var position = eye.position;
					float best = 0f;
					foreach (var aura in all) {
						if (aura == null || !aura.isActiveAndEnabled) continue;
						float distance = Vector3.Distance(position, aura.transform.position);
						float t = (aura.fade - distance) / Mathf.Max(aura.fade - aura.full, 0.01f);
						if (distance <= aura.full) {
							GrahamVR.Quests.GrahamVRQuests.Report("meet_monster");
						}
						best = Mathf.Max(Mathf.Clamp01(t), best);
					}
					target = Mathf.SmoothStep(0f, 1f, best);
				}
			}
			float goal = scale * target;
			float speed = goal > weight ? RiseSpeed : FallSpeed;
			weight = Mathf.MoveTowards(weight, goal, speed * Time.unscaledDeltaTime);
			volume.weight = weight;
		}

		private static Transform Eye()
		{
			// Rebuilt from native code (token 0x060007C0, RVA 0x2F83384)
			Transform transform;
			var head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (head != null) {
				transform = head;
				return transform;
			}
			var main = Camera.main;
			if (main == null) {
				transform = null;
				return transform;
			}
			return main.transform;
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x060007C1, RVA 0x2F8344C)
			if (GrahamVRMonsterAura.lastFrame != Time.frameCount) {
				GrahamVRMonsterAura.lastFrame = Time.frameCount;
				GrahamVRMonsterAura.Drive();
			}
		}

		public GrahamVRMonsterAura()
		{
			// Rebuilt from native code (token 0x060007C2, RVA 0x2F834EC)
			full = 2f; fade = 7f;
			strength = 0.55f;
		}

		static GrahamVRMonsterAura()
		{
			// Rebuilt from native code (token 0x060007C3, RVA 0x2F8350C)
			GrahamVRMonsterAura.all = new List<GrahamVRMonsterAura>();
			GrahamVRMonsterAura.lastFrame = -1;
		}
	}
}
