using UnityEngine;

namespace StandardAssets.Characters.ThirdPerson.PunDemos
{
	[RequireComponent(typeof(Rigidbody))]
	[RequireComponent(typeof(CapsuleCollider))]
	[RequireComponent(typeof(Animator))]
	public class ThirdPersonCharacter : MonoBehaviour
	{
		[SerializeField]
		private float m_MovingTurnSpeed;

		[SerializeField]
		private float m_StationaryTurnSpeed;

		[SerializeField]
		private float m_JumpPower;

		[Range(1f, 4f)]
		[SerializeField]
		private float m_GravityMultiplier;

		[SerializeField]
		private float m_RunCycleLegOffset;

		[SerializeField]
		private float m_MoveSpeedMultiplier;

		[SerializeField]
		private float m_AnimSpeedMultiplier;

		[SerializeField]
		private float m_GroundCheckDistance;

		private Rigidbody m_Rigidbody;

		private Animator m_Animator;

		private bool m_IsGrounded;

		private float m_OrigGroundCheckDistance;

		private const float k_Half = 0.5f;

		private float m_TurnAmount;

		private float m_ForwardAmount;

		private Vector3 m_GroundNormal;

		private float m_CapsuleHeight;

		private Vector3 m_CapsuleCenter;

		private CapsuleCollider m_Capsule;

		private bool m_Crouching;

		private void Start()
		{
			// Rebuilt from native code (token 0x06000003, RVA 0x5762888)
			m_Animator = GetComponent<Animator>();
			m_Rigidbody = GetComponent<Rigidbody>();
			m_Capsule = GetComponent<CapsuleCollider>();
			m_CapsuleHeight = m_Capsule.height;
			m_CapsuleCenter = m_Capsule.center;
			m_Rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
			m_OrigGroundCheckDistance = m_GroundCheckDistance;
		}

		public void Move(Vector3 move, bool crouch, bool jump)
		{
			// Rebuilt from native code (token 0x06000004, RVA 0x576299C)
			float x;
			float z;
			float y;
			if (!(Mathf.Sqrt(move.z * move.z + (move.x * move.x + move.y * move.y)) > 1f)) {
				x = move.x;
				z = move.z;
				y = move.y;
			} else if (!(Mathf.Sqrt(move.z * move.z + (move.x * move.x + move.y * move.y)) > 1e-05f)) {
				x = Vector3.zero.x;
				z = Vector3.zero.z;
				y = Vector3.zero.y;
			} else {
				x = move.x / Mathf.Sqrt(move.z * move.z + (move.x * move.x + move.y * move.y));
				z = move.z / Mathf.Sqrt(move.z * move.z + (move.x * move.x + move.y * move.y));
				y = move.y / Mathf.Sqrt(move.z * move.z + (move.x * move.x + move.y * move.y));
			}
			var vector3 = this.transform.InverseTransformDirection(new Vector3(x, y, z));
			CheckGroundStatus();
			float z_2;
			float x_2;
			float y_2;
			if (m_GroundNormal.z * m_GroundNormal.z + (m_GroundNormal.x * m_GroundNormal.x + m_GroundNormal.y * m_GroundNormal.y) < Mathf.Epsilon) {
				z_2 = vector3.z;
				x_2 = vector3.x;
				y_2 = vector3.y;
			} else {
				z_2 = vector3.z - m_GroundNormal.z * (vector3.z * m_GroundNormal.z + (vector3.x * m_GroundNormal.x + vector3.y * m_GroundNormal.y)) / (m_GroundNormal.z * m_GroundNormal.z + (m_GroundNormal.x * m_GroundNormal.x + m_GroundNormal.y * m_GroundNormal.y));
				x_2 = vector3.x - m_GroundNormal.x * (vector3.z * m_GroundNormal.z + (vector3.x * m_GroundNormal.x + vector3.y * m_GroundNormal.y)) / (m_GroundNormal.z * m_GroundNormal.z + (m_GroundNormal.x * m_GroundNormal.x + m_GroundNormal.y * m_GroundNormal.y));
				y_2 = vector3.y - m_GroundNormal.y * (vector3.z * m_GroundNormal.z + (vector3.x * m_GroundNormal.x + vector3.y * m_GroundNormal.y)) / (m_GroundNormal.z * m_GroundNormal.z + (m_GroundNormal.x * m_GroundNormal.x + m_GroundNormal.y * m_GroundNormal.y));
			}
			m_TurnAmount = Mathf.Atan2(x_2, z_2);
			m_ForwardAmount = z_2;
			ApplyExtraTurnRotation();
			if (!m_IsGrounded) {
				HandleAirborneMovement();
			} else {
				HandleGroundedMovement(crouch, jump);
			}
			ScaleCapsuleForCrouching(crouch);
			PreventStandingInLowHeadroom();
			UpdateAnimator(new Vector3(x_2, y_2, z_2));
		}

