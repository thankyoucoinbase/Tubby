using System;
using System.Collections;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using GrahamVR.Networking;
using UnityEngine;
using UnityEngine.AI;

namespace GrahamVR.Bots
{
	[DisallowMultipleComponent]
	public class GrahamVRKill : MonoBehaviour
	{
		private enum Act
		{
			Grab = 0,
			Hit = 1,
			Sever = 2,
			Split = 3,
			HeadRip = 4,
			Release = 5
		}

		private struct Beat
		{
			public float time;

			public Act act;

			public int limb;

			public Vector3 push;

			public Beat(float t, Act a, float x = 0f, float y = 0f, float z = 0f, int l = -1)
			{
				// Rebuilt from native code (token 0x06000788, RVA 0x2F78444)
				time = t;
				act = a; limb = l;
				push = new Vector3(x, y, z);
			}
		}

		public enum Hold
		{
			Neck = 0,
			Chest = 1,
			Ankle = 2
		}

		public class Body
		{
			private class Rest
			{
				public Transform t;

				public Vector3 pos;

				public Quaternion rot;
			}

			private class Dangle
			{
				public GrahamVRGoreRagdoll.Limb limb;

				public Transform upper;

				public Transform lower;

				public Vector3 upDir;

				public Vector3 lowDir;

				public float l1;

				public float l2;

				public float phase;

				public Vector3 p1;

				public Vector3 p2;

				public Vector3 v1;

				public Vector3 v2;

				public Vector3 ankleLocal;

				public bool leg;

				public bool held;
			}

			private class Carried
			{
				public Rigidbody body;

				public bool wasKinematic;

				public Vector3 lastPos;

				public Vector3 vel;
			}

			private class Ticker : MonoBehaviour
			{
				public Body body;

				private void LateUpdate()
				{
					// Rebuilt from native code (token 0x060007A6, RVA 0x2F81154)
					if (body == null) return;
					body.Tick(Time.deltaTime);
				}

				private void OnDestroy()
				{
					// Rebuilt from native code (token 0x060007A7, RVA 0x2F81180)
					if (body == null) return;
					body.LetGo();
				}
			}

			public readonly GrahamVRGoreRagdoll Rag;

			public readonly Transform Head;

			private readonly GameObject go;

			private readonly Rigidbody[] bodies;

			private readonly GrahamVRGoreRagdoll.Limb[] limbs;

			private MonoBehaviour runner;

			private float normalStretch;

			private float floorY;

			private readonly List<Rest> rest;

			private readonly Transform pelvisT;

			private readonly Vector3 neckLocal;

			private readonly Vector3 chestLocal;

			private readonly Vector3 midLocal;

			private readonly Vector3 headUpInParent;

			private readonly List<Dangle> dangles;

			private Transform gripTarget;

			private bool carrying;

			private float gripBlend;

			private float struggle;

			private Vector3 anchorLocal;

			private Vector3 axisLocal;

			private float hangLength;

			private Vector3 hang;

			private Vector3 hangVel;

			private Quaternion pelvisRot;

			private Quaternion startRot;

			private Vector3 startPos;

			private Vector3 headPoint;

			private Vector3 headVel;

			private readonly List<Carried> carriedParts;

			private static readonly Vector3 Gravity;

			public Transform Chest
			{
				get
				{
					// Rebuilt from native code (token 0x06000789, RVA 0x2F7CFE8)
					if (Rag == null) {
						return Head;
					}
					if (Rag.chest == null) {
						return Head;
					}
					return Rag.chest.transform;
				}
			}

			private bool AnythingTorn
			{
				get
				{
					// Rebuilt from native code (token 0x06000794, RVA 0x2F803D0)
					if (Rag.IsTorsoSplit) return true;
					foreach (var limb in limbs) {
						if (limb != null && limb.severed) return true;
					}
					return false;
				}
			}

			private Body(GameObject go, GrahamVRGoreRagdoll rag)
			{
				// Rebuilt from native code (token 0x0600078A, RVA 0x2F7D0A8)
				Transform transform = default;
				Transform transform2 = default;
				float num = default;
				float num2 = default;
				float num3 = default;
				float x = default;
				float y = default;
				float z = default;
				float x_2 = default;
				float y_2 = default;
				float z_2 = default;
				Transform transform3 = default;
				float x_3 = default;
				float y_3 = default;
				float z_3 = default;
				float num4 = default;
				float num5 = default;
				float num6 = default;
				float x_4 = default;
				float y_4 = default;
				float z_4 = default;
				float x_5 = default;
				float y_5 = default;
				float z_5 = default;
				rest = new List<GrahamVRKill.Body.Rest>();
				dangles = new List<GrahamVRKill.Body.Dangle>();
				carriedParts = new List<GrahamVRKill.Body.Carried>();
				this.go = go;
				Rag = rag;
				bodies = go.GetComponentsInChildren<Rigidbody>(true);
				limbs = new GrahamVRGoreRagdoll.Limb[] { rag.armL, rag.armR, rag.legL, rag.legR, rag.head };
				if (rag.head == null || rag.head.root == null) {
					transform = go.transform;
				} else {
					transform = rag.head.root.transform;
				}
				Head = transform;
				var rigidbodyArray = bodies;
				if (!(rigidbodyArray.Length < 1)) {
					var local = 0;
					var num7 = rigidbodyArray.Length & 0xFFFFFFFF;
					while (true) {
						var rigidbody = rigidbodyArray[local];
						if (rigidbody != null) {
							var list = rest;
							var rest2 = new GrahamVRKill.Body.Rest { t = rigidbody.transform };
							var localPosition = rigidbody.transform.localPosition;
							rest2.pos = localPosition;
							var localRotation = rigidbody.transform.localRotation;
							rest2.rot = localRotation;
							list.Add(rest2);
						}
						if (local + 1 < (int)rigidbodyArray.Length) {
							local = local + 1; num7 = rigidbodyArray.Length;
							continue;
						}
						break;
					}
				}
				if (rag.pelvis == null) {
					transform2 = go.transform;
					pelvisT = transform2;
				} else {
					transform2 = rag.pelvis.transform;
					pelvisT = transform2;
				}
				if (rag.chest == null) {
					var position = pelvisT.position;
					num = position.z + Vector3.up.z * 0.45f;
					num2 = position.x + Vector3.up.x * 0.45f;
					num3 = position.y + Vector3.up.y * 0.45f;
				} else {
					var position2 = rag.chest.position;
					num = position2.z;
					num2 = position2.x;
					num3 = position2.y;
				}
				var vector3 = pelvisT.InverseTransformPoint(Head.position);
				neckLocal = vector3;
				var vector32 = pelvisT.InverseTransformPoint(new Vector3(num2, num3, num));
				chestLocal = vector32;
				var position3 = pelvisT.position;
				var vector33 = pelvisT.InverseTransformPoint(new Vector3(position3.x + (num2 - position3.x) * 0.5f, position3.y + (num3 - position3.y) * 0.5f, position3.z + (num - position3.z) * 0.5f));
				midLocal = vector33;
				var position4 = Head.position;
				if (Head.parent == null) {
					x_2 = Vector3.up.x;
					y_2 = Vector3.up.y;
					z_2 = Vector3.up.z;
				} else {
					var local2 = (position4.z - num) * (position4.z - num) + ((position4.x - num2) * (position4.x - num2) + (position4.y - num3) * (position4.y - num3));
					if (!(local2 > 1e-06f)) {
						x_2 = Vector3.up.x;
						y_2 = Vector3.up.y;
						z_2 = Vector3.up.z;
					} else {
						var parent = Head.parent;
						if (!(Mathf.Sqrt(local2) > 1e-05f)) {
							x = Vector3.zero.x;
							y = Vector3.zero.y;
							z = Vector3.zero.z;
						} else {
							x = (position4.x - num2) / Mathf.Sqrt(local2);
							y = (position4.y - num3) / Mathf.Sqrt(local2);
							z = (position4.z - num) / Mathf.Sqrt(local2);
						}
						var vector34 = parent.InverseTransformDirection(new Vector3(x, y, z));
						x_2 = vector34.x;
						y_2 = vector34.y;
						z_2 = vector34.z;
					}
				}
				headUpInParent = new Vector3(x_2, y_2, z_2);
				for (int local3 = 0; local3 < 4; local3++) {
					var limb2 = limbs[local3];
					if (!(limb2 == null || limb2.bodies == null || limb2.bodies.Length < 2 || limb2.bodies[0] == null || limb2.bodies[1] == null)) {
						var transform4 = limb2.bodies[0].transform;
						var transform5 = limb2.bodies[1].transform;
						if (limb2.bodies.Length >= 3) {
							if (limb2.bodies[2] == null) {
								transform3 = null;
							} else {
								transform3 = limb2.bodies[2].transform;
							}
						} else {
							transform3 = null;
						}
						var position5 = transform5.position;
						var position6 = transform4.position;
						var local4 = (position5.z - position6.z) * (position5.z - position6.z) + ((position5.x - position6.x) * (position5.x - position6.x) + (position5.y - position6.y) * (position5.y - position6.y));
						if (!(Mathf.Sqrt(local4) < 0.01f)) {
							if (transform3 == null) {
								var position7 = transform5.position;
								if (!(Mathf.Sqrt(local4) > 1e-05f)) {
									x_3 = Vector3.zero.x;
									y_3 = Vector3.zero.y;
									z_3 = Vector3.zero.z;
								} else {
									x_3 = (position5.x - position6.x) / Mathf.Sqrt(local4);
									y_3 = (position5.y - position6.y) / Mathf.Sqrt(local4);
									z_3 = (position5.z - position6.z) / Mathf.Sqrt(local4);
								}
								num5 = position7.x + Mathf.Sqrt(local4) * x_3 * 0.9f;
								num4 = position7.y + Mathf.Sqrt(local4) * y_3 * 0.9f;
								num6 = position7.z + Mathf.Sqrt(local4) * z_3 * 0.9f;
							} else {
								var position8 = transform3.position;
								num5 = position8.x;
								num4 = position8.y;
								num6 = position8.z;
							}
							var position9 = transform5.position;
							var local5 = (position9.z - num6) * (position9.z - num6) + ((position9.x - num5) * (position9.x - num5) + (position9.y - num4) * (position9.y - num4));
							if (!(Mathf.Sqrt(local5) < 0.01f)) {
								var list2 = dangles;
								var dangle = new GrahamVRKill.Body.Dangle { limb = limb2, upper = transform4, lower = transform5, l1 = Mathf.Sqrt(local4), l2 = Mathf.Sqrt(local5) };
								if (!(Mathf.Sqrt(local4) > 1e-05f)) {
									x_4 = Vector3.zero.x;
									y_4 = Vector3.zero.y;
									z_4 = Vector3.zero.z;
								} else {
									x_4 = (position5.x - position6.x) / Mathf.Sqrt(local4);
									y_4 = (position5.y - position6.y) / Mathf.Sqrt(local4);
									z_4 = (position5.z - position6.z) / Mathf.Sqrt(local4);
								}
								var vector35 = transform4.InverseTransformDirection(new Vector3(x_4, y_4, z_4));
								dangle.upDir = vector35;
								var position10 = transform5.position;
								var local6 = (num6 - position10.z) * (num6 - position10.z) + ((num5 - position10.x) * (num5 - position10.x) + (num4 - position10.y) * (num4 - position10.y));
								if (!(Mathf.Sqrt(local6) > 1e-05f)) {
									x_5 = Vector3.zero.x;
									y_5 = Vector3.zero.y;
									z_5 = Vector3.zero.z;
								} else {
									x_5 = (num5 - position10.x) / Mathf.Sqrt(local6);
									y_5 = (num4 - position10.y) / Mathf.Sqrt(local6);
									z_5 = (num6 - position10.z) / Mathf.Sqrt(local6);
								}
								var vector36 = transform5.InverseTransformDirection(new Vector3(x_5, y_5, z_5));
								dangle.lowDir = vector36;
								var vector37 = pelvisT.InverseTransformPoint(new Vector3(num5, num4, num6));
								dangle.ankleLocal = vector37;
								dangle.leg = (ulong)local3 > (ulong)(1);
								dangle.phase = (float)local3 * 1.7f;
								list2.Add(dangle);
							}
						}
					}
				}
			}

