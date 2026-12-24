using UnityEngine;
using easyInputs;

public class EasyHandAnimatons : MonoBehaviour
{
	[Header("Hand")]
	public EasyHand Hand;

	[Header("Animator")]
	public Animator animator;

	public string Trigger_Parameter;

	public string Grip_Parameter;

	private void Update()
	{
		// Rebuilt from native code (token 0x06000001, RVA 0x2F3D87C)
		var triggerButtonFloat = EasyInputs.GetTriggerButtonFloat(Hand);
		animator.SetFloat(Trigger_Parameter, triggerButtonFloat);
		var gripButtonFloat = EasyInputs.GetGripButtonFloat(Hand);
		animator.SetFloat(Grip_Parameter, gripButtonFloat);
	}

	public EasyHandAnimatons()
	{
		// Rebuilt from native code (token 0x06000002, RVA 0x2F3D8CC)
		Trigger_Parameter = "Trigger";
		Grip_Parameter = "Grip";
	}
}
