using UnityEngine;

namespace Photon.Pun.Demo.Hub
{
	public class ToDemoHubButton : MonoBehaviour
	{
		private static ToDemoHubButton instance;

		private CanvasGroup _canvasGroup;

		public static ToDemoHubButton Instance
		{
			get
			{
				// Rebuilt from native code (token 0x06000287, RVA 0x577FAD0)
				if (ToDemoHubButton.instance == null) {
					ToDemoHubButton.instance = Object.FindFirstObjectByType<ToDemoHubButton>();
				}
				return ToDemoHubButton.instance;
			}
		}

		public void Awake()
		{
			// Rebuilt from native code (token 0x06000288, RVA 0x577FBA4)
			if (ToDemoHubButton.Instance == null) return;
			if (ToDemoHubButton.Instance == this) return;
			Destroy(this.gameObject);
		}

		public void Start()
		{
			// Rebuilt from native code (token 0x06000289, RVA 0x577FC7C)
			Object.DontDestroyOnLoad(this.gameObject);
			_canvasGroup = GetComponent<CanvasGroup>();
		}

		public void Update()
		{
			// Rebuilt from native code (token 0x0600028A, RVA 0x577FD18)
			bool num;
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 0) {
				if (_canvasGroup.alpha == 0) return;
				_canvasGroup.alpha = 0;
				num = false;
			} else {
				if (_canvasGroup.alpha == 1f) return;
				_canvasGroup.alpha = 1f;
				num = true;
			}
			_canvasGroup.interactable = num;
		}

		public void BackToHub()
		{
			// Rebuilt from native code (token 0x0600028B, RVA 0x577FE14)
			PhotonNetwork.Disconnect();
			UnityEngine.SceneManagement.SceneManager.LoadScene(0);
		}
	}
}
