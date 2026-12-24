using UnityEngine;
using easyInputs;

public class EasyMovement : MonoBehaviour
{
	[Header("Options")]
	public bool AllowJumping;

	public bool AllowSprinting;

	public float WalkSpeed;

	public float SprintSpeed;

	public float JumpForce;

	[Header("Hand")]
	public EasyHand Hand;

	[Header("Head")]
	public Transform Head;

	[Header("Height")]
	public float MinHeight;

	public float MaxHeight;

	[Header("Character Controller")]
	public CharacterController controller;

	private Vector2 ThumbStick2DAxis;

	private float originalStepOffset;

	private Quaternion HeadRotation;

	private bool IsSprinting;

	private float Gravity;

	private Vector3 velocity;

	private void Update()
	{
		// Rebuilt from native code (token 0x06000003, RVA 0x2F3D950)
		CharacterController();
		ThumbStick2DAxis = EasyInputs.GetThumbStick2DAxis(Hand);
		MovePlayer();
		HeadRotation = Quaternion.Euler(0f, Head.eulerAngles.y, 0f);
		IsSprinting = EasyInputs.GetThumbStickButtonDown(Hand);
		if (!controller.isGrounded) {
			Gravity = Gravity + Physics.gravity.y * Time.deltaTime;
			controller.stepOffset = 0;
			return;
		}
		Gravity = -0.5f;
		controller.stepOffset = originalStepOffset;
		if (!AllowJumping) return;
		if (!EasyInputs.GetPrimaryButtonDown(EasyHand.RightHand)) return;
		Gravity = JumpForce;
	}

	private void MovePlayer()
	{
		// Rebuilt from native code (token 0x06000004, RVA 0x2F3DB3C)
		var vector3 = HeadRotation * new Vector3(ThumbStick2DAxis.x, Gravity, ThumbStick2DAxis.y);
		var local = vector3.x * (Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)) > 1f ? 1f : Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)));
		var local2 = vector3.y * (Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)) > 1f ? 1f : Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)));
		var local3 = vector3.z * (Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)) > 1f ? 1f : Mathf.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)));
		velocity = new Vector3(local, local2, local3);
		float num;
		if (!IsSprinting) {
			num = WalkSpeed;
		} else {
			num = SprintSpeed;
		}
		var deltaTime = Time.deltaTime;
		controller.Move(new Vector3(local * num * deltaTime, local2 * num * deltaTime, local3 * num * deltaTime));
	}

	private void CharacterController()
	{
		// Rebuilt from native code (token 0x06000005, RVA 0x2F3DAAC)
		var localPosition = Head.localPosition;
		var local = (localPosition.y < MinHeight ? MinHeight : (localPosition.y > MaxHeight ? MaxHeight : localPosition.y));
		var localPosition2 = Head.localPosition;
		controller.height = local;
		controller.center = new Vector3(localPosition2.x, local * 0.5f, localPosition2.z);
	}

	public EasyMovement()
	{
		// Rebuilt from native code (token 0x06000006, RVA 0x2F3DC44)
		JumpForce = 4f;
		WalkSpeed = 2f; SprintSpeed = 4f;
		MinHeight = 0.5f; MaxHeight = 2f;
	}
}