		private void ScaleCapsuleForCrouching(bool crouch)
		{
			// Rebuilt from native code (token 0x06000005, RVA 0x576304C)
			float x;
			float y;
			float z;
			Ray ray = default;
			if (!m_IsGrounded || !crouch) {
				var position = m_Rigidbody.position;
				var radius = m_Capsule.radius;
				var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
				if (!(Mathf.Sqrt(local) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = Vector3.up.x / Mathf.Sqrt(local);
					y = Vector3.up.y / Mathf.Sqrt(local);
					z = Vector3.up.z / Mathf.Sqrt(local);
				}
				var local2 = m_CapsuleHeight + m_Capsule.radius * -0.5f;
				var radius2 = m_Capsule.radius;
				ray.origin = new Vector3(position.x + Vector3.up.x * radius * 0.5f, position.y + Vector3.up.y * radius * 0.5f, position.z + Vector3.up.z * radius * 0.5f);
				ray.direction = new Vector3(x, y, z);
				if (!Physics.SphereCast(ray, radius2 * 0.5f, local2, -1, QueryTriggerInteraction.Ignore)) {
					m_Capsule.height = m_CapsuleHeight;
					m_Capsule.center = m_CapsuleCenter;
					m_Crouching = false;
					return;
				}
				m_Crouching = true;
				return;
			}
			if (m_Crouching) return;
			m_Capsule.height = m_Capsule.height * 0.5f;
			var center = m_Capsule.center;
			m_Capsule.center = new Vector3(center.x * 0.5f, center.y * 0.5f, center.z * 0.5f);
			m_Crouching = true;
		}

		private void PreventStandingInLowHeadroom()
		{
			// Rebuilt from native code (token 0x06000006, RVA 0x576333C)
			if (m_Crouching) return;
			var position = m_Rigidbody.position;
			var radius = m_Capsule.radius;
			var local = Vector3.up.z * Vector3.up.z + (Vector3.up.x * Vector3.up.x + Vector3.up.y * Vector3.up.y);
			float x;
			float y;
			float z;
			if (!(Mathf.Sqrt(local) > 1e-05f)) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				x = Vector3.up.x / Mathf.Sqrt(local);
				y = Vector3.up.y / Mathf.Sqrt(local);
				z = Vector3.up.z / Mathf.Sqrt(local);
			}
			var local2 = m_CapsuleHeight + m_Capsule.radius * -0.5f;
			var radius2 = m_Capsule.radius;
			Ray ray = default;
			ray.origin = new Vector3(position.x + Vector3.up.x * radius * 0.5f, position.y + Vector3.up.y * radius * 0.5f, position.z + Vector3.up.z * radius * 0.5f);
			ray.direction = new Vector3(x, y, z);
			if (!Physics.SphereCast(ray, radius2 * 0.5f, local2, -1, QueryTriggerInteraction.Ignore)) return;
			m_Crouching = true;
		}

		private void UpdateAnimator(Vector3 move)
		{
			// Rebuilt from native code (token 0x06000007, RVA 0x5763588)
			m_Animator.SetFloat("Forward", m_ForwardAmount, 0.1f, Time.deltaTime);
			m_Animator.SetFloat("Turn", m_TurnAmount, 0.1f, Time.deltaTime);
			m_Animator.SetBool("Crouch", m_Crouching);
			m_Animator.SetBool("OnGround", m_IsGrounded);
			if (!m_IsGrounded) {
				m_Animator.SetFloat("Jump", m_Rigidbody.linearVelocity.y);
			}
			var num2 = m_Animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
			float num;
			if (m_IsGrounded) {
				m_Animator.SetFloat("JumpLeg", (((num2 + m_RunCycleLegOffset - Mathf.Floor(num2 + m_RunCycleLegOffset)) < 0 ? 0 : (num2 + m_RunCycleLegOffset - Mathf.Floor(num2 + m_RunCycleLegOffset) > 1f ? 1f : num2 + m_RunCycleLegOffset - Mathf.Floor(num2 + m_RunCycleLegOffset))) < 0.5f ? m_ForwardAmount : -m_ForwardAmount));
				if (m_IsGrounded) {
					if (!(!(Mathf.Sqrt(move.z * move.z + (move.x * move.x + move.y * move.y)) > 0))) {
						num = m_AnimSpeedMultiplier;
						m_Animator.speed = num;
						return;
					}
				}
			}
			num = 1f;
			m_Animator.speed = num;
		}