			public static Body Spawn(Vector3 hips, Quaternion facing, GrahamVRNetworkPlayer victim, float floor)
			{
				// Rebuilt from native code (token 0x0600078B, RVA 0x2F7DF68)
				LoadPrefab();
				if (ragdollPrefab == null) return null;
				var spawned = UnityEngine.Object.Instantiate(ragdollPrefab, hips, facing);
				spawned.name = "Monster Kill Body";
				var rag = spawned.GetComponent<GrahamVRGoreRagdoll>();
				if (rag == null) {
					UnityEngine.Object.Destroy(spawned);
					return null;
				}
				rag.blockAutoSever = true;
				float stretch = rag.maxStretch;
				rag.randomColour = false;
				rag.maxStretch = 0f;
				rag.Paint(ColourOf(victim));
				var body = new Body(spawned, rag) { normalStretch = stretch, floorY = floor };
				body.PlaceHips(hips);
				body.IgnoreLocalRig();
				body.runner = spawned.AddComponent<Ticker>();
				((Ticker)body.runner).body = body;
				return body;
			}

			private void PlaceHips(Vector3 hips)
			{
				// Rebuilt from native code (token 0x0600078C, RVA 0x2F7E4E8)
				if (Rag.pelvis != null) {
					var transform = go.transform;
					var position = transform.position;
					var position2 = Rag.pelvis.position;
					transform.position = new Vector3(position.x + (hips.x - position2.x), position.y + (hips.y - position2.y), position.z + (hips.z - position2.z));
				}
				Physics.SyncTransforms();
				var rigidbodyArray = bodies;
				if (rigidbodyArray.Length < 1) return;
				var local = 0;
				var num = rigidbodyArray.Length & 0xFFFFFFFF;
				while (true) {
					var rigidbody = rigidbodyArray[local];
					if (!(rigidbody == null || rigidbody.isKinematic)) {
						rigidbody.linearVelocity = Vector3.zero;
						rigidbody.angularVelocity = Vector3.zero;
					}
					if (local + 1 < (int)rigidbodyArray.Length) {
						local++;
						num = rigidbodyArray.Length;
						continue;
					}
					break;
				}
			}

			private void IgnoreLocalRig()
			{
				// Rebuilt from native code (token 0x0600078D, RVA 0x2F7E714)
				var root = GrahamVR.Company.GrahamVRLocalPlayer.Root;
				if (root == null) return;
				var componentsInChildren = go.GetComponentsInChildren<Collider>(true);
				var componentsInChildren2 = root.GetComponentsInChildren<Collider>(true);
				if (componentsInChildren.Length < 1) return;
				var local = 0;
				var num2 = componentsInChildren.Length & 0xFFFFFFFF;
				int num;
				while (true) {
					if (componentsInChildren2.Length < 1) {
						num = local;
					} else {
						var collider = componentsInChildren[local];
						var local2 = local;
						var local3 = 0;
						var num3 = componentsInChildren2.Length & 0xFFFFFFFF;
						while (true) {
							var collider2 = componentsInChildren2[local3];
							if (collider != null) {
								if (collider2 != null) {
									Physics.IgnoreCollision(collider, collider2, true);
								}
							}
							if (local3 + 1 < (int)componentsInChildren2.Length) {
								local3++;
								num3 = componentsInChildren2.Length;
								continue;
							}
							break;
						}
						num = local2;
					}
					if (num + 1 < (int)componentsInChildren.Length) {
						local = num + 1;
						num2 = componentsInChildren.Length;
						continue;
					}
					break;
				}
			}

			private static Color ColourOf(GrahamVRNetworkPlayer victim)
			{
				// Rebuilt from native code (token 0x0600078E, RVA 0x2F7E26C)
				if (victim != null && victim.photonView != null) {
					var view = victim.photonView;
					if (view.Owner != null && view.Owner.CustomProperties.TryGetValue("Colour", out object value) && value is string json) {
						var c = JsonUtility.FromJson<Color>(json);
						return new Color(c.r, c.g, c.b, 1f);
					}
				}
				var manager = GrahamVRNetworkManager.Manager;
				return manager == null ? Color.white : manager.Colour;
			}

