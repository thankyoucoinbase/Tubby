using Photon.Pun;
using UnityEngine;


namespace GrahamVR
{
	public class GrahamVRItemSpawnCube : MonoBehaviour
	{
		public string prefabName;

		public float spawnHeight;

		public float cooldown;

		public bool keepOnlyLatest;

		public Vector3 spawnOffsetLocal;

		public bool snapToGround;

		private GameObject spawned;

		private float nextSpawn;

		private void Start()
		{
			// Rebuilt from native code (token 0x0600021D, RVA 0x310A704)
			var textMeshPro = GetComponentInChildren<TMPro.TextMeshPro>();
			if (textMeshPro == null) return;
			textMeshPro.text = System.IO.Path.GetFileName(prefabName).ToUpper();
		}

		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x0600021E, RVA 0x310A804)
			if (!(other.GetComponentInParent<GrahamVRGrabPhysics>() != null)) {
				if (!(other.GetComponentInChildren<GrahamVRGrabPhysics>() != null)) {
					if (!other.name.ToLower().Contains("hand")) return;
				}
			}
			Spawn();
		}

		private void OnMouseDown()
		{
			// Rebuilt from native code (token 0x0600021F, RVA 0x310B150)
			Spawn();
		}

		public void Spawn()
		{
			// Rebuilt from native code (token 0x06000220, RVA 0x310A944)
			if (Time.time < nextSpawn) return;
			nextSpawn = Time.time + cooldown;
			if (keepOnlyLatest && spawned != null)
			{
				var view = spawned.GetComponent<PhotonView>();
				if (view == null || !PhotonNetwork.InRoom) Destroy(spawned);
				else if (view.IsMine) PhotonNetwork.Destroy(spawned);
				spawned = null;
			}
			var rot = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
			var pos = spawnOffsetLocal != Vector3.zero ? transform.position + rot * spawnOffsetLocal : transform.position + Vector3.up * spawnHeight;
			if (snapToGround)
			{
				var hits = Physics.RaycastAll(pos + Vector3.up * 3f, Vector3.down, 20f, -1, QueryTriggerInteraction.Ignore);
				var nearest = float.MaxValue;
				foreach (var hit in hits)
				{
					if (!(hit.distance < nearest)) continue;
					if (hit.collider.GetComponentInParent<GrahamVRItemSpawnCube>() != null) continue;
					nearest = hit.distance;
					pos = hit.point + Vector3.up * 0.05f;
				}
			}
			var prefab = Resources.Load<GameObject>(prefabName);
			if (prefab == null && !prefabName.Contains("/"))
			{
				var weapon = Resources.Load<GameObject>("Weapons/" + prefabName);
				if (weapon != null) prefabName = "Weapons/" + prefabName;
				prefab = weapon;
			}
			if (prefab == null)
			{
				Debug.LogWarning("[SpawnCube] No Resources prefab called \"" + prefabName + "\"");
				return;
			}
			if (PhotonNetwork.InRoom && prefab.GetComponent<PhotonView>() != null)
			{
				spawned = PhotonNetwork.Instantiate(prefabName, pos, rot, 0, null);
				return;
			}
			spawned = Instantiate(prefab, pos, rot);
		}

		public GrahamVRItemSpawnCube()
		{
			// Rebuilt from native code (token 0x06000221, RVA 0x310B154)
			prefabName = "Weapons/Graham AR";
			keepOnlyLatest = true;
			spawnHeight = 0.45f; cooldown = 1f;
			spawnOffsetLocal = Vector3.zero;
		}
	}
}
