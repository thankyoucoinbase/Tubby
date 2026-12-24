using System;
using System.Collections;
using System.IO;
using System.Text;
using GrahamVR.BTM;
using UnityEngine;
using UnityEngine.Rendering;

namespace GrahamVR
{
	public class GrahamVRGoreInsideStage : MonoBehaviour
	{
		private readonly StringBuilder log;

		private string dir;

		private Camera cam;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000089, RVA 0x2F51AA0)
			dir = Path.Combine(Path.GetDirectoryName(Application.dataPath), "GoreScreenshots", "insides");
			Directory.CreateDirectory(dir);
			Application.logMessageReceived += OnLog;
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x0600008A, RVA 0x2F51BE4)
			Application.logMessageReceived -= OnLog;
		}

		private void OnLog(string msg, string stack, LogType type)
		{
			// Rebuilt from native code (token 0x0600008B, RVA 0x2F51C88)
			if (type is LogType.Error or LogType.Assert or LogType.Exception)
			{
				log.AppendLine(type + ": " + msg + "\n" + stack);
			}
		}

		private IEnumerator Start()
		{
			// Rebuilt from native code (token 0x0600008C, RVA 0x2F51E38; MoveNext 0x060000B6, RVA 0x2F56218)
			GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
			floor.transform.localScale = Vector3.one * 3f;
			var mat = new Material(Shader.Find("Standard")) { color = new Color(0.3f, 0.3f, 0.31f, 1f) };
			mat.SetFloat("_Glossiness", 0.25f);
			floor.GetComponent<Renderer>().sharedMaterial = mat;
			var sun = new GameObject("Sun").AddComponent<Light>();
			sun.type = LightType.Directional;
			sun.intensity = 1f;
			sun.shadows = LightShadows.Soft;
			sun.transform.rotation = Quaternion.Euler(50f, 150f, 0f);
			RenderSettings.ambientMode = AmbientMode.Flat;
			RenderSettings.ambientLight = new Color(0.4f, 0.4f, 0.44f, 1f);
			cam = new GameObject("Shot Camera").AddComponent<Camera>();
			cam.enabled = false;
			cam.fieldOfView = 50f;
			cam.clearFlags = CameraClearFlags.Color;
			cam.backgroundColor = new Color(0.1f, 0.1f, 0.12f, 1f);
			cam.nearClipPlane = 0.02f;
			cam.useOcclusionCulling = false;
			Vector3 at = Vector3.zero;
			floor.transform.position = at;
			Coroutine[] runs =
			{
				StartCoroutine(Opened(at)),
				StartCoroutine(Slapped(at)),
				StartCoroutine(Limbs(at)),
				StartCoroutine(Gone(at))
			};
			foreach (Coroutine run in runs)
			{
				yield return run;
			}
			int renderers = 0;
			int triangles = 0;
			foreach (MeshFilter mf in FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
			{
				if (!mf.sharedMesh || !mf.GetComponent<MeshRenderer>() || !mf.GetComponent<MeshRenderer>().enabled || mf.transform.root == floor.transform)
				{
					continue;
				}
				renderers++;
				for (int s = 0; s < mf.sharedMesh.subMeshCount; s++)
				{
					triangles += (int)(mf.sharedMesh.GetIndexCount(s) / 3);
				}
			}
			File.WriteAllText(Path.Combine(dir, "stats.txt"), "mesh renderers " + renderers + ", triangles (LOD0, all levels counted) " + triangles);
			yield return Finish();
		}

		private IEnumerator Opened(Vector3 at)
		{
			// Rebuilt from native code (token 0x0600008D, RVA 0x2F51ECC; MoveNext 0x060000AA, RVA 0x2F545B8)
			var gb = GrahamVRBtmGoreBody.SpawnDummy(-1001, at + new Vector3(0f, 0.25f, 0f), Quaternion.identity, 1f, new Color(0.55f, 0.25f, 0.8f, 1f));
			if (!gb)
			{
				log.AppendLine("no dummy");
				yield break;
			}
			yield return new WaitForSeconds(0.8f);
			var rag = gb.Rag;
			Vector3 centre = rag.chest.position;
			Vector3 right = rag.chest.transform.TransformDirection(rag.chestRight).normalized;
			Vector3 front = rag.chest.transform.TransformDirection(rag.chestFront).normalized;
			Vector3 up = Vector3.Cross(front, right).normalized;
			if (up.y < 0f)
			{
				up = -up;
			}
			Shot("0_whole", centre, front * 1.1f + up * 0.2f);
			Transform hl = new GameObject("Stage Hand L").transform;
			Transform hr = new GameObject("Stage Hand R").transform;
			hl.position = centre + right * -0.14f;
			hr.position = centre + right * 0.14f;
			gb.Split(-77, hl, hr);
			Vector3 l0 = hl.position;
			Vector3 r0 = hr.position;
			bool shot1 = false;
			for (float t = 0f; t < 1.4f; t += Time.deltaTime)
			{
				float k = Mathf.SmoothStep(0f, 1f, t / 1.4f);
				hl.position = l0 - right * (k * 0.2f) + up * (k * 0.03f);
				hr.position = r0 + right * (k * 0.2f) + up * (k * 0.03f);
				if (k > 0.45f && !shot1)
				{
					shot1 = true;
					Shot("1_opening", centre, front * 0.75f + up * 0.12f);
				}
				yield return null;
			}
			yield return new WaitForSeconds(0.3f);
			Shot("2_open_front", centre, front * 0.8f + up * 0.15f);
			Shot("3_open_close", centre + up * -0.02f, up * 0.1f + front * 0.45f);
			Shot("4_into_left", centre - right * 0.3f, right * 0.55f + front * 0.3f + up * 0.12f);
			Shot("5_into_right", centre + right * 0.3f, front * 0.3f - right * 0.55f + up * 0.12f);
			Shot("6_above", centre, front * 0.35f + up * 0.75f);
			yield return new WaitForSeconds(2.5f);
			Shot("7_later", centre, front * 0.8f + up * 0.15f);
			gb.ReleaseFist(-77, true, Vector3.zero, true);
			gb.ReleaseFist(-77, false, Vector3.zero, true);
			yield return new WaitForSeconds(3f);
			Vector3 sum = Vector3.zero;
			int n = 0;
			foreach (Rigidbody rb in FindObjectsByType<Rigidbody>(FindObjectsSortMode.None))
			{
				if (rb.name.StartsWith("Torso"))
				{
					sum += rb.worldCenterOfMass;
					n++;
				}
			}
			Shot("8_floor", n > 0 ? sum / n : sum, new Vector3(0.5f, 0.9f, 0.9f));
			int seam = 0;
			foreach (Rigidbody rb in FindObjectsByType<Rigidbody>(FindObjectsSortMode.None))
			{
				if ((rb.name == "thigh.L" || rb.name == "thigh.R") && rb.transform.IsChildOf(gb.transform))
				{
					Shot("8_hip_seam" + seam, rb.position, new Vector3(0.35f, 0.4f, 0.45f));
					seam++;
				}
			}
		}

		private IEnumerator Slapped(Vector3 at)
		{
			// Rebuilt from native code (token 0x0600008E, RVA 0x2F51F84; MoveNext 0x060000B0, RVA 0x2F556B0)
			var gb = GrahamVRBtmGoreBody.SpawnDummy(-1003, at + new Vector3(6f, 0.25f, 0f), Quaternion.identity, 1f, new Color(0.9f, 0.75f, 0.2f, 1f));
			yield return new WaitForSeconds(0.5f);
			if (!gb)
			{
				yield break;
			}
			Vector3 f = gb.Rag.chest.transform.TransformDirection(gb.Rag.chestFront).normalized;
			Vector3 r = Vector3.Cross(Vector3.up, f);
			Vector3 c = gb.Rag.chest.position;
			Vector3 h = gb.Rag.head.root.worldCenterOfMass;
			GrahamVRBtmBruises.SlapBody(gb.transform, gb.Rag.head.root.transform, Surface(gb.Rag.head.root, h + f * 0.5f + r * 0.3f), -r, 1f);
			GrahamVRBtmBruises.SlapBody(gb.transform, gb.Rag.chest.transform, Surface(gb.Rag.chest, c + f * 0.5f - r * 0.15f), r, 0.7f);
			yield return null;
			yield return null;
			Shot("16_slap_now", c + Vector3.up * 0.1f, f * 1.2f + r * 0.2f);
			GrahamVRBtmBruises.SlapBody(gb.transform, gb.Rag.armR.root.transform, Surface(gb.Rag.armR.root, gb.Rag.armR.root.worldCenterOfMass + f * 0.4f), r, 1f);
			GrahamVRBtmBruises.SlapBody(gb.transform, gb.Rag.pelvis.transform, Surface(gb.Rag.pelvis, gb.Rag.pelvis.worldCenterOfMass + f * 0.5f + r * 0.2f), r, 0.4f);
			yield return new WaitForSeconds(4f);
			Shot("17_slap_later", c + Vector3.up * 0.1f, f * 1.2f + r * 0.2f);
			Shot("18_slap_face", h, f * 0.5f + r * 0.25f);
			gb.Die(Vector3.zero);
			yield return new WaitForSeconds(1.5f);
			Shot("19_slap_corpse", gb.Rag.chest.position, new Vector3(0.4f, 1.1f, 0.6f));
		}

		private IEnumerator Limbs(Vector3 at)
		{
			// Rebuilt from native code (token 0x0600008F, RVA 0x2F5203C; MoveNext 0x060000A4, RVA 0x2F53164)
			var gb = GrahamVRBtmGoreBody.SpawnDummy(-1002, at + new Vector3(-3f, 0.25f, 0f), Quaternion.identity, 1f, new Color(0.9f, 0.85f, 0.7f, 1f));
			yield return new WaitForSeconds(0.5f);
			if (gb)
			{
				Rigidbody headRb = gb.Rag.head.root;
				Vector3 np = gb.Rag.head.stump.position;
				Vector3 nf = gb.Rag.chest.transform.TransformDirection(gb.Rag.chestFront).normalized;
				gb.Rip(4);
				if (headRb)
				{
					headRb.AddForce(Vector3.up * 3f + nf * -2.5f, ForceMode.VelocityChange);
				}
				yield return new WaitForSeconds(1.6f);
				Shot("10_neck_above", np, nf * 0.3f + Vector3.up * 0.42f);
				Shot("11_neck_side", np, nf * 0.5f + Vector3.up * 0.16f + Vector3.right * 0.2f);
				Transform armSt = gb.Rag.armL.stump;
				Rigidbody armRb = gb.Rag.armL.root;
				Transform legSt = gb.Rag.legR.stump;
				Rigidbody legRb = gb.Rag.legR.root;
				gb.Rip(0);
				gb.Rip(3);
				yield return new WaitForSeconds(1.8f);
				if (armSt)
				{
					Shot("13_shoulder", armSt.position, armSt.forward * 0.42f + Vector3.up * 0.12f + nf * 0.12f);
				}
				if (legSt)
				{
					Shot("14_hip", legSt.position, legSt.forward * 0.4f + nf * 0.3f);
				}
				if (armRb && gb.Rag.armL.end)
				{
					Shot("15_arm_end", gb.Rag.armL.end.position, gb.Rag.armL.end.forward * 0.35f + Vector3.up * 0.15f);
				}
				if (legRb && gb.Rag.legR.end)
				{
					Shot("15_leg_end", gb.Rag.legR.end.position, Above(gb.Rag.legR.end.forward));
				}
				if (headRb && gb.Rag.head.end)
				{
					Shot("12_head_underside", gb.Rag.head.end.position, Above(gb.Rag.head.end.forward));
				}
			}
			GameObject by = Instantiate(Resources.Load<GameObject>("Gore/GoreTubby"), at + new Vector3(3f, 0.3f, 0f), Quaternion.identity);
			foreach (Rigidbody rb in by.GetComponentsInChildren<Rigidbody>())
			{
				rb.isKinematic = true;
			}
			yield return null;
			var rag = by.GetComponent<GrahamVRGoreRagdoll>();
			Vector3 bc = rag.chest.position;
			Vector3 bf = rag.chest.transform.TransformDirection(rag.chestFront).normalized;
			Vector3 handL = rag.armL.end ? rag.armL.end.position : bc;
			Vector3 handR = rag.armR.end ? rag.armR.end.position : bc;
			foreach (Transform t in by.GetComponentsInChildren<Transform>())
			{
				if (t.name == "hand.L")
				{
					handL = t.position;
				}
				if (t.name == "hand.R")
				{
					handR = t.position;
				}
			}
			GrahamVRBtmBloodSplash.StageCover(by.transform, handL, handR, bc + (bf + Vector3.right * 0.6f).normalized * 0.16f, 0.7f, 0.5f);
			yield return null;
			Shot("9_blood_on_player", bc, bf * 1.5f + Vector3.up * 0.1f);
		}

		private IEnumerator Gone(Vector3 at)
		{
			// Rebuilt from native code (token 0x06000090, RVA 0x2F520F4; MoveNext 0x0600009E, RVA 0x2F52AF0)
			var gb = GrahamVRBtmGoreBody.SpawnDummy(-1004, at + new Vector3(-7f, 0.25f, 0f), Quaternion.identity, 1f, new Color(1f, 1f, 1f, 1f));
			yield return new WaitForSeconds(0.3f);
			if (!gb)
			{
				yield break;
			}
			gb.Split(-78, null, null);
			GameObject body = gb.gameObject;
			Transform bits = gb.Rag.DebrisRoot;
			GrahamVRBtmCorpseSink.Sink(body, 15f);
			float t0 = Time.time;
			float gone = -1f;
			bool early = false;
			while (Time.time - t0 < 20f && gone < 0f)
			{
				if (!body && !bits)
				{
					gone = Time.time - t0;
				}
				else if (!body && Time.time - t0 < 14.5f)
				{
					early = true;
				}
				yield return null;
			}
			int left = 0;
			foreach (GrahamVRGoreBlood blood in FindObjectsByType<GrahamVRGoreBlood>(FindObjectsSortMode.None))
			{
				if (Mathf.Abs(blood.transform.position.x - at.x + 7f) < 4f)
				{
					left++;
				}
			}
			File.WriteAllText(Path.Combine(dir, "corpse.txt"), "gone after " + gone.ToString("F1") + " s, early " + early + ", blood sheets left there " + left);
		}

		private static Vector3 Above(Vector3 f)
		{
			// Rebuilt from native code (token 0x06000091, RVA 0x2F521AC)
			return new Vector3(f.x, Mathf.Max(f.y, 0.45f), f.z).normalized * 0.45f;
		}

		private static Vector3 Surface(Rigidbody rb, Vector3 from)
		{
			// Rebuilt from native code (token 0x06000092, RVA 0x2F52294)
			Vector3 best = rb.position;
			float bestDist = float.MaxValue;
			foreach (Collider c in rb.GetComponents<Collider>())
			{
				Vector3 p = c.ClosestPoint(from);
				float d = Vector3.Distance(p, from);
				if (d < bestDist)
				{
					bestDist = d;
					best = p;
				}
			}
			return best;
		}

		private void Shot(string name, Vector3 target, Vector3 offset)
		{
			// Rebuilt from native code (token 0x06000093, RVA 0x2F52444)
			try
			{
				cam.transform.position = target + offset;
				cam.transform.LookAt(target);
				var rt = RenderTexture.GetTemporary(1400, 1000, 24, RenderTextureFormat.ARGB32);
				rt.antiAliasing = 4;
				cam.targetTexture = rt;
				cam.Render();
				RenderTexture.active = rt;
				var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
				tex.ReadPixels(new Rect(0f, 0f, rt.width, rt.height), 0, 0);
				tex.Apply();
				File.WriteAllBytes(Path.Combine(dir, name + ".jpg"), tex.EncodeToJPG(88));
				RenderTexture.active = null;
				cam.targetTexture = null;
				RenderTexture.ReleaseTemporary(rt);
				Destroy(tex);
			}
			catch (Exception e)
			{
				log.AppendLine("shot " + name + ": " + e);
			}
		}

		private IEnumerator Finish()
		{
			// Rebuilt from native code (token 0x06000094, RVA 0x2F52878; MoveNext 0x06000098, RVA 0x2F5297C)
			yield return null;
			File.WriteAllText(Path.Combine(dir, "log.txt"), log.Length > 0 ? log.ToString() : "no errors");
		}

		public GrahamVRGoreInsideStage()
		{
			// Rebuilt from native code (token 0x06000095, RVA 0x2F5290C)
			log = new StringBuilder();
		}
	}
}