			public void Grab(Transform hand, Hold hold, int heldLimb)
			{
				// Rebuilt from native code (token 0x0600078F, RVA 0x2F7ADDC)
				if (carrying) return;
				if (hand == null) return;
				gripTarget = hand;
				carrying = true;
				gripBlend = 0f;
				struggle = 1f;
				carriedParts.Clear();
				foreach (var rb in bodies) {
					if (rb == null) continue;
					carriedParts.Add(new Carried { body = rb, wasKinematic = rb.isKinematic, lastPos = rb.transform.position });
					rb.isKinematic = true;
				}
				Dangle ankle = null;
				foreach (var d in dangles) {
					d.held = false;
					d.p1 = d.lower.position;
					d.p2 = d.lower.position + d.lower.rotation * d.lowDir * d.l2;
					d.v1 = Vector3.zero;
					d.v2 = Vector3.zero;
					if (hold == Hold.Ankle && heldLimb >= 0 && heldLimb < limbs.Length && d.limb == limbs[heldLimb] && !d.limb.severed) {
						ankle = d;
					}
				}
				Vector3 toward;
				if (ankle != null) {
					ankle.held = true;
					anchorLocal = ankle.ankleLocal;
					toward = chestLocal;
				} else if (hold == Hold.Chest) {
					anchorLocal = chestLocal;
					toward = Vector3.zero;
				} else {
					anchorLocal = neckLocal;
					toward = midLocal;
				}
				var axis = Vector3.Scale(toward - anchorLocal, pelvisT.lossyScale);
				hangLength = Mathf.Max(axis.magnitude, 0.1f);
				axisLocal = axis.sqrMagnitude > 1e-06f ? axis.normalized : Vector3.down;
				startPos = pelvisT.position;
				startRot = pelvisRot = pelvisT.rotation;
				hang = pelvisT.TransformPoint(toward);
				hangVel = Vector3.zero;
				var up = Head.parent != null ? Head.parent.rotation * headUpInParent : Vector3.up;
				headPoint = Head.position + up * 0.2f;
				headVel = Vector3.zero;
			}

			private static Vector3 GripPoint(Transform hand)
			{
				// Rebuilt from native code (token 0x06000790, RVA 0x2F7E8F0)
				float num;
				float num2;
				float num3;
				float x;
				float y;
				float z;
				Vector3 vector3;
				var childCount = hand.childCount;
				if (childCount == 0) {
					var position = hand.position;
					x = position.x;
					y = position.y;
					z = position.z;
				} else {
					var x_2 = Vector3.zero.x;
					var y_2 = Vector3.zero.y;
					var z_2 = Vector3.zero.z;
					if (childCount < 1) {
						num = x_2;
						num2 = z_2;
						num3 = y_2;
					} else {
						var num4 = x_2;
						var num5 = z_2;
						var num6 = y_2;
						var local = 0;
						while (true) {
							vector3 = hand.GetChild(local).position;
							if (childCount != local + 1) {
								num4 += vector3.x;
								num5 += vector3.z;
								num6 += vector3.y;
								local++;
								continue;
							}
							break;
						}
						num = num4 + vector3.x;
						num2 = num5 + vector3.z;
						num3 = num6 + vector3.y;
					}
					var position2 = hand.position;
					x = position2.x + (num / (float)childCount - position2.x) * 0.7f;
					y = position2.y + (num3 / (float)childCount - position2.y) * 0.7f;
					z = position2.z + (num2 / (float)childCount - position2.z) * 0.7f;
				}
				return new Vector3(x, y, z);
			}

			private static void Swing(ref Vector3 p, ref Vector3 v, Vector3 push, float drag, float dt)
			{
				// Rebuilt from native code (token 0x06000791, RVA 0x2F7EA00)
				var local = ((1f - drag * dt) < 0 ? 0 : (1f - drag * dt > 1f ? 1f : 1f - drag * dt)) * (v.z + (push.z + GrahamVRKill.Body.Gravity.z) * dt);
				var local2 = (v.x + (push.x + GrahamVRKill.Body.Gravity.x) * dt) * ((1f - drag * dt) < 0 ? 0 : (1f - drag * dt > 1f ? 1f : 1f - drag * dt));
				var local3 = (v.y + (push.y + GrahamVRKill.Body.Gravity.y) * dt) * ((1f - drag * dt) < 0 ? 0 : (1f - drag * dt > 1f ? 1f : 1f - drag * dt));
				v = new Vector3(local2, local3, local);
				float num;
				float num2;
				float num3;
				if (!(local * local + (local2 * local2 + local3 * local3) > 256f)) {
					num = local;
					num2 = local2;
					num3 = local3;
				} else {
					num = local / Mathf.Sqrt(local * local + (local2 * local2 + local3 * local3)) * 16f;
					num2 = local2 / Mathf.Sqrt(local * local + (local2 * local2 + local3 * local3)) * 16f;
					num3 = local3 / Mathf.Sqrt(local * local + (local2 * local2 + local3 * local3)) * 16f;
				}
				v = new Vector3(num2, num3, num);
				var local4 = num * dt + p.z;
				p.x = num2 * dt + p.x;
				p.y = num3 * dt + p.y;
				p.z = local4;
			}

			private void KeepOut(ref Vector3 p, Vector3 centre, float radius)
			{
				// Rebuilt from native code (token 0x06000792, RVA 0x2F7EBA4)
				if (!(Mathf.Sqrt((p.x - centre.x) * (p.x - centre.x) + (p.y - centre.y) * (p.y - centre.y) + (p.z - centre.z) * (p.z - centre.z)) < radius)) return;
				if (!(Mathf.Sqrt((p.x - centre.x) * (p.x - centre.x) + (p.y - centre.y) * (p.y - centre.y) + (p.z - centre.z) * (p.z - centre.z)) > 1e-05f)) return;
				var local = centre.z + (p.z - centre.z) * (radius / Mathf.Sqrt((p.x - centre.x) * (p.x - centre.x) + (p.y - centre.y) * (p.y - centre.y) + (p.z - centre.z) * (p.z - centre.z)));
				var local2 = centre.y + (p.y - centre.y) * (radius / Mathf.Sqrt((p.x - centre.x) * (p.x - centre.x) + (p.y - centre.y) * (p.y - centre.y) + (p.z - centre.z) * (p.z - centre.z)));
				p.x = centre.x + (p.x - centre.x) * (radius / Mathf.Sqrt((p.x - centre.x) * (p.x - centre.x) + (p.y - centre.y) * (p.y - centre.y) + (p.z - centre.z) * (p.z - centre.z))); p.y = local2;
				p.z = local;
			}

