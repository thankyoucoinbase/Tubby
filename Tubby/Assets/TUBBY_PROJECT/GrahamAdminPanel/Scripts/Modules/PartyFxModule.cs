using System.Collections.Generic;
using ExitGames.Client.Photon;
using GrahamVR.Networking;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.Rendering;

namespace GrahamVR.Admin.Modules
{
	public sealed class PartyFxModule : GrahamVRAdminModule, IOnEventCallback
	{
		private struct PendingBurst
		{
			public float time;

			public Vector3 position;

			public int amount;
		}

		public const byte EventCode = 188;

		private const float Gravity = 0.35f;

		private static readonly string[] Styles;

		private readonly List<PendingBurst> pending;

		private readonly Dictionary<int, float> lastFromActor;

		private ParticleSystem system;

		private Material material;

		private int amount;

		private int buttonIndex;

		private int buttonStyle;

		private bool buttonWasDown;

		private bool share;

		private float lastPop;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x060011BE, RVA 0x307A334)
				return "Fun";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x060011BF, RVA 0x307A374)
				return "Party Poppers";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x060011C0, RVA 0x307A3B4)
				return 0;
			}
		}

		public override string Description
		{
			get
			{
				// Rebuilt from native code (token 0x060011C1, RVA 0x307A3BC)
				return "Confetti and party poppers that everyone in the room sees.";
			}
		}

		protected override void OnInit()
		{
			// Rebuilt from native code (token 0x060011C2, RVA 0x307A3FC)
			Photon.Pun.PhotonNetwork.AddCallbackTarget(this);
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x060011C3, RVA 0x307A454)
			Photon.Pun.PhotonNetwork.RemoveCallbackTarget(this);
			pending.Clear();
			this.Ticking = false;
			if (system != null) {
				Object.Destroy(system.gameObject);
				system = null;
			}
			if (material == null) return;
			Object.Destroy(material);
			material = null;
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060011C4, RVA 0x307A5D4)
			var num2 = gui.SplitWidth(3);
			if (gui.Button("Confetti!", num2)) {
				Pop(0);
			}
			gui.SameLine(-1f);
			if (gui.Button("Firework!", num2)) {
				Pop(1);
			}
			gui.SameLine(-1f);
			if (gui.Button("Confetti rain", num2)) {
				Pop(2);
			}
			var flag = gui.SliderInt("Amount##party", ref amount, 20, 400, null);
			bool num;
			if (gui.Dropdown("Pop button##party", ref buttonIndex, GrahamVRAdminInput.ButtonNames, -1)) {
				if (buttonIndex == 0) {
					num = pending.Count > 0;
				} else {
					num = true;
				}
				this.Ticking = num;
			}
			var flag2 = gui.Dropdown("Button pops##party", ref buttonStyle, PartyFxModule.Styles, -1);
			var flag3 = gui.Toggle("Other players see it##party", ref share);
			gui.TextDim("Pops from your pointer hand. Others need the GrahamAdminPanel in their build.");
		}

		public override void OnUpdate()
		{
			// Rebuilt from native code (token 0x060011C5, RVA 0x307AC74)
			if (buttonIndex != 0) {
				var flag = GrahamVRAdminInput.Get((GrahamAdminButton)buttonIndex);
				if (!(!flag || buttonWasDown || !(!Panel.IsOpen || !Panel.PointerOverPanel))) {
					Pop(buttonStyle);
				}
				buttonWasDown = flag;
			}
			var unscaledTime = Time.unscaledTime;
			if (!(pending.Count < 1)) {
				var count = pending.Count;
				do {
					var pendingBurst = pending[count - 1];
					if (!(!(unscaledTime >= pendingBurst.time))) {
						pendingBurst = pending[count - 1];
						var y = pendingBurst.position.y;
						var z = pendingBurst.position.z;
						var x = pendingBurst.position.x;
						pendingBurst = pending[count - 1];
						Burst(new Vector3(x, y, z), pendingBurst.amount);
						pending.RemoveAt(count - 1);
					}
					count--;
				} while (count > 0);
			}
			bool num;
			if (buttonIndex == 0) {
				num = pending.Count > 0;
			} else {
				num = true;
			}
			this.Ticking = num;
		}

		public void OnEvent(EventData photonEvent)
		{
			// Rebuilt from native code (token 0x060011C6, RVA 0x307B00C)
			if (photonEvent.Code != EventCode)
			{
				return;
			}
			var room = PhotonNetwork.CurrentRoom;
			if (room == null || !GrahamVRModPass.IsAdmin(room.GetPlayer(photonEvent.Sender)))
			{
				return;
			}
			float now = Time.unscaledTime;
			if (lastFromActor.TryGetValue(photonEvent.Sender, out float last) && now - last < 0.2f)
			{
				return;
			}
			lastFromActor[photonEvent.Sender] = now;
			if (photonEvent.CustomData is object[] data && data.Length >= 4
				&& data[0] is byte kind && data[1] is Vector3 position && data[2] is Vector3 direction && data[3] is short count)
			{
				Spawn(kind, position, direction, Mathf.Clamp(count, 20, 400));
			}
		}

		private void Pop(int kind)
		{
			// Rebuilt from native code (token 0x060011C7, RVA 0x307A870)
			var unscaledTime = Time.unscaledTime;
			if (unscaledTime - lastPop < 0.25f) return;
			lastPop = unscaledTime;
			Transform transform;
			if (!this.Rig.Refresh()) {
				transform = null;
			} else {
				transform = this.Rig.Hand(Panel.pointerHand);
			}
			Transform transform2;
			if (transform != null) {
				transform2 = transform;
			} else {
				transform2 = Panel.HeadTransform;
			}
			if (transform2 == null) return;
			var position = transform2.position;
			var forward = transform2.forward;
			var forward2 = transform2.forward;
			Spawn(kind, new Vector3(position.x + forward.x * 0.1f, position.y + forward.y * 0.1f, position.z + forward.z * 0.1f), forward2, amount);
			if (!share) return;
			if (!Photon.Pun.PhotonNetwork.InRoom) return;
			var array = new object[] { (byte)kind, (object)new Vector3(position.x + forward.x * 0.1f, position.y + forward.y * 0.1f, position.z + forward.z * 0.1f), forward2, (short)amount };
			Photon.Pun.PhotonNetwork.RaiseEvent((byte)0xBC, array, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendReliable);
		}

		private void Spawn(int kind, Vector3 position, Vector3 direction, int count)
		{
			// Rebuilt from native code (token 0x060011C8, RVA 0x307B2DC)
			if (!EnsureSystem())
			{
				return;
			}
			Vector3 dir = direction.sqrMagnitude > 1e-06f ? direction.normalized : Vector3.up;
			if (kind == 1)
			{
				EmitOne(position, Vector3.up * 9f, Color.white, 0.05f, 0.9f);
				pending.Add(new PendingBurst
				{
					time = Time.unscaledTime + 0.9f,
					// Apex of the 9 m/s shell after 0.9 s under Gravity.
					position = position + Vector3.up * 6.709432f,
					amount = count
				});
				Ticking = true;
				return;
			}
			if (kind == 2)
			{
				for (int i = 0; i < count; i++)
				{
					Vector2 spot = Random.insideUnitCircle;
					float height = Random.value;
					float driftX = Random.Range(-0.3f, 0.3f);
					float driftZ = Random.Range(-0.3f, 0.3f);
					EmitOne(position + new Vector3(spot.x * 2.5f, height + 3f, spot.y * 2.5f), new Vector3(driftX, -0.5f, driftZ), RandomColor(), Random.Range(0.02f, 0.04f), Random.Range(4f, 6f));
				}
				return;
			}
			for (int i = 0; i < count; i++)
			{
				Vector3 spray = Vector3.Slerp(dir, Random.onUnitSphere, Random.Range(0f, 0.35f)).normalized;
				Vector3 velocity = spray * Random.Range(2f, 5.5f) + Vector3.up * 1.2f;
				EmitOne(position, velocity, RandomColor(), Random.Range(0.015f, 0.035f), Random.Range(2.5f, 4f));
			}
		}

		private void Burst(Vector3 position, int count)
		{
			// Rebuilt from native code (token 0x060011C9, RVA 0x307AE50)
			if (!EnsureSystem()) return;
			var color = Color.HSVToRGB(UnityEngine.Random.value, 0.7f, 1f, true);
			if (count < 1) return;
			var num = count;
			float r;
			float g;
			float b;
			float a;
			while (true) {
				if (UnityEngine.Random.value < 0.6f) {
					r = color.r;
					g = color.g;
					b = color.b;
					a = color.a;
				} else {
					var color2 = Color.HSVToRGB(UnityEngine.Random.value, 0.75f, 1f, true);
					r = color2.r;
					g = color2.g;
					b = color2.b;
					a = color2.a;
				}
				var onUnitSphere = UnityEngine.Random.onUnitSphere;
				var num2 = UnityEngine.Random.Range(3f, 7f);
				var num3 = UnityEngine.Random.Range(0.025f, 0.05f);
				var num4 = UnityEngine.Random.Range(1.5f, 2.6f);
				EmitOne(position, new Vector3(onUnitSphere.x * num2, onUnitSphere.y * num2, onUnitSphere.z * num2), new Color(r, g, b, a), num3, num4);
				if (num != 1) {
					num--;
					continue;
				}
				break;
			}
		}

		private static Color RandomColor()
		{
			// Rebuilt from native code (token 0x060011CA, RVA 0x307C244)
			return Color.HSVToRGB(UnityEngine.Random.value, 0.75f, 1f, true);
		}

		private void EmitOne(Vector3 position, Vector3 velocity, Color color, float size, float lifetime)
		{
			// Rebuilt from native code (token 0x060011CB, RVA 0x307C0FC)
			var emit = new ParticleSystem.EmitParams
			{
				position = position,
				velocity = velocity,
				startColor = color,
				startSize = size,
				startLifetime = lifetime,
				rotation = Random.Range(0f, 360f)
			};
			system.Emit(emit, 1);
		}

		private bool EnsureSystem()
		{
			// Rebuilt from native code (token 0x060011CC, RVA 0x307B9D0)
			if (system != null)
			{
				return true;
			}
			if (Panel.material == null)
			{
				return false;
			}
			material = new Material(Panel.material);
			material.name = "GrahamAdminPanel Party (Instance)";
			material.renderQueue = 3050;
			material.SetFloat("_ZTest", 4f);
			material.SetFloat("_Cull", 0f);
			material.SetFloat("_Fade", 1f);
			var go = new GameObject("GrahamAdminPanel Party FX")
			{
				layer = Panel.renderLayer
			};
			system = go.AddComponent<ParticleSystem>();
			system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
			var main = system.main;
			main.loop = true;
			main.playOnAwake = false;
			main.duration = 1f;
			main.startLifetime = 3f;
			main.startSpeed = 0f;
			main.startSize = 0.03f;
			main.gravityModifier = Gravity;
			main.simulationSpace = ParticleSystemSimulationSpace.World;
			main.maxParticles = 2500;
			var emission = system.emission;
			emission.enabled = false;
			var shape = system.shape;
			shape.enabled = false;
			var rotation = system.rotationOverLifetime;
			rotation.enabled = true;
			rotation.z = new ParticleSystem.MinMaxCurve(-8f, 8f);
			var limit = system.limitVelocityOverLifetime;
			limit.enabled = true;
			limit.limit = 50f;
			limit.drag = 0.9f;
			var colorOverLifetime = system.colorOverLifetime;
			colorOverLifetime.enabled = true;
			var gradient = new Gradient();
			gradient.SetKeys(
				new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
				new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f) });
			colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);
			var renderer = go.GetComponent<ParticleSystemRenderer>();
			renderer.sharedMaterial = material;
			renderer.renderMode = ParticleSystemRenderMode.Billboard;
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			renderer.receiveShadows = false;
			system.Play();
			return true;
		}

		public PartyFxModule()
		{
			// Rebuilt from native code (token 0x060011CD, RVA 0x307C268)
			pending = new List<PendingBurst>();
			lastFromActor = new Dictionary<int, float>();
			amount = 140;
			share = true;
		}

		static PartyFxModule()
		{
			// Rebuilt from native code (token 0x060011CE, RVA 0x307C354)
			PartyFxModule.Styles = new string[] { "Confetti", "Firework", "Confetti rain" };
		}
	}
}
