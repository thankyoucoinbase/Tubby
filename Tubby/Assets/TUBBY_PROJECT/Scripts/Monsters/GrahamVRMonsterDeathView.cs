using System.Collections;
using UnityEngine;

namespace GrahamVR.Bots
{
	[DefaultExecutionOrder(10000)]
	public class GrahamVRMonsterDeathView : MonoBehaviour
	{
		private const float FadeInTime = 1.6f;

		private static readonly int ColorId;

		private static GrahamVRMonsterDeathView active;

		private Transform follow;

		private Transform view;

		private Transform offset;

		private Vector3 offsetLocalPos;

		private Material fadeMaterial;

		private GameObject fadeSphere;

		private Rigidbody[] frozen;

		private bool[] wasKinematic;

		private GrahamVRContinuousMovementPhysics movement;

		private GrahamVRFollowXPosition[] followers;

		private Vector3[] followerLocal;

		public static bool Running
		{
			get
			{
				// Rebuilt from native code (token 0x060007C4, RVA 0x2F835B8)
				return GrahamVRMonsterDeathView.active != null;
			}
		}

public static void Begin(Transform head, float sceneTime, float fadeOut, float black, Pose respawn)
		{
			// Rebuilt from native code (token 0x060007C5, RVA 0x2F82230)
			if (active != null) return;
			if (GrahamVR.Company.GrahamVRLocalPlayer.Head == null) return;
			if (GrahamVR.Company.GrahamVRLocalPlayer.Head.parent == null) return;
			GrahamVRSeat.ReleaseLocal(false);
			active = new GameObject("MonsterDeathView").AddComponent<GrahamVRMonsterDeathView>();
			active.StartCoroutine(active.Run(head, sceneTime, fadeOut, black, respawn));
		}

		private IEnumerator Run(Transform head, float sceneTime, float fadeOut, float black, Pose respawn)
		{
			// Rebuilt from native code (token 0x060007C6, RVA 0x2F83644)
			follow = head;
			view = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			offset = view.parent;
			offsetLocalPos = offset.localPosition;
			RememberFollowers();
			BuildFade();
			FreezeRig();
			yield return Fade(1f, 0f, 0.25f);
			yield return new WaitForSeconds(Mathf.Max(sceneTime - 0.25f, 0f));
			yield return Fade(0f, 1f, fadeOut);
			follow = null;
			offset.localPosition = offsetLocalPos;
			RestoreFollowers();
			Land(respawn);
			yield return null;
			yield return null;
			UnfreezeRig();
			GrahamVR.Company.GrahamVRLocalPlayer.SetVelocity(Vector3.zero);
			yield return new WaitForSeconds(black);
			yield return Fade(1f, 0f, FadeInTime);
			if (fadeSphere != null) {
				Destroy(fadeSphere);
			}
			if (fadeMaterial != null) {
				Destroy(fadeMaterial);
			}
			Destroy(gameObject);
		}

		private void RememberFollowers()
		{
			// Rebuilt from native code (token 0x060007C7, RVA 0x2F83734)
			var root = GrahamVR.Company.GrahamVRLocalPlayer.Root;
			followers = root == null ? new GrahamVRFollowXPosition[0] : root.GetComponentsInChildren<GrahamVRFollowXPosition>(true);
			followerLocal = new Vector3[followers.Length];
			for (int i = 0; i < followers.Length; i++) {
				followerLocal[i] = followers[i].transform.localPosition;
			}
		}

		private void RestoreFollowers()
		{
			// Rebuilt from native code (token 0x060007C8, RVA 0x2F838CC)
			if (followers == null) return;
			for (int i = 0; i < followers.Length; i++) {
				if (followers[i] != null) {
					followers[i].transform.localPosition = followerLocal[i];
				}
			}
		}