			internal void Tick(float dt)
			{
				// Rebuilt from native code (token 0x06000793, RVA 0x2F7EC80)
				if (!carrying || dt <= 0 || gripTarget == null) return;
				dt = Mathf.Min(dt, 1f / 30f);
				var grip = GripPoint(gripTarget);
				gripBlend = Mathf.Min(gripBlend + dt / 0.22f, 1f);
				bool torn = AnythingTorn;
				var hangBefore = hang;
				struggle = Mathf.MoveTowards(struggle, torn ? 0f : 1f, dt * 2.5f);
				float floor = floorY + 0.1f;
				Swing(ref hang, ref hangVel, Vector3.zero, 2.2f, dt);
				var dir = (hang - grip).sqrMagnitude > 1e-08f ? (hang - grip).normalized : Vector3.down;
				hang = grip + dir * hangLength;
				if (hang.y < floor) {
					hang.y = floor;
					dir = (hang - grip).sqrMagnitude > 1e-08f ? (hang - grip).normalized : Vector3.down;
				}
				hangVel = (hang - hangBefore) / dt;
				pelvisRot = Quaternion.FromToRotation(pelvisRot * axisLocal, dir) * pelvisRot;
				float ease = Mathf.SmoothStep(0f, 1f, gripBlend);
				var offset = pelvisRot * Vector3.Scale(anchorLocal, pelvisT.lossyScale);
				pelvisT.SetPositionAndRotation(Vector3.Lerp(startPos, grip - offset, ease), Quaternion.Slerp(startRot, pelvisRot, ease));
				float keep = Mathf.Exp(dt * -12f);
				foreach (var r in rest) {
					if (r.t == null || r.t == pelvisT || !Carrying(r.t)) continue;
					r.t.localPosition = r.pos;
					if (r.t == Head || IsDangling(r.t)) continue;
					r.t.localRotation = Quaternion.Slerp(r.t.localRotation, r.rot, 1f - keep);
				}
				var chest = (Rag.chest != null ? Rag.chest.transform : pelvisT).position;
				var pelvis = pelvisT.position;
				if (Head.parent != null && Carrying(Head)) {
					var up = Head.parent.rotation * headUpInParent;
					var headBefore = headPoint;
					Swing(ref headPoint, ref headVel, Vector3.zero, 3f, dt);
					var want = (headPoint - Head.position).sqrMagnitude > 1e-08f ? (headPoint - Head.position).normalized : up;
					var look = Vector3.RotateTowards(up, want, 0.7330383f, 0f);
					headPoint = look * 0.2f + Head.position;
					headVel = (headPoint - headBefore) / dt;
					var restRot = Head.parent.rotation * RestOf(Head);
					Head.rotation = Quaternion.FromToRotation(up, look) * restRot;
				}
				float time = Time.time;
				foreach (var d in dangles) {
					if (d.limb.severed || d.upper == null || d.lower == null || !Carrying(d.upper)) continue;
					if (d.held) {
						d.upper.localRotation = Quaternion.Slerp(d.upper.localRotation, RestOf(d.upper), 1f - keep);
						d.lower.localRotation = Quaternion.Slerp(d.lower.localRotation, RestOf(d.lower), 1f - keep);
						continue;
					}
					var kick = Vector3.zero;
					if (struggle > 0.01f) {
						float amp = d.leg ? 38f : 30f;
						float w = time * (d.leg ? 11f : 8f);
						kick = new Vector3(Mathf.Sin(d.phase + w), Mathf.Sin(d.phase * 2.1f + w * 0.73f), Mathf.Sin(d.phase * 0.6f + w * 1.31f)) * (struggle * amp);
					}
					var shoulder = d.upper.position;
					var p1Before = d.p1;
					var p2Before = d.p2;
					Swing(ref d.p1, ref d.v1, kick * 0.5f, 3.5f, dt);
					Swing(ref d.p2, ref d.v2, kick, 3.5f, dt);
					for (int i = 0; i < 2; i++) {
						d.p1 = shoulder + ((d.p1 - shoulder).sqrMagnitude > 1e-08f ? (d.p1 - shoulder).normalized : Vector3.down) * d.l1;
						KeepOut(ref d.p1, chest, 0.17f);
						KeepOut(ref d.p1, pelvis, 0.17f);
						if (d.p1.y < floor) {
							d.p1.y = floor;
						}
						d.p2 = d.p1 + ((d.p2 - d.p1).sqrMagnitude > 1e-08f ? (d.p2 - d.p1).normalized : Vector3.down) * d.l2;
						KeepOut(ref d.p2, chest, 0.2f);
						KeepOut(ref d.p2, pelvis, 0.2f);
						if (d.p2.y < floor) {
							d.p2.y = floor;
						}
					}
					var toElbow = d.p1 - shoulder;
					if (toElbow.sqrMagnitude > 1e-08f) {
						d.upper.rotation = Quaternion.FromToRotation(d.upper.rotation * d.upDir, toElbow) * d.upper.rotation;
					}
					var toHand = d.p2 - d.lower.position;
					if (toHand.sqrMagnitude > 1e-08f) {
						d.lower.rotation = Quaternion.FromToRotation(d.lower.rotation * d.lowDir, toHand) * d.lower.rotation;
					}
					d.p1 = d.lower.position;
					d.p2 = d.lower.position + d.lower.rotation * d.lowDir * d.l2;
					d.v1 = (d.p1 - p1Before) / dt;
					d.v2 = (d.p2 - p2Before) / dt;
				}
				foreach (var c in carriedParts) {
					if (c.body == null) continue;
					var pos = c.body.transform.position;
					var last = c.lastPos;
					c.lastPos = pos;
					c.vel = Vector3.Lerp(c.vel, (pos - last) / dt, 0.5f);
				}
			}

			private bool Carrying(Transform t)
			{
				// Rebuilt from native code (token 0x06000795, RVA 0x2F80444)
				foreach (var c in carriedParts) {
					if (c.body != null && c.body.transform == t) return true;
				}
				return false;
			}

			private bool IsDangling(Transform t)
			{
				// Rebuilt from native code (token 0x06000796, RVA 0x2F80628)
				foreach (var d in dangles) {
					if (d.upper == t || d.lower == t) return true;
				}
				return false;
			}

			private Quaternion RestOf(Transform t)
			{
				// Rebuilt from native code (token 0x06000797, RVA 0x2F807E0)
				foreach (var r in rest) {
					if (r.t == t) return r.rot;
				}
				return t.localRotation;
			}

			private void DropFromGrip(Rigidbody[] parts)
			{
				// Rebuilt from native code (token 0x06000798, RVA 0x2F809B0)
				if (parts == null) return;
				if (parts.Length < 1) return;
				var local = 0;
				var num2 = parts.Length & 0xFFFFFFFF;
				int num;
				while (true) {
					var rigidbody = parts[local];
					if (rigidbody == null) {
						num = local;
					} else if (carriedParts.Count < 1) {
						num = local;
					} else {
						var count = carriedParts.Count;
						var local2 = local;
						do {
							if (carriedParts[count - 1].body == rigidbody) {
								rigidbody.isKinematic = carriedParts[count - 1].wasKinematic;
								carriedParts.RemoveAt(count - 1);
							}
							count--;
						} while (count > 0);
						num = local2;
					}
					if (num + 1 < (int)parts.Length) {
						local = num + 1;
						num2 = parts.Length;
						continue;
					}
					break;
				}
			}

			private void LetGo()
			{
				// Rebuilt from native code (token 0x06000799, RVA 0x2F80B48)
				if (!carrying) return;
				gripTarget = null;
				carrying = false;
				Physics.SyncTransforms();
				foreach (var c in carriedParts) {
					if (c.body == null) continue;
					c.body.isKinematic = c.wasKinematic;
					if (c.body.isKinematic) continue;
					c.body.linearVelocity = Vector3.ClampMagnitude(c.vel, 9f);
					c.body.angularVelocity = Vector3.zero;
				}
				carriedParts.Clear();
			}

			public void Hit(Vector3 push)
			{
				// Rebuilt from native code (token 0x0600079A, RVA 0x2F7B750)
				var core = Rag.chest != null ? Rag.chest : Rag.pelvis;
				if (!carrying) {
					foreach (var rb in bodies) {
						if (rb == null || rb.isKinematic) continue;
						rb.AddForce(push * (rb == Rag.pelvis ? 0.6f : 1f), ForceMode.VelocityChange);
					}
					if (Rag.chest != null && !Rag.chest.isKinematic) {
						Rag.chest.AddTorque(UnityEngine.Random.onUnitSphere * Mathf.Min(push.magnitude * 0.25f, 2f), ForceMode.VelocityChange);
					}
				} else {
					hangVel += push * 0.7f;
					headVel += push * 0.8f + UnityEngine.Random.insideUnitSphere * 1.5f;
					foreach (var d in dangles) {
						d.v1 += push * 0.6f + UnityEngine.Random.insideUnitSphere * 1.5f;
						d.v2 += push * 0.9f + UnityEngine.Random.insideUnitSphere * 2.5f;
					}
				}
				if (core == null) return;
				var at = core.worldCenterOfMass + UnityEngine.Random.insideUnitSphere * 0.15f;
				var dir = push.sqrMagnitude > 0.01f ? push.normalized : Vector3.up;
				GrahamVRGoreFX.Burst(at, dir, 28, 0.9f, Rag.DebrisRoot);
				GrahamVRGoreFX.Meat(at, dir, 1, Rag.DebrisRoot);
				if (Rag.assets != null) {
					GrahamVRGoreFX.Sound(Rag.assets.squelch, at, 0.7f, 0.08f, 14f);
				}
				if (GrahamVRGoreFX.Floor(at, out var hit)) {
					GrahamVRGoreFX.Decal(hit.point, hit.normal, UnityEngine.Random.Range(0.35f, 0.7f), false, push * 0.2f);
				}
			}

			public void Tear(int index, Vector3 push)
			{
				// Rebuilt from native code (token 0x0600079B, RVA 0x2F7BFF4)
				if (index < 0 || index >= limbs.Length) return;
				var limb = limbs[index];
				if (limb == null || limb.severed) return;
				foreach (var d in dangles) {
					if (d.limb == limb && d.held) {
						LetGo();
					}
				}
				var fling = Vector3.zero;
				if (carrying && limb.root != null) {
					foreach (var c in carriedParts) {
						if (c.body == limb.root) {
							fling = c.vel;
						}
					}
				}
				Rag.ForceSever(limb, true);
				DropFromGrip(limb.bodies);
				var parts = limb.bodies;
				if (parts != null && parts.Length > 0) {
					foreach (var rb in parts) {
						if (rb == null || rb.isKinematic) continue;
						rb.linearVelocity = Vector3.ClampMagnitude(fling, 6f);
						rb.AddForce(push, ForceMode.VelocityChange);
					}
				}
				if (!carrying) {
					if (Rag.chest == null || Rag.chest.isKinematic) return;
					Rag.chest.AddForce(push * -0.25f, ForceMode.VelocityChange);
					return;
				}
				hangVel += push * -0.6f;
				headVel += push * -0.5f;
			}

