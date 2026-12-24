using UnityEngine;

namespace GrahamVR.BTM
{
	[RequireComponent(typeof(BoxCollider))]
	public class GrahamVRBtmEscapeZone : MonoBehaviour
	{
		public string mapId;

		public GameObject openVisual;

		public AudioClip openSound;

		[Range(0f, 1f)]
		public float volume;

		private float nextCheck;

		private float nextRequest;

		private AudioSource src;

		public bool IsOpen { get; private set; }

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000D1C, RVA 0x2FFA198)
			GetComponent<BoxCollider>().isTrigger = true;
			src = this.gameObject.AddComponent<AudioSource>();
			src.playOnAwake = false;
			src.spatialBlend = 0.6f;
			src.minDistance = 3f;
			src.maxDistance = 60f;
			if (openVisual == null) return;
			openVisual.SetActive(false);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000D1D, RVA 0x2FFA2E8)
			if (Time.unscaledTime < nextCheck) return;
			nextCheck = Time.unscaledTime + 0.25f;
			var flag = GrahamVRBtmGenerator.AllDone(mapId);
			if (flag == IsOpen) return;
			IsOpen = flag;
			if (openVisual != null) {
				openVisual.SetActive(flag);
			}
			if (!flag) return;
			if (openSound == null) return;
			src.PlayOneShot(openSound, volume);
		}

		private void OnTriggerStay(Collider other)
		{
			// Rebuilt from native code (token 0x06000D1E, RVA 0x2FFA62C)
			if (!IsOpen) return;
			if (Time.unscaledTime < nextRequest) return;
			if (!(bool)GrahamVR.Company.GrahamVRLocalPlayer.Body) return;
			if (!(bool)GrahamVR.Company.GrahamVRLocalPlayer.Root) return;
			if (!other.transform.IsChildOf(GrahamVR.Company.GrahamVRLocalPlayer.Root.root)) return;
			var instance = GrahamVRBtmRoundManager.Instance;
			if (instance == null) return;
			if (!instance.round.active) return;
			if (!instance.LocalIsSurvivor) return;
			if (instance.round.map == mapId) {
				nextRequest = Time.unscaledTime + 1f;
				instance.RequestEscape();
				GrahamVR.Quests.GrahamVRQuests.Report("escape");
			}
		}

		private void OnDrawGizmos()
		{
			// Rebuilt from native code (token 0x06000D1F, RVA 0x2FFA82C)
			var boxCollider = GetComponent<BoxCollider>();
			if (boxCollider == null) return;
			Gizmos.matrix = this.transform.localToWorldMatrix;
			Gizmos.color = new Color(0.2f, 1f, 0.4f, 0.25f);
			Gizmos.DrawCube(boxCollider.center, boxCollider.size);
			Gizmos.color = new Color(0.2f, 1f, 0.4f, 0.9f);
			Gizmos.DrawWireCube(boxCollider.center, boxCollider.size);
		}

		public GrahamVRBtmEscapeZone()
		{
			// Rebuilt from native code (token 0x06000D20, RVA 0x2FFA9EC)
			mapId = "facility";
			volume = 1f;
		}
	}
}
