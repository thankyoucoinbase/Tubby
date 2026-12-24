using UnityEngine;

namespace GrahamVR.Scrap
{
	[RequireComponent(typeof(BoxCollider))]
	public class GrahamVRScrapIntake : MonoBehaviour
	{
		public GrahamVRScrapRecycler recycler;

		private void Awake()
		{
			// Rebuilt from native code (token 0x060006BC, RVA 0x2F6C0F0)
			GetComponent<BoxCollider>().isTrigger = true;
		}

		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x060006BD, RVA 0x2F6C14C)
			if (!(bool)recycler) return;
			recycler.Feed(other);
		}

		private void OnTriggerStay(Collider other)
		{
			// Rebuilt from native code (token 0x060006BE, RVA 0x2F6C2FC)
			if (!(bool)recycler) return;
			recycler.Feed(other);
		}
	}
}
