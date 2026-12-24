using System;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using UnityEngine.AI;

namespace GrahamVR.Bots
{
	public class GrahamVRAi : MonoBehaviourPunCallbacks
	{
		public string targetTag;

		public AudioClip followSound;

		public AudioSource audioSource;

		public float followDistance;

		public float followSpeed;

		public Transform[] points;

		public bool limitToZone;

		public float patrolSpeed;

		public int destPoint;

		public GameObject model;

		public float maxOutsideTime;

		public NavMeshAgent agent;

		[Header("Live (read only)")]
		public bool isChasing;

		public Transform currentTarget;

		public Vector3 startPosition;

		public bool isOutsideZone;

		public float outsideTimer;

		private List<Vector2> zonePoints;

		private float stalledFor;

		private NavMeshPath reachPath;

		private Transform reachTarget;

		private bool reachCached;

		private float nextReachCheck;

		private float nextRepath;

		private float nextTagSearch;

		private Transform tagTarget;

		private float nextNavFix;

		public static Func<Vector3, bool> SkipTarget;

		private static bool RunsAiHere
		{
			get
			{
				// Rebuilt from native code (token 0x0600074E, RVA 0x2F75ED8)
				bool flag;
				if (!PhotonNetwork.IsMasterClient) {
					flag = !PhotonNetwork.InRoom;
				} else {
					flag = true;
				}
				return flag;
			}
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x0600074F, RVA 0x2F75F58)
			startPosition = this.transform.position;
			if ((bool)audioSource) {
				audioSource.clip = followSound;
				audioSource.loop = true;
			}
			if (!((bool)agent)) {
				agent = GetComponent<NavMeshAgent>();
			}
			agent.autoBraking = false;
			agent.speed = patrolSpeed;
			zonePoints = new List<Vector2>();
			var transformArray = points;
			if (!(transformArray.Length < 1)) {
				var local = 0;
				var num = transformArray.Length & 0xFFFFFFFF;
				while (true) {
					var transform = transformArray[local];
					if (transform != null) {
						zonePoints.Add(new Vector2(transform.position.x, transform.position.z));
					}
					if (local + 1 < (int)transformArray.Length) {
						local++;
						num = transformArray.Length;
						continue;
					}
					break;
				}
			}
			if (!(points == null || points.Length == 0)) {
				destPoint = destPoint - destPoint / points.Length * points.Length + points.Length - (destPoint - destPoint / points.Length * points.Length + points.Length) / points.Length * points.Length;
			}
			if (!GrahamVRAi.RunsAiHere) return;
			if (!agent.isOnNavMesh) return;
			GotoNextPoint();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000750, RVA 0x2F76358)
			agent.enabled = RunsAiHere;
			if (!RunsAiHere) return;
			if (!agent.isOnNavMesh) {
				BackOntoNavMesh();
				return;
			}
			if (agent.isStopped) {
				agent.isStopped = false;
			}
			bool outTooLong = false;
			if (limitToZone && zonePoints.Count >= 3 && !IsInsideZone(transform.position)) {
				if (!isOutsideZone) {
					isOutsideZone = true;
					outsideTimer = 0f;
				}
				outsideTimer += Time.deltaTime;
				outTooLong = isOutsideZone && outsideTimer >= maxOutsideTime;
			} else if (isOutsideZone) {
				isOutsideZone = false;
				outsideTimer = 0f;
			}
			FindClosestPlayer();
			if (!currentTarget && !string.IsNullOrEmpty(targetTag)) {
				if (Time.time >= nextTagSearch) {
					nextTagSearch = Time.time + 0.25f;
					FindClosestTargetWithTag(targetTag);
					tagTarget = currentTarget;
				} else {
					currentTarget = tagTarget;
				}
			}
			if (outTooLong || !currentTarget) {
				StopFollowingAndPatrol();
				return;
			}
			float distance = Vector3.Distance(currentTarget.position, transform.position);
			if (distance <= followDistance && IsTargetReachableCached(currentTarget)) {
				FollowTarget();
				return;
			}
			StopFollowingAndPatrol();
		}

		private void BackOntoNavMesh()
		{
			// Rebuilt from native code (token 0x06000751, RVA 0x2F766B0)
			if (Time.time < nextNavFix) return;
			nextNavFix = Time.time + 1f;
			if (NavMesh.SamplePosition(this.transform.position, out var navMeshHit, 10f, -1) || !(!NavMesh.SamplePosition(startPosition, out navMeshHit, 10f, -1))) {
				agent.Warp(new Vector3(navMeshHit.position.x, navMeshHit.position.y, navMeshHit.position.z));
			}
			if (!agent.isOnNavMesh) return;
			GotoNextPoint();
		}

		private static bool FloorUnder(Vector3 position, out Vector3 floor)
		{
			// Rebuilt from native code (token 0x06000752, RVA 0x2F7731C)
			var flag = NavMesh.SamplePosition(position, out var slot_0, 2.5f, -1);
			floor = slot_0.position;
			return flag;
		}

		private bool IsTargetReachableCached(Transform target)
		{
			// Rebuilt from native code (token 0x06000753, RVA 0x2F76F80)
			bool flag;
			if (target != reachTarget || Time.time >= nextReachCheck) {
				reachTarget = target;
				nextReachCheck = Time.time + 0.25f;
				var isTargetReachable = IsTargetReachable(target.position);
				reachCached = isTargetReachable;
				flag = isTargetReachable;
			} else {
				flag = reachCached;
			}
			return flag;
		}

		private bool IsTargetReachable(Vector3 targetPosition)
		{
			// Rebuilt from native code (token 0x06000754, RVA 0x2F77368)
			bool flag;
			if (!NavMesh.SamplePosition(targetPosition, out var navMeshHit, 2.5f, -1)) {
				flag = false;
				return flag;
			}
			var x = navMeshHit.position.x;
			var y = navMeshHit.position.y;
			var z = navMeshHit.position.z;
			if (reachPath == null) {
				reachPath = new NavMeshPath();
			}
			if (!agent.CalculatePath(new Vector3(x, y, z), reachPath)) {
				flag = false;
				return flag;
			}
			if (reachPath.status == NavMeshPathStatus.PathComplete) {
				flag = true;
			} else if (reachPath.status != NavMeshPathStatus.PathPartial) {
				flag = false;
			} else {
				var corners = reachPath.corners;
				if (corners.Length == 0) {
					flag = false;
					return flag;
				}
				if (!((targetPosition.x - corners[corners.Length - 1].x) * (targetPosition.x - corners[corners.Length - 1].x) + (targetPosition.z - corners[corners.Length - 1].z) * (targetPosition.z - corners[corners.Length - 1].z) < 1.21f)) {
					flag = false;
				} else {
					flag = (targetPosition.y - corners[corners.Length - 1].y) < 2.5f && (targetPosition.y - corners[corners.Length - 1].y > -0.5f);
					return flag;
				}
			}
			return flag;
		}

		private void FollowTarget()
		{
			// Rebuilt from native code (token 0x06000755, RVA 0x2F77068)
			if (!isChasing || !(!(Time.time >= nextRepath))) {
				if (NavMesh.SamplePosition(currentTarget.position, out var navMeshHit, 2.5f, -1)) {
					var z = navMeshHit.position.z;
					var x = navMeshHit.position.x;
					var y = navMeshHit.position.y;
					nextRepath = Time.time + 0.1f;
					agent.SetDestination(new Vector3(x, y, z));
				}
			}
			agent.speed = followSpeed;
			if (isChasing) return;
			isChasing = true;
			if (!(bool)audioSource) return;
			audioSource.Play();
		}

		private void FindClosestPlayer()
		{
			// Rebuilt from native code (token 0x06000756, RVA 0x2F76894)
			Transform transform;
			var manager = GrahamVR.Networking.GrahamVRNetworkManager.Manager;
			if (PhotonNetwork.InRoom) {
				if (manager != null) {
					var num = float.PositiveInfinity;
					Transform transform2 = null;
					foreach (var current in manager.Players) {
						if (current == null) {
							continue;
						}
						if (current.Head == null) {
							continue;
						}
						if (current.photonView == null) {
							continue;
						}
						if (GrahamVRKill.IsDead(current.photonView.OwnerActorNr)) {
							continue;
						}
						if ((object)GrahamVRAi.SkipTarget != null) {
							var position = current.Head.position;
							if (((GrahamVRAi.SkipTarget.Invoke(position) ? (long)1 : (long)0) & (1L << 0)) != 0) {
								continue;
							}
						}
						var position2 = current.Head.position;
						var position3 = this.transform.position;
						var local = (position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y));
						if (!(Mathf.Sqrt(local) < num)) {
							continue;
						}
						var head = current.Head;
						num = Mathf.Sqrt(local);
						transform2 = head;
					}
					transform = transform2;
					currentTarget = transform;
					return;
				}
			}
			if (GrahamVRKill.IsDead(-1)) {
				transform = null;
				currentTarget = transform;
				return;
			}
			var head2 = GrahamVR.Company.GrahamVRLocalPlayer.Head;
			if (head2 == null) {
				transform = head2;
				currentTarget = transform;
				return;
			}
			if ((object)GrahamVRAi.SkipTarget == null) {
				transform = head2;
				currentTarget = transform;
				return;
			}
			var position4 = head2.position;
			transform = ((GrahamVRAi.SkipTarget.Invoke(position4) & true) != false ? null : head2);
			currentTarget = transform;
		}

		private void FindClosestTargetWithTag(string tag)
		{
			// Rebuilt from native code (token 0x06000757, RVA 0x2F76DAC)
			float num;
			Transform transform;
			Transform transform2;
			var gameObjectsWithTag = GameObject.FindGameObjectsWithTag(tag);
			if (gameObjectsWithTag.Length < 1) {
				transform2 = null;
			} else {
				var num2 = float.PositiveInfinity;
				Transform transform3 = null;
				var local = 0;
				var num3 = gameObjectsWithTag.Length & 0xFFFFFFFF;
				while (true) {
					var gameObject = gameObjectsWithTag[local];
					if (!(bool)gameObject) {
						num = num2;
						transform = transform3;
					} else {
						var position = gameObject.transform.position;
						var position2 = this.transform.position;
						var local2 = (position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y));
						if (!(Mathf.Sqrt(local2) < num2)) {
							num = num2;
							transform = transform3;
						} else {
							var transform4 = gameObject.transform;
							num = Mathf.Sqrt(local2);
							transform = transform4;
						}
					}
					if (local + 1 < (int)gameObjectsWithTag.Length) {
						num2 = num;
						transform3 = transform;
						local++;
						num3 = gameObjectsWithTag.Length;
						continue;
					}
					break;
				}
				transform2 = transform;
			}
			currentTarget = transform2;
		}

		private void StopFollowingAndPatrol()
		{
			// Rebuilt from native code (token 0x06000758, RVA 0x2F771A8)
			if (isChasing) {
				isChasing = false;
				if ((bool)audioSource) {
					audioSource.Stop();
				}
			}
			agent.speed = patrolSpeed;
			var velocity = agent.velocity;
			float num;
			if (!(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y) < 0.04f)) {
				num = 0;
			} else {
				num = stalledFor + Time.deltaTime;
			}
			stalledFor = num;
			if (!agent.pathPending) {
				var remainingDistance = agent.remainingDistance;
				if ((agent.pathStatus != NavMeshPathStatus.PathComplete || remainingDistance < 1.5f || !agent.hasPath) || !(!(stalledFor > 1f))) {
					stalledFor = 0f;
					GotoNextPoint();
				}
			}
		}

		private void GotoNextPoint()
		{
			// Rebuilt from native code (token 0x06000759, RVA 0x2F76264)
			if (points == null) return;
			if (points.Length == 0) return;
			var local = -1;
			Transform transform;
			while (true) {
				if (local + 1 >= points.Length) return;
				transform = points[destPoint];
				destPoint = destPoint + 1 - (destPoint + 1) / points.Length * points.Length;
				if (transform != null) {
					break;
				}
				local = local + 1;
			}
			agent.destination = transform.position;
		}

		private bool IsInsideZone(Vector3 pos)
		{
			// Rebuilt from native code (token 0x0600075A, RVA 0x2F76784)
			bool flag = default;
			var local = zonePoints.Count - 1;
			var flag2 = false;
			for (int local2 = 0; local2 < zonePoints.Count; local2++) {
				var vector2 = zonePoints[local2];
				var vector22 = zonePoints[local];
				if ((vector2.y > pos.z) ^ (!(vector22.y > pos.z))) {
					flag = flag2;
				} else if (!(pos.x < vector2.x + (pos.z - vector2.y) * (vector22.x - vector2.x) / (vector22.y - vector2.y))) {
					flag = flag2;
				} else {
					flag = !flag2;
				}
				local = local2;
				flag2 = flag;
			}
			return flag2;
		}

		private void OnDrawGizmosSelected()
		{
			// Rebuilt from native code (token 0x0600075B, RVA 0x2F775D4)
			if (points == null) return;
			if (points.Length == 0) return;
			Gizmos.color = new Color(0, 1f, 1f, 1f);
			for (int local = 0; local < (int)(points.Length & 0xFFFFFFFF); local++) {
				var transform = points[local];
				var transform2 = points[(int)(local + 1 - (local + 1) / points.Length * points.Length)];
				if (transform == null) {
					continue;
				}
				Gizmos.DrawWireSphere(transform.position, 0.4f);
				if (transform2 == null) {
					continue;
				}
				Gizmos.DrawLine(transform.position, transform2.position);
			}
		}

		public override void OnJoinedRoom()
		{
			// Rebuilt from native code (token 0x0600075C, RVA 0x2F77764)
			if (!(bool)agent) return;
			if (!agent.isOnNavMesh) return;
			agent.Warp(startPosition);
		}

		public override void OnLeftRoom()
		{
			// Rebuilt from native code (token 0x0600075D, RVA 0x2F77800)
			if (!(bool)agent) return;
			if (!agent.isOnNavMesh) return;
			agent.Warp(startPosition);
		}

		public GrahamVRAi()
		{
			// Rebuilt from native code (token 0x0600075E, RVA 0x2F7789C)
			patrolSpeed = 3.5f;
			maxOutsideTime = 60f;
			followDistance = 25f; followSpeed = 6f;
		}
	}
}
