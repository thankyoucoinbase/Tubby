using System.Collections.Generic;
using GrahamVR.Bots;
using GrahamVR.Company;
using UnityEngine;
using UnityEngine.AI;

namespace GrahamVR
{
	[DefaultExecutionOrder(500)]
	public class GrahamVRSnowedOn : MonoBehaviour
	{
		private class Shell
		{
			public SkinnedMeshRenderer from;

			public SkinnedMeshRenderer coat;
		}

		private const float StopTime = 4.5f;

		private const float MeltAfter = 3f;

		private const float MeltPerSecond = 0.07f;

		private const float LeftAfterStop = 0.3f;

		private readonly List<Shell> shells;

		private GrahamVRAi ai;

		private GrahamVRKill kill;

		private GrahamVRAnimSpeed animSpeed;

		private GrahamVRMonsterGore gore;

		private GrahamVRSandboxNpc npc;

		private NavMeshAgent agent;

		private Animator animator;

		private GrahamVRSnowFX.Look look;

		private MaterialPropertyBlock block;

		private float shown;

		private float lastHit;

		private float stopUntil;

		private float wantSpeed;

		private float setSpeed;

		private float wantAnim;

		private float setAnim;

		private bool stopped;

		private static readonly int CoverId;

		public float Cover { get; private set; }

		public bool Stopped
		{
			get
			{
				// Rebuilt from native code (token 0x06000681, RVA 0x3195948)
				return stopped;
			}
		}

		public static float On(GameObject target)
		{
			// Rebuilt from native code (token 0x06000682, RVA 0x3195950)
			GrahamVRSnowedOn grahamVRSnowedOn;
			if (target == null) {
				grahamVRSnowedOn = null;
			} else {
				grahamVRSnowedOn = target.GetComponent<GrahamVRSnowedOn>();
			}
			float cover;
			if (grahamVRSnowedOn == null) {
				cover = 0;
			} else {
				cover = grahamVRSnowedOn.Cover;
			}
			return cover;
		}

		public static void Set(GameObject target, float cover, GrahamVRSnowFX.Look look)
		{
			// Rebuilt from native code (token 0x06000683, RVA 0x3195A14)
			if (target == null) return;
			if ((ulong)(System.BitConverter.SingleToInt32Bits(cover) & 0x7FFFFFFF) > (ulong)(0x7F800000)) return;
			var grahamVRSnowedOn2 = target.GetComponent<GrahamVRSnowedOn>();
			GrahamVRSnowedOn grahamVRSnowedOn;
			if (grahamVRSnowedOn2 != null) {
				grahamVRSnowedOn = grahamVRSnowedOn2;
			} else {
				var grahamVRSnowedOn3 = target.AddComponent<GrahamVRSnowedOn>();
				grahamVRSnowedOn3.Find();
				grahamVRSnowedOn = grahamVRSnowedOn3;
			}
			if (!grahamVRSnowedOn.stopped) {
				if (grahamVRSnowedOn.gore == null || !grahamVRSnowedOn.gore.downed) {
					if (grahamVRSnowedOn.npc == null || !grahamVRSnowedOn.npc.Dead) {
						grahamVRSnowedOn.look = look;
						grahamVRSnowedOn.Cover = (cover < 0 ? 0 : (cover > 1f ? 1f : cover));
						grahamVRSnowedOn.lastHit = Time.time;
						grahamVRSnowedOn.enabled = true;
						grahamVRSnowedOn.Build();
						if (!(grahamVRSnowedOn.Cover >= 0.99f)) {
							return;
						}
						if (grahamVRSnowedOn.kill == null || !grahamVRSnowedOn.kill.Playing) {
							grahamVRSnowedOn.Stop();
						}
					}
				}
			}
		}

