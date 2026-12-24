using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRSandboxTear : MonoBehaviour
	{
		private static readonly string[] Roots;

		private static readonly List<GameObject> pieces;

		private const int MaxPieces = 8;

		private const float PieceLife = 25f;

		private static GameObject prefab;

		private readonly List<Transform> gone;

		private readonly List<GameObject> wounds;

		public static Rigidbody Off(GameObject owner, Transform figure, int part, Color colour, Vector3 fling)
		{
			// Rebuilt from native code (token 0x06000521, RVA 0x316C1E0)
			if ((ulong)part > (ulong)(3)) {
				return null;
			}
			if (figure == null) {
				return null;
			}
			if (GrahamVRSandboxTear.prefab == null) {
				GrahamVRSandboxTear.prefab = UnityEngine.Resources.Load<GameObject>("Gore/GoreTubby");
			}
			var transform = GrahamVRSandboxTear.Find(figure, GrahamVRSandboxTear.Roots[(uint)part]);
			if (GrahamVRSandboxTear.prefab == null) {
				return null;
			}
			GrahamVRSandboxTear grahamVRSandboxTear;
			if (transform != null) {
				var grahamVRSandboxTear2 = owner.GetComponent<GrahamVRSandboxTear>();
				if (grahamVRSandboxTear2 != null) {
					grahamVRSandboxTear = grahamVRSandboxTear2;
					return grahamVRSandboxTear.Take(figure, transform, part, colour, fling);
				}
				grahamVRSandboxTear = owner.AddComponent<GrahamVRSandboxTear>();
				return grahamVRSandboxTear.Take(figure, transform, part, colour, fling);
			}
			return null;
		}

		private static Transform Find(Transform root, string name)
		{
			// Rebuilt from native code (token 0x06000522, RVA 0x316C4C4)
			Transform transform;
			foreach (var transform2 in root.GetComponentsInChildren<Transform>(true)) {
				if (transform2.name == name) {
					transform = transform2;
					return transform;
				}
			}
			transform = null;
			return transform;
		}

		private Rigidbody Take(Transform figure, Transform bone, int part, Color colour, Vector3 fling)
		{
			// Rebuilt from native code (token 0x06000523, RVA 0x316C58C)
			Rigidbody root = default;
			Transform parent = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			int num = default;
			int num2 = default;
			int num3 = default;
			Transform transform = default;
			Transform transform2 = default;
			var spawned = Instantiate(GrahamVRSandboxTear.prefab, figure.position, figure.rotation);
			spawned.name = "Sandbox Torn " + GrahamVRSandboxTear.Roots[(int)part];
			var localScale = GrahamVRSandboxTear.prefab.transform.localScale;
			var lossyScale = figure.lossyScale;
			spawned.transform.localScale = new Vector3(localScale.x * lossyScale.y, localScale.y * lossyScale.y, localScale.z * lossyScale.y);
			var grahamVRGoreRagdoll = spawned.GetComponent<GrahamVRGoreRagdoll>();
			if (!(grahamVRGoreRagdoll == null)) {
				if (GrahamVRGoreFX.A == null) {
					GrahamVRGoreFX.A = grahamVRGoreRagdoll.assets;
				}
				grahamVRGoreRagdoll.randomColour = false;
				var limbArray = new GrahamVRGoreRagdoll.Limb[4];
				if (grahamVRGoreRagdoll.armL != null && grahamVRGoreRagdoll.armL == null) {
					throw new System.ArrayTypeMismatchException();
				}
				limbArray[0] = grahamVRGoreRagdoll.armL;
				if (grahamVRGoreRagdoll.armR != null && grahamVRGoreRagdoll.armR == null) {
					throw new System.ArrayTypeMismatchException();
				}
				limbArray[1] = grahamVRGoreRagdoll.armR;
				if (grahamVRGoreRagdoll.legL != null && grahamVRGoreRagdoll.legL == null) {
					throw new System.ArrayTypeMismatchException();
				}
				limbArray[2] = grahamVRGoreRagdoll.legL;
				if (grahamVRGoreRagdoll.legR != null && grahamVRGoreRagdoll.legR == null) {
					throw new System.ArrayTypeMismatchException();
				}
				limbArray[3] = grahamVRGoreRagdoll.legR;
				var limb = limbArray[(int)part];
				if (!(limb == null || limb.root == null)) {
					var componentsInChildren = spawned.GetComponentsInChildren<Rigidbody>(true);
					for (int local2 = 0; local2 < componentsInChildren.Length; local2++) {
						componentsInChildren[local2].isKinematic = true;
					}
					var dictionary = new Dictionary<string, Transform>();
					var componentsInChildren2 = figure.GetComponentsInChildren<Transform>(true);
					for (int local3 = 0; local3 < componentsInChildren2.Length; local3++) {
						var transform3 = componentsInChildren2[(int)local3];
						if (!dictionary.ContainsKey(transform3.name)) {
							dictionary[transform3.name] = transform3;
						}
					}
					var componentsInChildren3 = spawned.GetComponentsInChildren<Transform>(true);
					if (!(componentsInChildren3.Length < 1)) {
						var local4 = 0;
						var num4 = componentsInChildren3.Length & 0xFFFFFFFF;
						while (true) {
							var transform4 = componentsInChildren3[local4];
							if (!(transform4 == spawned.transform || !dictionary.TryGetValue(transform4.name, out transform2))) {
								if (transform4.name != "Bone") {
									transform4.localRotation = transform2.localRotation;
								} else {
									transform4.SetPositionAndRotation(transform2.position, transform2.rotation);
								}
							}
							if (local4 + 1 < (int)componentsInChildren3.Length) {
								local4 = local4 + 1; num4 = componentsInChildren3.Length;
								continue;
							}
							break;
						}
					}
					var transform5 = spawned.transform;
					var position = transform5.position;
					var position2 = bone.position;
					var position3 = limb.root.transform.position;
					transform5.position = new Vector3(position.x + (position2.x - position3.x), position.y + (position2.y - position3.y), position.z + (position2.z - position3.z));
					grahamVRGoreRagdoll.Paint(colour);
					Physics.SyncTransforms();
					if (limb.stump == null) {
						parent = null;
					} else {
						parent = limb.stump.parent;
					}
					grahamVRGoreRagdoll.Sever(limb, false);
					var componentsInChildren4 = spawned.GetComponentsInChildren<SkinnedMeshRenderer>(true);
					if (componentsInChildren4.Length < 1) {
						grahamVRGoreRagdoll.enabled = false;
					} else {
						var local5 = 0;
						do {
							componentsInChildren4[local5].updateWhenOffscreen = true;
							local5++;
						} while (local5 < componentsInChildren4.Length);
						grahamVRGoreRagdoll.enabled = false;
					}
					transform = default;
					if (parent != null) {
						transform = GrahamVRSandboxTear.Find(figure, parent.name);
					}
					if (transform == null) {
						transform = bone.parent;
					}
					if (limb.stump != null) {
						limb.stump.SetParent(transform, true);
						wounds.Add(limb.stump.gameObject);
					}
					var stumpCaps = limb.stumpCaps;
					if (!(stumpCaps.Length < 1)) {
						var local6 = 0;
						var num5 = stumpCaps.Length & 0xFFFFFFFF;
						while (true) {
							var gameObject = stumpCaps[local6];
							if (gameObject == null) {
								skinnedMeshRenderer = null;
							} else {
								skinnedMeshRenderer = gameObject.GetComponent<SkinnedMeshRenderer>();
							}
							if (skinnedMeshRenderer == null) {
								num = local6;
							} else {
								var mesh = new UnityEngine.Mesh();
								skinnedMeshRenderer.BakeMesh(mesh, true);
								var gameObject2 = new GameObject(gameObject.name);
								gameObject2.transform.SetPositionAndRotation(skinnedMeshRenderer.transform.position, skinnedMeshRenderer.transform.rotation);
								gameObject2.transform.localScale = skinnedMeshRenderer.transform.lossyScale;
								gameObject2.AddComponent<MeshFilter>().sharedMesh = mesh;
								var meshRenderer = gameObject2.AddComponent<MeshRenderer>();
								meshRenderer.sharedMaterials = skinnedMeshRenderer.sharedMaterials;
								var sharedMaterials = skinnedMeshRenderer.sharedMaterials;
								var local7 = 0;
								var local8 = local6;
								while (local7 < sharedMaterials.Length) {
									var materialPropertyBlock = new MaterialPropertyBlock();
									skinnedMeshRenderer.GetPropertyBlock(materialPropertyBlock, local7);
									if (!materialPropertyBlock.isEmpty) {
										meshRenderer.SetPropertyBlock(materialPropertyBlock, local7);
									}
									sharedMaterials = skinnedMeshRenderer.sharedMaterials;
									local7 = local7 + 1;
								}
								gameObject2.transform.SetParent(transform, true);
								gameObject2.AddComponent<GrahamGoreOwnedMesh>().mesh = mesh;
								wounds.Add(gameObject2);
								num = local8;
							}
							if (num + 1 < (int)stumpCaps.Length) {
								local6 = num + 1; num5 = stumpCaps.Length;
								continue;
							}
							break;
						}
					}
					var text = "Gore_" + limb.name;
					var hashSet = new HashSet<GameObject>(limb.endCaps);
					var componentsInChildren5 = spawned.GetComponentsInChildren<Renderer>(true);
					for (int local9 = 0; local9 < componentsInChildren5.Length; local9++) {
						var renderer = componentsInChildren5[(int)local9];
						if (!(renderer.name.StartsWith(text) || hashSet.Contains(renderer.gameObject) || !(renderer.transform.parent == null || !(!(renderer.transform.parent.name != "Gore Stump Insides"))))) {
							renderer.enabled = false;
						}
					}
					var hashSet2 = new HashSet<Rigidbody>(limb.root.GetComponentsInChildren<Rigidbody>(true));
					if (!(componentsInChildren.Length < 1)) {
						var local10 = 0;
						var num6 = componentsInChildren.Length & 0xFFFFFFFF;
						while (true) {
							var rigidbody = componentsInChildren[local10];
							if (hashSet2.Contains(rigidbody)) {
								num2 = local10;
							} else {
								rigidbody.detectCollisions = false;
								var components = rigidbody.GetComponents<Collider>();
								if (components.Length < 1) {
									num2 = local10;
								} else {
									var local11 = local10;
									var local12 = 0;
									do {
										components[local12].enabled = false;
										local12++;
									} while (local12 < components.Length);
									num2 = local11;
								}
							}
							if (num2 + 1 < (int)componentsInChildren.Length) {
								local10 = num2 + 1; num6 = componentsInChildren.Length;
								continue;
							}
							break;
						}
					}
					if (grahamVRGoreRagdoll.pelvis != null) {
						spawned.AddComponent<GrahamVR.BTM.BtmPieceGlue>().Init(grahamVRGoreRagdoll.pelvis.transform, limb.root.transform);
					}
					var componentsInChildren6 = GetComponentsInChildren<Collider>();
					foreach (var current in hashSet2) {
						current.isKinematic = false;
						current.interpolation = RigidbodyInterpolation.Interpolate;
						var components2 = current.GetComponents<Collider>();
						if (components2.Length < 1) {
							current.linearVelocity = fling;
							continue;
						}
						var local13 = 0;
						var num7 = components2.Length & 0xFFFFFFFF;
						while (true) {
							if (componentsInChildren6.Length < 1) {
								num3 = local13;
							} else {
								var collider = components2[local13];
								var local14 = local13;
								var local15 = 0;
								var num8 = componentsInChildren6.Length & 0xFFFFFFFF;
								while (true) {
									if (!(!collider.enabled || !componentsInChildren6[local15].enabled)) {
										Physics.IgnoreCollision(collider, componentsInChildren6[local15], true);
									}
									if (local15 + 1 < (int)componentsInChildren6.Length) {
										local15 = local15 + 1; num8 = componentsInChildren6.Length;
										continue;
									}
									break;
								}
								num3 = local14;
							}
							if (num3 + 1 < (int)components2.Length) {
								local13 = num3 + 1; num7 = components2.Length;
								continue;
							}
							break;
						}
						current.linearVelocity = fling;
					}
					var insideUnitSphere = UnityEngine.Random.insideUnitSphere;
					limb.root.angularVelocity = new Vector3(insideUnitSphere.x * 7f, insideUnitSphere.y * 7f, insideUnitSphere.z * 7f);
					gone.Add(bone);
					var pieces2 = GrahamVRSandboxTear.pieces;
					pieces2.RemoveAll(p => (p == null));
					GrahamVRSandboxTear.pieces.Add(spawned);
					while (true) {
						if (GrahamVRSandboxTear.pieces.Count > 8) {
							Object.Destroy(GrahamVRSandboxTear.pieces[0]);
							GrahamVRSandboxTear.pieces.RemoveAt(0);
							continue;
						}
						break;
					}
					Object.Destroy(spawned, 25f);
					root = limb.root;
					return root;
				}
			}
			Object.Destroy(spawned);
			root = null;
			return root;
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000524, RVA 0x316DDD8)
			foreach (var current in gone) {
				if (current == null) {
					continue;
				}
				current.localScale = new Vector3(Vector3.one.x * 1e-04f, Vector3.one.y * 1e-04f, Vector3.one.z * 1e-04f);
			}
		}

		public void Clear()
		{
			// Rebuilt from native code (token 0x06000525, RVA 0x316DFBC)
			foreach (var current in wounds) {
				if (current == null) {
					continue;
				}
				Object.Destroy(current);
			}
			var count = wounds.Count;
			wounds.Clear();
			if (count < 1) return;
		}

		public static void ClearPieces()
		{
			// Rebuilt from native code (token 0x06000526, RVA 0x316E174)
			foreach (var current in GrahamVRSandboxTear.pieces) {
				if (current == null) {
					continue;
				}
				Object.Destroy(current);
			}
			var count = GrahamVRSandboxTear.pieces.Count;
			GrahamVRSandboxTear.pieces.Clear();
			if (count < 1) return;
		}

		public GrahamVRSandboxTear()
		{
			// Rebuilt from native code (token 0x06000527, RVA 0x316E36C)
			gone = new List<Transform>();
			wounds = new List<GameObject>();
		}

		static GrahamVRSandboxTear()
		{
			// Rebuilt from native code (token 0x06000528, RVA 0x316E448)
			GrahamVRSandboxTear.Roots = new string[] { "uparm.L", "uparm.R", "thigh.L", "thigh.R" };
			GrahamVRSandboxTear.pieces = new List<GameObject>();
		}
	}
}
