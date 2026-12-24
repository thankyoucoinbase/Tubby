using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR
{
	[RequireComponent(typeof(GrahamVRGoreRagdoll))]
	public class GrahamVRGoreStand : MonoBehaviour
	{
		private class Part
		{
			public Rigidbody body;

			public Rigidbody parent;

			public ConfigurableJoint joint;

			public Quaternion restLocal;

			public float strength;
		}

		[Header("Muscles (how hard each part holds its pose)")]
		public float legStrength;

		public float spineStrength;

		public float headStrength;

		public float armStrength;

		public float damping;

		[Header("Balance")]
		public float uprightStrength;

		public float liftStrength;

		public float liftDamping;

		public float fallAngle;

		public float getUpAfter;

		private readonly List<Part> parts;

		private GrahamVRGoreRagdoll g;

		private Rigidbody pelvis;

		private Vector3 pelvisUpLocal;

		private float standHeight;

		private float totalMass;

		private float downUntil;

		private float strengthNow;

		private Collider[] own;

		private readonly RaycastHit[] hits;

		private bool CanStand
		{
			get
			{
				// Rebuilt from native code (token 0x060001CA, RVA 0x30FE984)
				bool flag;
				if (pelvis != null) {
					if (!(g.pelvis == null || g.legL.severed)) {
						flag = !g.legR.severed;
						return flag;
					}
				}
				flag = false;
				return flag;
			}
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x060001C9, RVA 0x30FE108)
			g = GetComponent<GrahamVRGoreRagdoll>();
			pelvis = g.pelvis;
			if (pelvis == null)
			{
				enabled = false;
				return;
			}
			own = GetComponentsInChildren<Collider>();
			pelvisUpLocal = Quaternion.Inverse(pelvis.rotation) * Vector3.up;
			var legs = new HashSet<Rigidbody>();
			legs.UnionWith(g.legL.bodies);
			legs.UnionWith(g.legR.bodies);
			var arms = new HashSet<Rigidbody>();
			arms.UnionWith(g.armL.bodies);
			arms.UnionWith(g.armR.bodies);
			var head = new HashSet<Rigidbody>(g.head.bodies);
			foreach (var joint in GetComponentsInChildren<ConfigurableJoint>())
			{
				var rb = joint.GetComponent<Rigidbody>();
				if (rb == null || joint.connectedBody == null) continue;
				var strength = legs.Contains(rb) ? legStrength : arms.Contains(rb) ? armStrength : head.Contains(rb) ? headStrength : spineStrength;
				parts.Add(new Part
				{
					body = rb,
					parent = joint.connectedBody,
					joint = joint,
					restLocal = Quaternion.Inverse(joint.connectedBody.rotation) * rb.rotation,
					strength = strength
				});
			}
			var lowest = float.MaxValue;
			foreach (var rb in legs)
			{
				foreach (var col in rb.GetComponentsInChildren<Collider>())
				{
					lowest = Mathf.Min(lowest, col.bounds.min.y);
				}
			}
			standHeight = lowest < float.MaxValue ? pelvis.position.y - lowest : 0.6f;
			foreach (var rb in GetComponentsInChildren<Rigidbody>())
			{
				totalMass += rb.mass;
			}
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x060001CB, RVA 0x30FEA54)
			if (!CanStand)
			{
				enabled = false;
				return;
			}
			var dt = Time.fixedDeltaTime;
			if (Vector3.Angle(pelvis.rotation * pelvisUpLocal, Vector3.up) > fallAngle && Time.time > downUntil)
			{
				downUntil = Time.time + getUpAfter;
			}
			var time = Time.time;
			strengthNow = Mathf.MoveTowards(strengthNow, time < downUntil ? 0.05f : 1f, dt * (time < downUntil ? 6f : 0.8f));
			foreach (var p in parts)
			{
				if (p.joint == null || p.body == null || p.parent == null) continue;
				if (p.joint.connectedBody != p.parent) continue;
				Torque(p.body, p.parent.rotation * p.restLocal, p.strength * strengthNow, p.parent.angularVelocity);
			}
			Torque(pelvis, Quaternion.FromToRotation(pelvis.rotation * pelvisUpLocal, Vector3.up) * pelvis.rotation, uprightStrength * strengthNow, Vector3.zero);
			if (!Ground(out var groundY)) return;
			var err = standHeight + groundY - pelvis.position.y;
			if (err <= -0.15f) return;
			var gravity = Physics.gravity;
			var vel = pelvis.linearVelocity;
			var lift = Mathf.Max(0f, Mathf.Clamp(err, -0.2f, 0.4f) * liftStrength - gravity.y - vel.y * liftDamping);
			pelvis.AddForce(Vector3.up * lift * totalMass * strengthNow, ForceMode.Force);
			var flat = Vector3.ProjectOnPlane(pelvis.linearVelocity, Vector3.up);
			pelvis.AddForce(flat * -2f * strengthNow, ForceMode.Acceleration);
		}

		private void Torque(Rigidbody rb, Quaternion want, float k, Vector3 refAngVel)
		{
			// Rebuilt from native code (token 0x060001CC, RVA 0x30FF378)
			if (k <= 0f) return;
			(want * Quaternion.Inverse(rb.rotation)).ToAngleAxis(out var angle, out var axis);
			if (angle > 180f) angle -= 360f;
			if (float.IsNaN(axis.x) || Mathf.Abs(angle) < 0.01f) axis = Vector3.zero;
			var torque = axis * (angle * Mathf.Deg2Rad * k) - (rb.angularVelocity - refAngVel) * (damping * k);
			rb.AddTorque(Vector3.ClampMagnitude(torque, 4000f), ForceMode.Acceleration);
		}

		private bool Ground(out float y)
		{
			// Rebuilt from native code (token 0x060001CD, RVA 0x30FF61C)
			y = 0f;
			var n = Physics.RaycastNonAlloc(pelvis.position, Vector3.down, hits, standHeight * 2.5f, -1, QueryTriggerInteraction.Ignore);
			var best = float.MaxValue;
			for (int i = 0; i < n; i++)
			{
				if (Array.IndexOf(own, hits[i].collider) >= 0) continue;
				if (hits[i].rigidbody != null && hits[i].rigidbody.transform.IsChildOf(transform)) continue;
				if (hits[i].distance < best)
				{
					best = hits[i].distance;
					y = hits[i].point.y;
				}
			}
			return best < float.MaxValue;
		}


		public GrahamVRGoreStand()
		{
			// Rebuilt from native code (token 0x060001CE, RVA 0x30FF900)
			legStrength = 900f; spineStrength = 700f; headStrength = 250f; armStrength = 40f; damping = 0.08f; uprightStrength = 1400f; liftStrength = 120f; liftDamping = 18f;
			fallAngle = 65f; getUpAfter = 2.5f;
			parts = new List<Part>();
			strengthNow = 1f;
			hits = new UnityEngine.RaycastHit[12];
		}
	}
}