		private void Find()
		{
			// Rebuilt from native code (token 0x06000684, RVA 0x3195C58)
			ai = GetComponent<GrahamVRAi>();
			kill = GetComponent<GrahamVRKill>();
			animSpeed = GetComponent<GrahamVRAnimSpeed>();
			gore = GetComponent<GrahamVRMonsterGore>();
			npc = GetComponent<GrahamVRSandboxNpc>();
			agent = GetComponent<NavMeshAgent>();
			animator = GetComponentInChildren<Animator>();
			block = new MaterialPropertyBlock();
		}

		private void Build()
		{
			// Rebuilt from native code (token 0x06000685, RVA 0x3195E28)
			if (shells.Count > 0 || look == null || look.coat == null) return;
			foreach (SkinnedMeshRenderer from in GetComponentsInChildren<SkinnedMeshRenderer>()) {
				if (from.sharedMesh == null || !from.enabled || from.forceRenderingOff || from.sharedMesh.vertexCount < 200) continue;
				GameObject go = new GameObject("Snow Coat");
				go.layer = from.gameObject.layer;
				go.transform.SetParent(from.transform, false);
				SkinnedMeshRenderer coat = go.AddComponent<SkinnedMeshRenderer>();
				coat.sharedMesh = from.sharedMesh;
				coat.bones = from.bones;
				coat.rootBone = from.rootBone;
				coat.localBounds = from.localBounds;
				Material[] materials = new Material[from.sharedMesh.subMeshCount];
				for (int i = 0; i < materials.Length; i++) {
					materials[i] = look.coat;
				}
				coat.sharedMaterials = materials;
				coat.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
				coat.receiveShadows = false;
				shells.Add(new Shell { from = from, coat = coat });
			}
			shown = -1f;
		}

		private void Stop()
		{
			// Rebuilt from native code (token 0x06000686, RVA 0x31962C8)
			stopped = true;
			stopUntil = Time.time + 4.5f;
			if (npc == null) {
				if (ai != null) {
					ai.enabled = false;
				}
				if (kill != null) {
					kill.enabled = false;
				}
				if (animSpeed != null) {
					animSpeed.enabled = false;
				}
				Halt(true); return;
			}
			npc.Freeze(4.5f);
		}

		private void Go(bool down)
		{
			// Rebuilt from native code (token 0x06000687, RVA 0x3196538)
			stopped = false;
			float local;
			if (!down) {
				local = 0.3f;
			} else {
				local = Cover;
			}
			Cover = local;
			lastHit = Time.time;
			if (look != null) {
				var grahamVRSnowFX = GrahamVRSnowFX.Get(look);
				var position = this.transform.position;
				grahamVRSnowFX.Shed(new Vector3(position.x + Vector3.up.x, position.y + Vector3.up.y, position.z + Vector3.up.z), new Vector3(0.9f, 1.7f, 0.9f));
			}
			if (npc != null) return;
			if (down) return;
			if (ai != null) {
				ai.enabled = true;
			}
			if (kill != null) {
				kill.enabled = true;
			}
			if (animSpeed != null) {
				animSpeed.enabled = true;
			}
			Halt(false);
		}

