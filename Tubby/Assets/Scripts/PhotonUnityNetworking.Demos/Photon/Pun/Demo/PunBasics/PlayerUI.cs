using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.PunBasics
{
	public class PlayerUI : MonoBehaviour
	{
		[Tooltip("Pixel offset from the player target")]
		[SerializeField]
		private Vector3 screenOffset;

		[Tooltip("UI Text to display Player's Name")]
		[SerializeField]
		private Text playerNameText;

		[Tooltip("UI Slider to display Player's Health")]
		[SerializeField]
		private Slider playerHealthSlider;

		private PlayerManager target;

		private float characterControllerHeight;

		private Transform targetTransform;

		private Renderer targetRenderer;

		private CanvasGroup _canvasGroup;

		private Vector3 targetPosition;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000207, RVA 0x57790B0)
			_canvasGroup = GetComponent<CanvasGroup>();
			this.transform.SetParent(GameObject.Find("Canvas").GetComponent<Transform>(), false);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000208, RVA 0x5779180)
			if (target != null) {
				if (playerHealthSlider == null) return;
				playerHealthSlider.value = target.Health; return;
			}
			Destroy(this.gameObject);
		}

		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x06000209, RVA 0x5779278)
			if (targetRenderer != null) {
				_canvasGroup.alpha = (targetRenderer.isVisible ? 1f : 0);
			}
			if (targetTransform == null) return;
			var position = targetTransform.position;
			targetPosition = new Vector3(position.x, position.y + characterControllerHeight, position.z);
			var transform = this.transform;
			var vector3 = Camera.main.WorldToScreenPoint(targetPosition);
			transform.position = new Vector3(vector3.x + screenOffset.x, vector3.y + screenOffset.y, vector3.z + screenOffset.z);
		}

		public void SetTarget(PlayerManager _target)
		{
			// Rebuilt from native code (token 0x0600020A, RVA 0x57793B8)
			if (_target != null) {
				target = _target;
				targetTransform = target.GetComponent<Transform>();
				targetRenderer = target.GetComponentInChildren<Renderer>();
				var characterController = target.GetComponent<UnityEngine.CharacterController>();
				if (characterController != null) {
					characterControllerHeight = characterController.height;
				}
				if (playerNameText == null) return;
				playerNameText.text = target.photonView.Owner.NickName; return;
			}
			Debug.LogError("<Color=Red><b>Missing</b></Color> PlayMakerManager target for PlayerUI.SetTarget.", this);
		}

		public PlayerUI()
		{
			// Rebuilt from native code (token 0x0600020B, RVA 0x57795D8)
			screenOffset = new Vector3(0f, 30f, 0f);
		}
	}
}
