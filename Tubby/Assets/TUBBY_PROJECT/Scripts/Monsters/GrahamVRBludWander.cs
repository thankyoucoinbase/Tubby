using UnityEngine;
using UnityEngine.AI;

namespace GrahamVR.Bots
{
	[RequireComponent(typeof(NavMeshAgent))]
	public class GrahamVRBludWander : MonoBehaviour
	{
		public NavMeshAgent agent;

		public Animator animator;

		public float walkSpeed;

		public float wanderRadius;

		public float animSpeedAtNormal;

		private float stalledFor;

		private static bool RunsAiHere
		{
			get
			{
				// Rebuilt from native code (token 0x06000763, RVA 0x2F77BE8)
				bool flag;
				if (!Photon.Pun.PhotonNetwork.IsMasterClient) {
					flag = !Photon.Pun.PhotonNetwork.InRoom;
				} else {
					flag = true;
				}
				return flag;
			}
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x06000764, RVA 0x2F77C68)
			if (!((bool)agent)) {
				agent = GetComponent<NavMeshAgent>();
			}
			if (!((bool)animator)) {
				animator = GetComponentInChildren<Animator>();
			}
			agent.speed = walkSpeed;
			agent.autoBraking = false;
			if (!GrahamVRBludWander.RunsAiHere) return;
			if (!agent.isOnNavMesh) return;
			PickNext();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000765, RVA 0x2F77EF4)
			agent.enabled = GrahamVRBludWander.RunsAiHere;
			if ((bool)animator) {
				animator.speed = ((walkSpeed / (animSpeedAtNormal < 0.01f ? 0.01f : animSpeedAtNormal)) < 0.5f ? 0.5f : ((walkSpeed / (animSpeedAtNormal < 0.01f ? 0.01f : animSpeedAtNormal)) > 2f ? 2f : walkSpeed / (animSpeedAtNormal < 0.01f ? 0.01f : animSpeedAtNormal)));
			}
			if (!GrahamVRBludWander.RunsAiHere) return;
			if (!agent.isOnNavMesh) return;
			var velocity = agent.velocity;
			float num;
			if (!(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y) < 0.01f)) {
				num = 0;
			} else {
				num = stalledFor + Time.deltaTime;
			}
			stalledFor = num;
			if (!agent.pathPending) {
				if ((agent.remainingDistance < 0.6f) || (stalledFor > 1.5f) || agent.pathStatus != NavMeshPathStatus.PathComplete) {
					PickNext();
				}
			}
		}

		private void PickNext()
		{
			// Rebuilt from native code (token 0x06000766, RVA 0x2F77DBC)
			stalledFor = 0f;
			var insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			var x = insideUnitCircle.x;
			var y = insideUnitCircle.y;
			var transform = this.transform;
			var local = 0;
			while (true) {
				var position = transform.position;
				if (!(((x * wanderRadius + position.x) > -19f && (x * wanderRadius + position.x < 19f)) && (y * wanderRadius + position.z > 36f))) {
					if (!(!NavMesh.SamplePosition(new Vector3(x * wanderRadius + position.x, position.y + 0, y * wanderRadius + position.z), out var navMeshHit, 2.5f, -1) || !(!(navMeshHit.position.x > -19f) || !(navMeshHit.position.x < 19f) || !(navMeshHit.position.z > 36f)))) {
						if (agent.SetDestination(new Vector3(navMeshHit.position.x, navMeshHit.position.y, navMeshHit.position.z))) return;
					}
				}
				if ((ulong)local > (ulong)(18)) return;
				var insideUnitCircle2 = UnityEngine.Random.insideUnitCircle;
				x = insideUnitCircle2.x;
				y = insideUnitCircle2.y;
				transform = this.transform;
				local++;
			}
		}

		private static bool InMall(Vector3 p)
		{
			// Rebuilt from native code (token 0x06000767, RVA 0x2F78098)
			if (p.x > -19f && (p.x < 19f)) {
				return p.z > 36f;
			}
			return false;
		}

		public GrahamVRBludWander()
		{
			// Rebuilt from native code (token 0x06000768, RVA 0x2F780C8)
			walkSpeed = 1.1f; wanderRadius = 18f;
			animSpeedAtNormal = 1.1f;
		}
	}
}