		private void HandleAirborneMovement()
		{
			// Rebuilt from native code (token 0x06000008, RVA 0x5762F74)
			var gravity = Physics.gravity;
			var gravity2 = Physics.gravity;
			m_Rigidbody.AddForce(new Vector3(gravity.x * m_GravityMultiplier - gravity2.x, gravity.y * m_GravityMultiplier - gravity2.y, gravity.z * m_GravityMultiplier - gravity2.z));
			float local;
			if (!(m_Rigidbody.linearVelocity.y < 0)) {
				local = 0.01f;
			} else {
				local = m_OrigGroundCheckDistance;
			}
			m_GroundCheckDistance = local;
		}

		private void HandleGroundedMovement(bool crouch, bool jump)
		{
			// Rebuilt from native code (token 0x06000009, RVA 0x5762E58)
			if (crouch) return;
			if (!jump) return;
			var currentAnimatorStateInfo = m_Animator.GetCurrentAnimatorStateInfo(0);
			if (!currentAnimatorStateInfo.IsName("Grounded")) return;
			m_Rigidbody.linearVelocity = new Vector3(m_Rigidbody.linearVelocity.x, m_JumpPower, m_Rigidbody.linearVelocity.z);
			m_IsGrounded = false;
			m_Animator.applyRootMotion = false;
			m_GroundCheckDistance = 0.1f;
		}

		private void ApplyExtraTurnRotation()
		{
			// Rebuilt from native code (token 0x0600000A, RVA 0x5762DD8)
			this.transform.Rotate(0, Time.deltaTime * (m_TurnAmount * (m_StationaryTurnSpeed + (m_MovingTurnSpeed - m_StationaryTurnSpeed) * (m_ForwardAmount < 0 ? 0 : (m_ForwardAmount > 1f ? 1f : m_ForwardAmount)))), 0);
		}

		public void OnAnimatorMove()
		{
			// Rebuilt from native code (token 0x0600000B, RVA 0x5763848)
			if (!m_IsGrounded) return;
			if (!(Time.deltaTime > 0)) return;
			var deltaPosition = m_Animator.deltaPosition;
			var deltaTime = Time.deltaTime;
			m_Rigidbody.linearVelocity = new Vector3(deltaPosition.x * m_MoveSpeedMultiplier / deltaTime, m_Rigidbody.linearVelocity.y, deltaPosition.z * m_MoveSpeedMultiplier / deltaTime);
		}

		private void CheckGroundStatus()
		{
			// Rebuilt from native code (token 0x0600000C, RVA 0x5762BF8)
			bool num;
			var position = this.transform.position;
			if (!Physics.Raycast(new Vector3(position.x + Vector3.up.x * 0.1f, position.y + Vector3.up.y * 0.1f, position.z + Vector3.up.z * 0.1f), Vector3.down, out var raycastHit, m_GroundCheckDistance)) {
				m_IsGrounded = false;
				m_GroundNormal = Vector3.up;
				num = false;
			} else {
				var normal = raycastHit.normal;
				m_GroundNormal = normal;
				m_IsGrounded = true;
				num = true;
			}
			m_Animator.applyRootMotion = num;
		}

		public ThirdPersonCharacter()
		{
			// Rebuilt from native code (token 0x0600000D, RVA 0x57638E8)
			m_MovingTurnSpeed = 360f; m_StationaryTurnSpeed = 180f; m_JumpPower = 12f; m_GravityMultiplier = 2f; m_RunCycleLegOffset = 0.2f; m_MoveSpeedMultiplier = 1f; m_AnimSpeedMultiplier = 1f; m_GroundCheckDistance = 0.1f;
		}
	}
}
