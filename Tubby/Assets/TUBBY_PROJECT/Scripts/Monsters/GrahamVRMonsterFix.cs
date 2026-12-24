using System.Collections;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.AI;

namespace GrahamVR.Bots
{
	[RequireComponent(typeof(NavMeshAgent))]
	public class GrahamVRMonsterFix : MonoBehaviourPunCallbacks
	{
		private NavMeshAgent agent;

		private void Start()
		{
			// Rebuilt from native code (token 0x060007DF, RVA 0x2F84B20)
			agent = GetComponent<NavMeshAgent>();
		}

		private IEnumerator FixMonster()
		{
			// Rebuilt from native code (token 0x060007E0, RVA 0x2F84B78)
			this.agent.enabled = false;
			if (NavMesh.SamplePosition(this.transform.position, out var navMeshHit, 10f, -1)) {
				this.transform.position = navMeshHit.position;
			}
			yield return new WaitForSeconds(0.5f);
			this.agent.enabled = true;
		}

		public override void OnJoinedRoom()
		{
			// Rebuilt from native code (token 0x060007E1, RVA 0x2F84C0C)
			StartCoroutine("FixMonster");
		}

		public override void OnMasterClientSwitched(Player newMasterClient)
		{
			// Rebuilt from native code (token 0x060007E2, RVA 0x2F84C58)
			StartCoroutine("FixMonster");
		}
	}
}