			public void SplitInHalf(Vector3 push)
			{
				// Rebuilt from native code (token 0x0600079C, RVA 0x2F7C5B8)
				if (!Rag.IsTorsoSplit) {
					LetGo();
					Rag.ForceSplitTorso();
					Hit(push);
				}
			}

			public void RipHeadOff(Vector3 push)
			{
				// Rebuilt from native code (token 0x0600079D, RVA 0x2F7C62C)
				float x;
				float y;
				float z;
				if (Rag.head == null || Rag.head.severed) {
					x = push.x;
					y = push.y;
					z = push.z;
				} else {
					LetGo();
					Rag.ForceSever(Rag.head, true);
					var bodies2 = Rag.head.bodies;
					if (!(bodies2 == null || bodies2.Length < 1)) {
						var local = 0;
						var num = bodies2.Length & 0xFFFFFFFF;
						while (true) {
							var rigidbody = bodies2[local];
							if (!(rigidbody == null || rigidbody.isKinematic)) {
								rigidbody.AddForce(new Vector3(push.x, Mathf.Abs(push.y) * 0.4f, push.z), ForceMode.VelocityChange);
							}
							if (local + 1 < (int)bodies2.Length) {
								local++;
								num = bodies2.Length;
								continue;
							}
							break;
						}
					}
					x = push.x * 0.5f;
					y = push.y * 0.5f;
					z = push.z * 0.5f;
				}
				Hit(new Vector3(x, y, z));
			}

			public void Release(Vector3 push)
			{
				// Rebuilt from native code (token 0x0600079E, RVA 0x2F7C7B0)
				LetGo();
				if ((push.z - Vector3.zero.z) * (push.z - Vector3.zero.z) + ((push.x - Vector3.zero.x) * (push.x - Vector3.zero.x) + (push.y - Vector3.zero.y) * (push.y - Vector3.zero.y)) < 9.9999994e-11f) return;
				Hit(push);
			}

			public void HandBack()
			{
				// Rebuilt from native code (token 0x0600079F, RVA 0x2F80EC4)
				if (Rag == null) return;
				Rag.blockAutoSever = false;
				Rag.maxStretch = normalStretch;
			}

			public void DisposeAfter(float seconds)
			{
				// Rebuilt from native code (token 0x060007A0, RVA 0x2F80F44)
				if (runner == null) return;
				runner.StartCoroutine(Dispose(seconds));
			}

			private IEnumerator Dispose(float seconds)
			{
				// Rebuilt from native code (token 0x060007A1, RVA 0x2F80FEC)
				yield return new WaitForSeconds(seconds);
				if (this.go != null) {
					UnityEngine.Object.Destroy(this.go);
				}
			}

			static Body()
			{
				// Rebuilt from native code (token 0x060007A2, RVA 0x2F81070)
				GrahamVRKill.Body.Gravity = new Vector3(0f, -14f, 0f);
			}
		}

		public const int OfflineActor = -1;

		private const byte KillEvent = 181;

		private const string RagdollPath = "Gore/GoreTubby";

		public KillStyle style;

		public Animator animator;

		public Transform gripHand;

		public float killDistance;

		public Transform respawnPoint;

		public float corpseTime;

		[Header("Sounds (optional)")]
		public AudioSource sfx;

		public AudioClip grabSound;

		public AudioClip[] hitSounds;

		public AudioClip roarSound;

		public AudioClip slamSound;

		public AudioClip throwSound;

		public AudioClip killSound;

		public AudioSource growlSource;

		public AudioClip[] growls;

		public float chaseSoundSpeed;

		private const int ArmL = 0;

		private const int ArmR = 1;

		private const int LegL = 2;

		private const int LegR = 3;

		private const int Head = 4;

		public const float SceneLength = 4.2f;

		public const float MaxCorpseTime = 8f;

		private const float FadeOutTime = 0.6f;

		private const float BlackTime = 0.5f;

		private const float RespawnGrace = 4f;

		private static readonly Dictionary<string, GrahamVRKill> monsters;

		private static readonly Dictionary<int, float> deadUntil;

		private static float noKillsUntil;

		private static Vector3 startPos;

		private static Quaternion startRot;

		private static bool hasStart;

		private static GameObject ragdollPrefab;

		private GrahamVRAi ai;

		private NavMeshAgent agent;

		private bool playing;

		private float playingUntil;

		private List<Renderer> sceneHidden;

		private List<Canvas> sceneTags;

		private Vector3 chaseLastPos;

		private float chaseSpeed;

		private float nextGrowl;

		private Vector3 holdPos;

		private Quaternion holdRot;

		private Transform headBone;

		private Transform lookAt;

		private Vector3 headForward;

		private float lookWeight;

		private const float MaxCatchHeight = 2.6f;

		private static readonly RaycastHit[] wallHits;

		public static bool Immune;

		private static readonly RaycastHit[] roomHits;

		private static readonly float[] TurnsToTry;

		public bool Playing
		{
			get
			{
				// Rebuilt from native code (token 0x0600076A, RVA 0x2F78458)
				return playing;
			}
		}

		private static int LocalActor
		{
			get
			{
				// Rebuilt from native code (token 0x0600076C, RVA 0x2F78460)
				int num;
				if (!Photon.Pun.PhotonNetwork.InRoom) {
					num = -1;
				} else {
					num = Photon.Pun.PhotonNetwork.LocalPlayer.ActorNumber;
				}
				return num;
			}
		}

		private static Beat[] BeatsFor(KillStyle style)
		{
			// Rebuilt from native code (token 0x06000769, RVA 0x2F780E8)
			Beat[] beatArray;
			if (style == KillStyle.PoPincher) {
				var beatArray2 = new Beat[5];
				var length = beatArray2.Length;
				beatArray2[0].push.y = 0f;
				beatArray2[0].push.z = 0f;
				beatArray2[0].push.x = 0f;
				beatArray2[0].time = 0.4f;
				beatArray2[0].act = Act.Grab;
				beatArray2[0].limb = unchecked((int)0xFFFFFFFF);
				beatArray2[1].time = 1.75f;
				beatArray2[1].act = Act.Sever;
				beatArray2[1].limb = 1;
				beatArray2[1].push.x = 1.5f;
				beatArray2[1].push.y = 0.8f;
				beatArray2[1].push.z = 1.5f;
				beatArray2[2].time = 2.3f;
				beatArray2[2].act = Act.Sever;
				beatArray2[2].limb = 0;
				beatArray2[2].push.x = -1.5f;
				beatArray2[2].push.y = 0.8f;
				beatArray2[2].push.z = 1.5f;
				beatArray2[3].time = 2.7f;
				beatArray2[3].act = Act.Hit;
				beatArray2[3].limb = unchecked((int)0xFFFFFFFF);
				beatArray2[3].push.x = 0f;
				beatArray2[3].push.y = 0.5f;
				beatArray2[3].push.z = 2f;
				beatArray2[4].time = 3.05f;
				beatArray2[4].act = Act.Release;
				beatArray2[4].limb = unchecked((int)0xFFFFFFFF);
				beatArray2[4].push.x = 8f;
				beatArray2[4].push.y = 3.5f;
				beatArray2[4].push.z = 2f;
				beatArray = beatArray2;
			} else if (style != KillStyle.TinkyTank) {
				var beatArray3 = new Beat[7];
				var length2 = beatArray3.Length;
				beatArray3[0].push.y = 0f;
				beatArray3[0].push.z = 0f;
				beatArray3[0].push.x = 0f;
				beatArray3[0].time = 0.25f;
				beatArray3[0].act = Act.Grab;
				beatArray3[0].limb = unchecked((int)0xFFFFFFFF);
				beatArray3[1].time = 0.7f;
				beatArray3[1].act = Act.Hit;
				beatArray3[1].limb = unchecked((int)0xFFFFFFFF);
				beatArray3[1].push.x = 0f;
				beatArray3[1].push.y = 0.5f;
				beatArray3[1].push.z = 3f;
				beatArray3[2].act = Act.Hit;
				beatArray3[2].limb = unchecked((int)0xFFFFFFFF);
				beatArray3[2].time = 1f;
				beatArray3[2].push.x = -1f;
				beatArray3[2].push.y = 0.5f;
				beatArray3[2].push.z = 3f;
				beatArray3[3].time = 1.3f;
				beatArray3[3].act = Act.Sever;
				beatArray3[3].limb = 3;
				beatArray3[3].push.x = -1f;
				beatArray3[3].push.y = 1f;
				beatArray3[3].push.z = 2f;
				beatArray3[4].act = Act.Hit;
				beatArray3[4].limb = unchecked((int)0xFFFFFFFF);
				beatArray3[4].time = 1.6f;
				beatArray3[4].push.x = 0f;
				beatArray3[4].push.y = 1f;
				beatArray3[4].push.z = 4f;
				beatArray3[5].time = 2f;
				beatArray3[5].act = Act.Release;
				beatArray3[5].limb = unchecked((int)0xFFFFFFFF);
				beatArray3[5].push.x = 0f;
				beatArray3[5].push.y = -1f;
				beatArray3[5].push.z = 0.5f;
				beatArray3[6].time = 2.95f;
				beatArray3[6].act = Act.HeadRip;
				beatArray3[6].limb = unchecked((int)0xFFFFFFFF);
				beatArray3[6].push.x = 0f;
				beatArray3[6].push.y = -6f;
				beatArray3[6].push.z = 0f;
				beatArray = beatArray3;
			} else {
				var beatArray4 = new Beat[4];
				var length3 = beatArray4.Length;
				beatArray4[0].push.y = 0f;
				beatArray4[0].push.z = 0f;
				beatArray4[0].push.x = 0f;
				beatArray4[0].time = 0.45f;
				beatArray4[0].act = Act.Grab;
				beatArray4[0].limb = 2;
				beatArray4[1].time = 1.55f;
				beatArray4[1].act = Act.Hit;
				beatArray4[1].limb = unchecked((int)0xFFFFFFFF);
				beatArray4[1].push.x = 0f;
				beatArray4[1].push.y = 1.5f;
				beatArray4[1].push.z = 0f;
				beatArray4[2].time = 1.95f;
				beatArray4[2].act = Act.Split;
				beatArray4[2].limb = unchecked((int)0xFFFFFFFF);
				beatArray4[2].push.x = 0f;
				beatArray4[2].push.y = -3f;
				beatArray4[2].push.z = 1f;
				beatArray4[3].act = Act.Hit;
				beatArray4[3].limb = unchecked((int)0xFFFFFFFF);
				beatArray4[3].time = 3.05f;
				beatArray4[3].push.x = 0f;
				beatArray4[3].push.y = 4.5f;
				beatArray4[3].push.z = 9f;
				beatArray = beatArray4;
			}
			return beatArray;
		}

