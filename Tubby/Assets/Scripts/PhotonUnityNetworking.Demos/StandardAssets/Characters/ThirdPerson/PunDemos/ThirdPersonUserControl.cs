using UnityEngine;

namespace StandardAssets.Characters.ThirdPerson.PunDemos
{
	[RequireComponent(typeof(ThirdPersonCharacter))]
	public class ThirdPersonUserControl : MonoBehaviour
	{
		private ThirdPersonCharacter m_Character;

		private Transform m_Cam;

		private Vector3 m_CamForward;

		private Vector3 m_Move;

		private bool m_Jump;

		private void Start()
		{
			// Rebuilt from native code (token 0x0600000E, RVA 0x5763904)
			if (Camera.main == null) {
				Debug.LogWarning("Warning: no main camera found. Third person character needs a Camera tagged \"MainCamera\", for camera-relative controls.", this.gameObject);
			} else {
				m_Cam = Camera.main.transform;
			}
			m_Character = GetComponent<ThirdPersonCharacter>();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600000F, RVA 0x5763A2C)
			if (m_Jump) return;
			m_Jump = Input.GetButtonDown("Jump");
		}

		private void FixedUpdate()
		{
			// Rebuilt from native code (token 0x06000010, RVA 0x5763A88)
			float x;
			float z;
			float y;
			float x_2;
			float y_2;
			float x_3;
			float z_2;
			float y_3;
			float z_3;
			var axis = Input.GetAxis("Horizontal");
			var axis2 = Input.GetAxis("Vertical");
			var key = Input.GetKey(KeyCode.C);
			if (m_Cam == null) {
				x_2 = Vector3.right.x;
				y_2 = Vector3.right.y;
				x_3 = Vector3.forward.x;
				z_2 = Vector3.forward.z;
				y_3 = Vector3.forward.y;
				z_3 = Vector3.right.z;
			} else {
				var forward = m_Cam.forward;
				if (!(Mathf.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * 0 * (forward.y * 0))) > 1e-05f)) {
					x = Vector3.zero.x;
					z = Vector3.zero.z;
					y = Vector3.zero.y;
				} else {
					x = forward.x / Mathf.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * 0 * (forward.y * 0)));
					z = forward.z / Mathf.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * 0 * (forward.y * 0)));
					y = forward.y * 0 / Mathf.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * 0 * (forward.y * 0)));
				}
				m_CamForward = new Vector3(x, y, z);
				var right = m_Cam.right;
				x_2 = right.x;
				y_2 = right.y;
				x_3 = x;
				z_2 = z;
				y_3 = y;
				z_3 = right.z;
			}
			m_Move = new Vector3(axis2 * x_3 + axis * x_2, axis2 * y_3 + axis * y_2, axis2 * z_2 + axis * z_3);
			m_Character.Move(new Vector3(axis2 * x_3 + axis * x_2, axis2 * y_3 + axis * y_2, axis2 * z_2 + axis * z_3), key, m_Jump);
			m_Jump = false;
		}
	}
}
