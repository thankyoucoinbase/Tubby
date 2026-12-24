using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRCosmeticDetail : MonoBehaviour
	{
		public Mesh Near;

		public Mesh Far;

		[Min(1f)]
		public float FarDistance;

		private MeshFilter filter;

		private SkinnedMeshRenderer skinned;

		private float next;

		private Mesh Shown
		{
			get
			{
				// Rebuilt from native code (token 0x060008B7, RVA 0x2F9E45C)
				if (skinned == null) {
					if (filter == null) {
						return null;
					}
					return filter.sharedMesh;
				}
				return skinned.sharedMesh;
			}
			set
			{
				// Rebuilt from native code (token 0x060008B8, RVA 0x2F9E524)
				if (skinned == null) {
					if (filter == null) return;
					filter.sharedMesh = value; return;
				}
				skinned.sharedMesh = value;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x060008B6, RVA 0x2F9E3CC)
			filter = GetComponent<MeshFilter>();
			skinned = GetComponent<SkinnedMeshRenderer>();
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x060008B9, RVA 0x2F9E604)
			next = 0f;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060008BA, RVA 0x2F9E60C)
			if (Time.unscaledTime < next) return;
			next = Time.unscaledTime + 0.25f;
			var main = Camera.main;
			if (main == null) return;
			if (Near == null) return;
			if (Far == null) return;
			var flag = this.Shown == Far;
			var position = main.transform.position;
			var position2 = this.transform.position;
			var local = ((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)) > ((flag ? FarDistance * 0.9f : FarDistance) * (flag ? FarDistance * 0.9f : FarDistance)) ? Far : Near);
			if (this.Shown == local) return;
			this.Shown = local;
		}

		public GrahamVRCosmeticDetail()
		{
			// Rebuilt from native code (token 0x060008BB, RVA 0x2F9E82C)
			FarDistance = 5f;
		}
	}
}