		public static bool IsDead(int actor)
		{
			// Rebuilt from native code (token 0x0600076B, RVA 0x2F77520)
			bool flag;
			var num = 0f;
			if (!GrahamVRKill.deadUntil.TryGetValue(actor, out num)) {
				flag = false;
			} else {
				flag = Time.time < num;
			}
			return flag;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			// Rebuilt from native code (token 0x0600076D, RVA 0x2F784E4)
			GrahamVRKill.monsters.Clear();
			GrahamVRKill.deadUntil.Clear();
			GrahamVRKill.ragdollPrefab = null;
			GrahamVRKill.noKillsUntil = 0f;
			GrahamVRKill.hasStart = false;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Listen()
		{
			// Rebuilt from native code (token 0x0600076E, RVA 0x2F785A4)
			Photon.Pun.PhotonNetwork.NetworkingClient.EventReceived -= GrahamVRKill.OnEvent;
			Photon.Pun.PhotonNetwork.NetworkingClient.EventReceived += GrahamVRKill.OnEvent;
		}

		private static void OnEvent(EventData e)
		{
			// Rebuilt from native code (token 0x0600076F, RVA 0x2F78698)
			if (e.Code != KillEvent) return;
			if (!(e.CustomData is object[] data) || data.Length < 4) return;
			if (!(data[0] is string name)) return;
			if (!monsters.TryGetValue(name, out var kill) || kill == null) return;
			kill.Play((int)data[1], (Vector3)data[2], (float)data[3]);
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000770, RVA 0x2F78900)
			GrahamVRKill.monsters[this.name] = this;
			ai = GetComponent<GrahamVRAi>();
			agent = GetComponent<NavMeshAgent>();
			if (animator == null) {
				animator = GetComponentInChildren<Animator>();
			}
			if (animator != null) {
				foreach (var transform in animator.GetComponentsInChildren<Transform>(true)) {
					if (transform.name == "head") {
						headBone = transform;
						headForward = Quaternion.Inverse(transform.rotation) * this.transform.forward;
						break;
					}
				}
			}
			nextGrowl = Time.time + UnityEngine.Random.Range(7f, 15f);
			if (growlSource == null) return;
			growlSource.playOnAwake = false;
			growlSource.spatialBlend = 1f;
			growlSource.rolloffMode = AudioRolloffMode.Linear;
			growlSource.minDistance = 1f;
			growlSource.maxDistance = 15f;
		}

		private IEnumerator Start()
		{
			// Rebuilt from native code (token 0x06000771, RVA 0x2F78C90)
			noKillsUntil = Mathf.Max(noKillsUntil, Time.time + 3f);
			LoadPrefab();
			yield return new WaitForSeconds(UnityEngine.Random.Range(2f, 4f));
			if (!hasStart && GrahamVR.Company.GrahamVRLocalPlayer.Body != null) {
				hasStart = true;
				startPos = GrahamVR.Company.GrahamVRLocalPlayer.Body.position;
				startRot = GrahamVR.Company.GrahamVRLocalPlayer.Body.rotation;
			}
		}

