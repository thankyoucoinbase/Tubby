using UnityEngine;

namespace Photon.Pun.Demo.PunBasics
{
	public class PlayerAnimatorManager : MonoBehaviourPun
	{
		[SerializeField]
		private float directionDampTime;

		private Animator animator;

		private void Start()
		{
			// Rebuilt from native code (token 0x060001F5, RVA 0x57781F0)
			animator = GetComponent<Animator>();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060001F6, RVA 0x5778248)
			if (!this.photonView.IsMine) {
				if (PhotonNetwork.IsConnected) return;
			}
			if (!(bool)animator) return;
			if (animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Run")) {
				if (Input.GetButtonDown("Fire2")) {
					animator.SetTrigger("Jump");
				}
			}
			var axis = Input.GetAxis("Horizontal");
			var axis2 = Input.GetAxis("Vertical");
			animator.SetFloat("Speed", axis * axis + (axis2 < 0 ? 0 : axis2) * (axis2 < 0 ? 0 : axis2));
			animator.SetFloat("Direction", axis, directionDampTime, Time.deltaTime);
		}

		public PlayerAnimatorManager()
		{
			// Rebuilt from native code (token 0x060001F7, RVA 0x577847C)
			directionDampTime = 0.25f;
		}
	}
}
