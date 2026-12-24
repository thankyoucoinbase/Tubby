using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class BallCannonModule : GrahamVRAdminModule
	{
		private const int MaxBalls = 24;

		private readonly List<Rigidbody> balls;

		private PhysicsMaterial bouncy;

		private bool on;

		private float speed;

		private float size;

		private float bounce;

		private int next;

		private bool triggerWasDown;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x060011CF, RVA 0x307C46C)
				return "Fun";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x060011D0, RVA 0x307C4AC)
				return "Ball Cannon";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x060011D1, RVA 0x307C4EC)
				return 10;
			}
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x060011D2, RVA 0x307C4F4)
			if (gui.Toggle("Cannon on the pointer hand (grip + trigger)", ref on)) {
				this.Ticking = on;
			}
			var flag = gui.Slider("Launch speed##balls", ref speed, 3f, 40f, 1, " m/s");
			var flag2 = gui.Slider("Ball size##balls", ref size, 0.08f, 0.6f, 2, " m");
			if (gui.Slider("Bounciness##balls", ref bounce, 0, 1f, 2, null)) {
				if (bouncy != null) {
					bouncy.bounciness = bounce;
				}
			}
			var num = gui.SplitWidth(2);
			Transform headTransform;
			if (gui.Button("Fire one", num)) {
				if (!this.Rig.Refresh()) {
					headTransform = Panel.HeadTransform;
				} else {
					headTransform = this.Rig.Hand(Panel.pointerHand);
				}
				Fire(headTransform);
			}
			gui.SameLine(-1f);
			if (gui.Button("Clear balls", num)) {
				Clear();
			}
			gui.Value("Balls", gui.Fmt.Clear().Append(balls.Count).Append(" / ").Append(24));
			gui.TextDim("Local only. Shares grip + trigger with Point & teleport.");
		}

		public override void OnUpdate()
		{
			// Rebuilt from native code (token 0x060011D3, RVA 0x307CF18)
			if (!this.Rig.Refresh() || !(!Panel.IsOpen || !Panel.PointerOverPanel)) {
				triggerWasDown = true;
				return;
			}
			var pointerHand = Panel.pointerHand;
			var num = GrahamVRAdminInput.Trigger(pointerHand);
			if (!(num > 0.7f) || triggerWasDown) {
				triggerWasDown = num > 0.7f;
				return;
			}
			var num2 = GrahamVRAdminInput.Grip(pointerHand);
			triggerWasDown = num > 0.7f;
			if (!(num2 > 0.6f)) {
				return;
			}
			Fire(this.Rig.Hand(pointerHand));
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x060011D4, RVA 0x307D048)
			on = false;
			this.Ticking = false;
			Clear();
			if (bouncy == null) return;
			Object.Destroy(bouncy);
			bouncy = null;
		}

		private void Fire(Transform from)
		{
			// Rebuilt from native code (token 0x060011D5, RVA 0x307C844)
			if (from == null)
			{
				return;
			}
			if (bouncy == null)
			{
				bouncy = new PhysicsMaterial("GrahamAdminPanel Bouncy")
				{
					bounciness = bounce,
					bounceCombine = PhysicsMaterialCombine.Maximum,
					dynamicFriction = 0.3f,
					staticFriction = 0.3f
				};
			}
			Rigidbody body = null;
			while (balls.Count >= MaxBalls)
			{
				body = balls[next];
				next = (next + 1) % MaxBalls;
				if (body != null)
				{
					break;
				}
				balls.Remove(body);
			}
			if (body == null)
			{
				var go = GrahamAdminShapes.Create(Panel, PrimitiveType.Sphere, Color.HSVToRGB(Random.value, 0.7f, 1f), "GrahamAdminPanel Ball", true);
				body = go.AddComponent<Rigidbody>();
				body.mass = 0.4f;
				body.interpolation = RigidbodyInterpolation.Interpolate;
				body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
				go.GetComponent<Collider>().sharedMaterial = bouncy;
				balls.Add(body);
			}
			body.transform.localScale = Vector3.one * size;
			body.transform.position = from.position + from.forward * (size * 0.6f + 0.08f);
			body.linearVelocity = from.forward * speed + Rig.Velocity;
			body.angularVelocity = Random.insideUnitSphere * 10f;
			GrahamVRAdminInput.Haptic(Panel.pointerHand, 0.35f, 0.04f);
		}

		private void Clear()
		{
			// Rebuilt from native code (token 0x060011D6, RVA 0x307CDBC)
			for (int local = 0; local < balls.Count; local++) {
				if (balls[local] != null) {
					GrahamAdminShapes.Destroy(balls[local].gameObject);
				}
			}
			var count = balls.Count;
			balls.Clear();
			if (!(count < 1)) {
			}
			next = 0;
		}

		public BallCannonModule()
		{
			// Rebuilt from native code (token 0x060011D7, RVA 0x307D104)
			balls = new List<Rigidbody>();
			bounce = 0.75f;
			speed = 14f; size = 0.22f;
		}
	}
}