		private static void LoadPrefab()
		{
			// Rebuilt from native code (token 0x06000772, RVA 0x2F78CE8)
			if (GrahamVRKill.ragdollPrefab == null) {
				GrahamVRKill.ragdollPrefab = UnityEngine.Resources.Load<GameObject>("Gore/GoreTubby");
			}
			if (GrahamVRKill.ragdollPrefab != null) {
				var grahamVRGoreRagdoll = GrahamVRKill.ragdollPrefab.GetComponent<GrahamVRGoreRagdoll>();
				if (grahamVRGoreRagdoll == null) return;
				if (grahamVRGoreRagdoll.assets == null) return;
				if (GrahamVRGoreFX.A != null) return;
				GrahamVRGoreFX.A = grahamVRGoreRagdoll.assets;
				return;
			}
			UnityEngine.Debug.LogWarning("[GrahamKill] Resources/Gore/GoreTubby not found - no gore body will spawn.");
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000773, RVA 0x2F78FA4)
			GrahamVRKill grahamVRKill = default;
			if (!GrahamVRKill.monsters.TryGetValue(this.name, out grahamVRKill)) return;
			if (grahamVRKill != this) return;
			GrahamVRKill.monsters.Remove(this.name);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000774, RVA 0x2F790D8)
			UpdateChaseSound();
			if (playing && Time.time > playingUntil) {
				StopAllCoroutines();
				lookAt = null;
				if (animator != null) {
					animator.CrossFadeInFixedTime("Locomotion", 0.3f);
				}
				if (sceneHidden != null) {
					ShowAvatar(sceneHidden);
					sceneHidden = null;
				}
				if (sceneTags != null) {
					foreach (var tag in sceneTags) {
						if (tag != null) {
							tag.enabled = true;
						}
					}
					sceneTags = null;
				}
				GrahamVRMonsterAura.SetKilling(false);
				Resume();
			}
			if (!hasStart && Time.time > 2f && GrahamVR.Company.GrahamVRLocalPlayer.Body != null) {
				hasStart = true;
				startPos = GrahamVR.Company.GrahamVRLocalPlayer.Body.position;
				startRot = GrahamVR.Company.GrahamVRLocalPlayer.Body.rotation;
			}
			if (Immune) return;
			if (playing) return;
			if (Time.time < noKillsUntil) return;
			if (IsDead(LocalActor)) return;
			var head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (head == null) return;
			var victim = head.position;
			var me = transform.position;
			if (!(new Vector3(victim.x - me.x, 0f, victim.z - me.z).magnitude <= killDistance)) return;
			float above = victim.y - me.y;
			if (!(above > -1f) || !(above < MaxCatchHeight)) return;
			if (WallBetween(head.position)) return;
			Catch(head.position);
		}

		private bool WallBetween(Vector3 victimHead)
		{
			// Rebuilt from native code (token 0x06000775, RVA 0x2F79B68)
			var from = transform.position + Vector3.up * (Mathf.Max(transform.lossyScale.y, 0.5f) * 1.2f);
			var to = victimHead - from;
			float distance = to.magnitude;
			if (distance < 0.05f) return false;
			int count = Physics.RaycastNonAlloc(from, to / distance, wallHits, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
			for (int i = 0; i < count; i++) {
				var col = wallHits[i].collider;
				if (col == null || col.attachedRigidbody != null) continue;
				if (col.transform.IsChildOf(transform)) continue;
				if (col.GetComponentInParent<GrahamVRKill>() != null) continue;
				return true;
			}
			return false;
		}

		private void UpdateChaseSound()
		{
			// Rebuilt from native code (token 0x06000776, RVA 0x2F79600)
			var position = this.transform.position;
			var position2 = this.transform.position;
			var x = chaseLastPos.x;
			chaseLastPos.x = position2.x;
			chaseLastPos.y = position2.y;
			var z = chaseLastPos.z;
			chaseLastPos.z = position2.z;
			float num;
			if (!(Time.deltaTime > 0)) {
				num = 0;
			} else {
				var deltaTime = Time.deltaTime;
				num = Mathf.Sqrt((position.x - x) * (position.x - x) + (position.z - z) * (position.z - z)) / deltaTime;
			}
			var num4 = Mathf.Exp(Time.deltaTime * -4f);
			chaseSpeed = chaseSpeed + (num - chaseSpeed) * ((1f - num4) < 0 ? 0 : (1f - num4 > 1f ? 1f : 1f - num4));
			if (playing) return;
			if (growlSource == null) return;
			if (growls == null) return;
			if (growls.Length == 0) return;
			var num5 = chaseSpeed;
			var num6 = chaseSoundSpeed;
			if (!(!(Time.time < nextGrowl))) {
				if (!(num5 > num6)) return;
				if (!(nextGrowl - Time.time > 3f)) return;
			}
			growlSource.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
			growlSource.PlayOneShot(growls[(int)UnityEngine.Random.Range(0, growls.Length)], (num5 > num6 ? 1f : 0.55f));
			var time = Time.time;
			float num2;
			float num3;
			if (!(num5 > num6)) {
				num2 = 7f;
				num3 = 15f;
			} else {
				num2 = 1.5f;
				num3 = 3f;
			}
			nextGrowl = time + UnityEngine.Random.Range(num2, num3);
		}

		[ContextMenu("Test kill on me (play mode)")]
		public void KillLocalPlayer()
		{
			// Rebuilt from native code (token 0x06000777, RVA 0x2F7A2BC)
			if (!UnityEngine.Application.isPlaying) return;
			if (GrahamVR.Company.GrahamVRLocalPlayer.Head == null) return;
			if (!GrahamVRKill.IsDead(GrahamVRKill.LocalActor)) {
				Catch(GrahamVR.Company.GrahamVRLocalPlayer.Head.position);
			}
		}

		private void Catch(Vector3 victimPos)
		{
			// Rebuilt from native code (token 0x06000778, RVA 0x2F79EF8)
			float y;
			var position = this.transform.position;
			if (!((victimPos.x - position.x) * (victimPos.x - position.x) + (victimPos.z - position.z) * (victimPos.z - position.z) > 0.01f)) {
				y = this.transform.eulerAngles.y;
			} else {
				y = Quaternion.LookRotation(new Vector3(victimPos.x - position.x, 0, victimPos.z - position.z)).eulerAngles.y;
			}
			var num = GrahamVRKill.ClearYaw(this.transform.position, y);
			var localActor = GrahamVRKill.LocalActor;
			if (Photon.Pun.PhotonNetwork.InRoom) {
				var array = new object[] { this.name, localActor, this.transform.position, num };
				Photon.Pun.PhotonNetwork.RaiseEvent((byte)0xB5, array, new Photon.Realtime.RaiseEventOptions { Receivers = Photon.Realtime.ReceiverGroup.Others }, SendOptions.SendReliable);
			}
			Play(localActor, this.transform.position, num);
		}

		private static float ClearYaw(Vector3 at, float yaw)
		{
			// Rebuilt from native code (token 0x06000779, RVA 0x2F7A3B8)
			foreach (float turn in TurnsToTry) {
				float tryYaw = turn + yaw;
				var dir = Quaternion.Euler(0f, tryYaw, 0f) * Vector3.forward;
				int count = Physics.SphereCastNonAlloc(at + Vector3.up * 1.2f, 0.4f, dir, roomHits, 1.9f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
				bool blocked = false;
				for (int i = 0; i < count; i++) {
					var col = roomHits[i].collider;
					if (col != null && col.attachedRigidbody == null) {
						blocked = true;
						break;
					}
				}
				if (!blocked) return tryYaw;
			}
			return yaw;
		}

		private void Play(int actor, Vector3 monsterPos, float yaw)
		{
			// Rebuilt from native code (token 0x0600077A, RVA 0x2F78874)
			if (playing) return;
			if (!this.isActiveAndEnabled) return;
			StartCoroutine(Scene(actor, monsterPos, yaw));
		}

		private IEnumerator Scene(int actor, Vector3 monsterPos, float yaw)
		{
			// Rebuilt from native code (token 0x0600077B, RVA 0x2F7A72C)
			playing = true;
			playingUntil = Time.time + SceneLength + 1.5f;
			bool mine = actor == LocalActor;
			deadUntil[actor] = Time.time + (SceneLength + FadeOutTime + BlackTime);
			if (ai != null) {
				ai.enabled = false;
			}
			if (agent != null && agent.enabled && agent.isOnNavMesh) {
				agent.isStopped = true;
				agent.velocity = Vector3.zero;
			}
			holdPos = monsterPos;
			holdRot = Quaternion.Euler(0f, yaw, 0f);
			var oldCulling = AnimatorCullingMode.AlwaysAnimate;
			if (animator != null) {
				oldCulling = animator.cullingMode;
				animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
				animator.CrossFadeInFixedTime("kill", 0.12f);
			}
			var player = FindPlayer(actor);
			var hidden = HideAvatar(player);
			sceneHidden = hidden;
			var hiddenTags = new List<Canvas>();
			sceneTags = hiddenTags;
			if (player != null) {
				foreach (var tag in player.GetComponentsInChildren<Canvas>(true)) {
					if (tag.enabled) {
						tag.enabled = false;
						hiddenTags.Add(tag);
					}
				}
			}
			var forward = holdRot * Vector3.forward;
			Body body = null;
			try {
				body = Body.Spawn(holdPos + forward * 0.95f + Vector3.up * 0.8f, Quaternion.LookRotation(-forward), player, holdPos.y);
			} catch (Exception ex) {
				Debug.LogException(ex);
			}
			lookAt = body != null ? body.Chest : null;
			if (mine) {
				try {
					GrahamVRMonsterDeathView.Begin(body != null ? body.Head : transform, SceneLength, FadeOutTime, BlackTime, RespawnPose());
				} catch (Exception ex) {
					Debug.LogException(ex);
				}
				GrahamVRMonsterAura.SetKilling(true);
			}
			PlaySound(roarSound, 1f);
			var beats = BeatsFor(style);
			int next = 0;
			float t = 0f;
			while (t < SceneLength) {
				while (next < beats.Length && t >= beats[next].time) {
					try {
						Fire(beats[next++], body);
					} catch (Exception ex) {
						Debug.LogException(ex);
					}
				}
				yield return null;
				t += Time.deltaTime;
			}
			lookAt = null;
			try {
				if (body != null) {
					body.Release(Vector3.zero);
					body.HandBack();
					body.DisposeAfter(Mathf.Min(corpseTime, MaxCorpseTime));
				}
			} catch (Exception ex) {
				Debug.LogException(ex);
			}
			if (mine) {
				GrahamVRMonsterAura.SetKilling(false);
				noKillsUntil = Time.time + FadeOutTime + BlackTime + RespawnGrace;
			}
			if (animator != null) {
				animator.CrossFadeInFixedTime("Locomotion", 0.3f);
				animator.cullingMode = oldCulling;
			}
			Resume();
			yield return new WaitForSeconds(1.1f);
			sceneHidden = null;
			ShowAvatar(hidden);
			foreach (var tag in hiddenTags) {
				if (tag != null) {
					tag.enabled = true;
				}
			}
			if (mine) {
				noKillsUntil = Time.time + RespawnGrace;
			}
		}

		private void Resume()
		{
			// Rebuilt from native code (token 0x0600077C, RVA 0x2F79A10)
			int num;
			var grahamVRMonsterGore = GetComponent<GrahamVRMonsterGore>();
			if (grahamVRMonsterGore == null || !grahamVRMonsterGore.downed) {
				if (!(agent == null || !agent.enabled || !agent.isOnNavMesh)) {
					agent.isStopped = false;
				}
				num = 0;
			} else {
				num = 1;
			}
			if (((num | ((!(ai != null)) ? 1 : 0)) & (1L << 0)) == 0) {
				ai.enabled = true;
			}
			playing = false;
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x0600077D, RVA 0x2F7A7D8)
			if (!playing) return;
			this.transform.SetPositionAndRotation(holdPos, holdRot);
			WatchVictim();
		}

		private void WatchVictim()
		{
			// Rebuilt from native code (token 0x0600077E, RVA 0x2F7A824)
			float x;
			float y;
			float z;
			if (!(headBone == null)) {
				if (lookAt != null) {
					var deltaTime = Time.deltaTime;
					lookWeight = (!(Mathf.Abs(0.65f - lookWeight) <= deltaTime + deltaTime) ? lookWeight + (!(0.65f - lookWeight >= 0) ? -(deltaTime + deltaTime) : deltaTime + deltaTime) : 0.65f);
					var vector3 = headBone.rotation * headForward;
					var position = lookAt.position;
					var position2 = headBone.position;
					var local = (position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y));
					if (local < 0.01f) {
						return;
					}
					if (!(Mathf.Sqrt(local) > 1e-05f)) {
						x = Vector3.zero.x;
						y = Vector3.zero.y;
						z = Vector3.zero.z;
					} else {
						x = (position.x - position2.x) / Mathf.Sqrt(local);
						y = (position.y - position2.y) / Mathf.Sqrt(local);
						z = (position.z - position2.z) / Mathf.Sqrt(local);
					}
					var vector32 = Vector3.RotateTowards(vector3, new Vector3(x, y, z), lookWeight * 0.9599311f, 0);
					var transform = headBone;
					var quaternion = Quaternion.FromToRotation(vector3, vector32);
					var rotation = headBone.rotation;
					transform.rotation = new Quaternion(quaternion.y * rotation.z + (quaternion.w * rotation.x + quaternion.x * rotation.w) - quaternion.z * rotation.y, quaternion.z * rotation.x + (quaternion.w * rotation.y + quaternion.y * rotation.w) - quaternion.x * rotation.z, quaternion.x * rotation.y + (quaternion.w * rotation.z + quaternion.z * rotation.w) - quaternion.y * rotation.x, quaternion.w * rotation.w - quaternion.x * rotation.x - quaternion.y * rotation.y - quaternion.z * rotation.z);
					return;
				}
			}
			lookWeight = 0f;
		}

		private static Hold HoldFor(KillStyle style)
		{
			// Rebuilt from native code (token 0x0600077F, RVA 0x2F7AB3C)
			if (style == KillStyle.TinkyTank) return Hold.Ankle;
			return style == KillStyle.PoPincher ? Hold.Neck : Hold.Chest;
		}

		private void Fire(Beat beat, Body body)
		{
			// Rebuilt from native code (token 0x06000780, RVA 0x2F7AB54)
			var push = holdRot * beat.push;
			switch (beat.act) {
				case Act.Grab:
					if (body != null) {
						body.Grab(gripHand != null ? gripHand : transform, HoldFor(style), beat.limb);
					}
					PlaySound(grabSound, 0.9f);
					break;
				case Act.Hit:
					if (body != null) {
						body.Hit(push);
					}
					PlaySound(hitSounds == null || hitSounds.Length == 0 ? null : hitSounds[UnityEngine.Random.Range(0, hitSounds.Length)], UnityEngine.Random.Range(0.9f, 1.1f));
					break;
				case Act.Sever:
					if (body != null) {
						body.Tear(beat.limb, push);
					}
					PlaySound(hitSounds == null || hitSounds.Length == 0 ? null : hitSounds[UnityEngine.Random.Range(0, hitSounds.Length)], UnityEngine.Random.Range(0.8f, 0.95f));
					break;
				case Act.Split:
					if (body != null) {
						body.SplitInHalf(push);
					}
					PlaySound(slamSound, 0.85f);
					PlaySound(killSound, 1f);
					break;
				case Act.HeadRip:
					if (body != null) {
						body.RipHeadOff(push);
					}
					PlaySound(slamSound, 0.8f);
					PlaySound(killSound, 1f);
					break;
				case Act.Release:
					if (body != null) {
						body.Release(push);
					}
					PlaySound(style == KillStyle.PoPincher ? throwSound : slamSound, 1f);
					break;
			}
		}

		private void PlaySound(AudioClip clip, float pitch)
		{
			// Rebuilt from native code (token 0x06000781, RVA 0x2F7B670)
			if (clip == null) return;
			if (sfx != null) {
				sfx.pitch = pitch;
				sfx.PlayOneShot(clip);
			}
		}

		private Pose RespawnPose()
		{
			// Rebuilt from native code (token 0x06000782, RVA 0x2F7C874)
			float z;
			float y;
			float z_2;
			float w;
			float x;
			float x_2;
			float y_2;
			if (respawnPoint == null) {
				z = GrahamVRKill.startPos.z;
				y = GrahamVRKill.startRot.y;
				z_2 = GrahamVRKill.startRot.z;
				w = GrahamVRKill.startRot.w;
				x = GrahamVRKill.startRot.x;
				x_2 = GrahamVRKill.startPos.x;
				y_2 = GrahamVRKill.startPos.y;
			} else {
				var position = respawnPoint.position;
				var rotation = respawnPoint.rotation;
				z = position.z;
				y = rotation.y;
				z_2 = rotation.z;
				w = rotation.w;
				x = rotation.x;
				x_2 = position.x;
				y_2 = position.y;
			}
			UnityEngine.Pose result = default;
			result.position = new Vector3(0f, 0f, 0f);
			result.rotation = new Quaternion(0f, 0f, 0f, 0f);
			result = new UnityEngine.Pose(new Vector3(x_2, y_2, z), new Quaternion(x, y, z_2, w));
			return result;
		}

		private static GrahamVRNetworkPlayer FindPlayer(int actor)
		{
			// Rebuilt from native code (token 0x06000783, RVA 0x2F7C99C)
			var manager = GrahamVRNetworkManager.Manager;
			if (actor == OfflineActor || manager == null) return null;
			foreach (var player in manager.Players) {
				if (player == null) continue;
				if (player.photonView != null && player.photonView.OwnerActorNr == actor) return player;
			}
			return null;
		}

		private static List<Renderer> HideAvatar(GrahamVRNetworkPlayer player)
		{
			// Rebuilt from native code (token 0x06000784, RVA 0x2F7CC2C)
			var list = new List<Renderer>();
			if (!(player == null)) {
				var componentsInChildren = player.GetComponentsInChildren<Renderer>(true);
				for (int local = 0; local < componentsInChildren.Length; local++) {
					var renderer = componentsInChildren[(int)local];
					if (!renderer.forceRenderingOff) {
						renderer.forceRenderingOff = true;
						list.Add(renderer);
					}
				}
			}
			return list;
		}

		private static void ShowAvatar(List<Renderer> hidden)
		{
			// Rebuilt from native code (token 0x06000785, RVA 0x2F79890)
			foreach (var current in hidden) {
				if (current == null) {
					continue;
				}
				current.forceRenderingOff = false;
			}
		}

		public GrahamVRKill()
		{
			// Rebuilt from native code (token 0x06000786, RVA 0x2F7CDD8)
			corpseTime = 12f;
			killDistance = 1.15f;
			chaseSoundSpeed = 3f;
		}

		static GrahamVRKill()
		{
			// Rebuilt from native code (token 0x06000787, RVA 0x2F7CDFC)
			GrahamVRKill.monsters = new Dictionary<string, GrahamVRKill>();
			GrahamVRKill.deadUntil = new Dictionary<int, float>();
			GrahamVRKill.startRot = Quaternion.identity;
			GrahamVRKill.wallHits = new UnityEngine.RaycastHit[16];
			GrahamVRKill.roomHits = new UnityEngine.RaycastHit[16];
			GrahamVRKill.TurnsToTry = new float[] { 0f, 40f, -40f, 80f, -80f, 125f, -125f, 180f };
		}
	}
}