		private void Halt(bool still)
		{
			// Rebuilt from native code (token 0x06000688, RVA 0x3196428)
			if (agent == null) return;
			if (!agent.enabled) return;
			if (!agent.isOnNavMesh) return;
			agent.isStopped = still;
			if (!still) return;
			agent.velocity = Vector3.zero;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000689, RVA 0x3196760)
			bool down;
			if (gore != null && gore.downed) {
				if (stopped) {
					Go(true);
				}
				down = true;
			} else if (!stopped) {
				down = npc != null && npc.Dead;
			} else if (npc != null && npc.Dead) {
				Go(true);
				down = true;
			} else {
				if (Time.time >= stopUntil) {
					Go(false);
				}
				down = false;
			}
			if (!stopped && Time.time > lastHit + 3f) {
				Cover = Mathf.Max(0f, Cover - Time.deltaTime * 0.07f);
			}
			float slow = down ? 1f : (stopped ? 0f : 1f - Mathf.SmoothStep(0f, 1f, Cover) * 0.8f);
			if (stopped && npc == null) {
				Halt(true);
			}
			if (agent != null) {
				if (!Mathf.Approximately(setSpeed, agent.speed)) {
					wantSpeed = agent.speed;
				}
				setSpeed = wantSpeed * (stopped ? 1f : slow);
				agent.speed = setSpeed;
			}
			if (!down && animator != null) {
				if (!Mathf.Approximately(setAnim, animator.speed)) {
					wantAnim = animator.speed;
				}
				setAnim = wantAnim * Mathf.Lerp(stopped ? 0f : 0.35f, 1f, slow);
				animator.speed = setAnim;
			}
			bool changed = Mathf.Abs(shown - Cover) > 0.004f;
			if (changed) {
				shown = Cover;
				block.SetFloat(CoverId, Cover);
			}
			foreach (Shell shell in shells) {
				if (shell.from == null || shell.coat == null) continue;
				bool show = Cover > 0.02f && shell.from.enabled && !shell.from.forceRenderingOff && shell.from.gameObject.activeInHierarchy;
				if (shell.coat.enabled != show) {
					shell.coat.enabled = show;
				}
				if (shell.coat.sharedMesh != shell.from.sharedMesh) {
					shell.coat.sharedMesh = shell.from.sharedMesh;
				}
				if (changed) {
					shell.coat.SetPropertyBlock(block);
				}
			}
			if (Cover <= 0f && !stopped) {
				enabled = false;
			}
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x0600068A, RVA 0x3196F50)
			foreach (var current in shells) {
				if (current.coat == null) {
					continue;
				}
				current.coat.enabled = false;
			}
			if (stopped) {
				stopped = false;
				if (ai != null) {
					ai.enabled = true;
				}
				if (kill != null) {
					kill.enabled = true;
				}
				if (animSpeed != null) {
					animSpeed.enabled = true;
				}
				Halt(false);
			}
			if (!(agent == null || !(setSpeed >= 0))) {
				var speed = agent.speed;
				if (!(!(Mathf.Abs(setSpeed - speed) < ((Mathf.Abs(speed) > Mathf.Abs(setSpeed) ? Mathf.Abs(speed) : Mathf.Abs(setSpeed)) * 1e-06f > (Mathf.Epsilon * 8f) ? (Mathf.Abs(speed) > Mathf.Abs(setSpeed) ? Mathf.Abs(speed) : Mathf.Abs(setSpeed)) * 1e-06f : Mathf.Epsilon * 8f)))) {
					agent.speed = wantSpeed;
				}
			}
			if (!(animator == null || !(setAnim >= 0))) {
				var speed2 = animator.speed;
				if (!(!(Mathf.Abs(setAnim - speed2) < ((Mathf.Abs(speed2) > Mathf.Abs(setAnim) ? Mathf.Abs(speed2) : Mathf.Abs(setAnim)) * 1e-06f > (Mathf.Epsilon * 8f) ? (Mathf.Abs(speed2) > Mathf.Abs(setAnim) ? Mathf.Abs(speed2) : Mathf.Abs(setAnim)) * 1e-06f : Mathf.Epsilon * 8f)))) {
					animator.speed = wantAnim;
				}
			}
			setAnim = -1f;
			setSpeed = -1f;
		}

		public GrahamVRSnowedOn()
		{
			// Rebuilt from native code (token 0x0600068B, RVA 0x319736C)
			shells = new List<Shell>();
			shown = -1f;
			setAnim = -1f;
			setSpeed = -1f; wantAnim = 1f;
		}

		static GrahamVRSnowedOn()
		{
			// Rebuilt from native code (token 0x0600068C, RVA 0x319740C)
			GrahamVRSnowedOn.CoverId = Shader.PropertyToID("_Cover");
		}
	}
}