		private static void Land(Pose respawn)
		{
			// Rebuilt from native code (token 0x060007C9, RVA 0x2F839D4)
			GrahamVR.Company.GrahamVRLocalPlayer.TeleportTo(respawn.position, respawn.rotation);
			var head = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			var body = GrahamVR.Company.GrahamVRLocalPlayer.Body;
			if (head == null) return;
			if (body == null) return;
			var position = head.position;
			var position2 = body.position;
			if (!((position.x - position2.x) * (position.x - position2.x) + (position.z - position2.z) * (position.z - position2.z) > 1e-04f)) return;
			GrahamVR.Company.GrahamVRLocalPlayer.TeleportTo(new Vector3(respawn.position.x - (position.x - position2.x), respawn.position.y, respawn.position.z - (position.z - position2.z)), respawn.rotation);
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x060007CA, RVA 0x2F83B20)
			if (follow == null) return;
			if (view == null) return;
			if (offset == null) return;
			var position = offset.position;
			var position2 = follow.position;
			var position3 = view.position;
			offset.position = new Vector3(position.x + (position2.x - position3.x), position.y + (position2.y - position3.y), position.z + (position2.z - position3.z));
		}

		private void FreezeRig()
		{
			// Rebuilt from native code (token 0x060007CB, RVA 0x2F83C78)
			movement = GrahamVR.Company.GrahamVRLocalPlayer.Movement;
			if (movement != null) {
				movement.enabled = false;
			}
			frozen = GrahamVR.Company.GrahamVRLocalPlayer.Bodies;
			wasKinematic = new bool[frozen.Length];
			for (int local = 0; local < (int)frozen.Length; local++) {
				if (frozen[local] != null) {
					wasKinematic[local] = frozen[local].isKinematic;
					frozen[local].isKinematic = true;
				}
			}
		}

		private void UnfreezeRig()
		{
			// Rebuilt from native code (token 0x060007CC, RVA 0x2F83E40)
			if (frozen != null) {
				for (int local = 0; local < (int)frozen.Length; local++) {
					if (frozen[local] != null) {
						frozen[local].isKinematic = wasKinematic[local];
					}
				}
			}
			if (movement == null) return;
			movement.enabled = true;
		}

		private void BuildFade()
		{
			// Rebuilt from native code (token 0x060007CD, RVA 0x2F83F74)
			fadeSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			fadeSphere.name = "ScreenFade";
			UnityEngine.Object.Destroy(fadeSphere.GetComponent<Collider>());
			fadeSphere.transform.SetParent(view, false);
			fadeSphere.transform.localPosition = Vector3.zero;
			fadeSphere.transform.localScale = new Vector3(Vector3.one.x * 0.6f, Vector3.one.y * 0.6f, Vector3.one.z * 0.6f);
			var material2 = UnityEngine.Resources.Load<Material>("GrahamScreenFade");
			Material material;
			if (material2 == null) {
				material = new Material(Shader.Find("Unlit/Color"));
			} else {
				material = new Material(material2);
			}
			fadeMaterial = material;
			fadeSphere.GetComponent<Renderer>().sharedMaterial = fadeMaterial;
			SetFade(1f);
		}

		private void SetFade(float alpha)
		{
			// Rebuilt from native code (token 0x060007CE, RVA 0x2F84254)
			if (fadeMaterial == null) return;
			fadeMaterial.SetColor(GrahamVRMonsterDeathView.ColorId, new Color(0, 0, 0, alpha));
		}

		private IEnumerator Fade(float from, float to, float time)
		{
			// Rebuilt from native code (token 0x060007CF, RVA 0x2F8432C)
			for (float t = 0f; t < time; t += Time.deltaTime) {
				SetFade(Mathf.Lerp(from, to, t / time));
				yield return null;
			}
			SetFade(to);
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060007D0, RVA 0x2F843E4)
			if (GrahamVRMonsterDeathView.active == this) {
				GrahamVRMonsterDeathView.active = null;
			}
			GrahamVRMonsterAura.SetKilling(false);
		}

		static GrahamVRMonsterDeathView()
		{
			// Rebuilt from native code (token 0x060007D2, RVA 0x2F844D8)
			GrahamVRMonsterDeathView.ColorId = Shader.PropertyToID("_Color");
		}
	}
}
