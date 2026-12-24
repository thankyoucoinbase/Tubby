using UnityEngine;
using UnityEngine.SceneManagement;

namespace Photon.Pun.Demo.PunBasics
{
	public class PlayerManager : MonoBehaviourPunCallbacks, IPunObservable
	{
		[Tooltip("The current Health of our player")]
		public float Health;

		[Tooltip("The local player instance. Use this to know if the local player is represented in the Scene")]
		public static GameObject LocalPlayerInstance;

		[Tooltip("The Player's UI GameObject Prefab")]
		[SerializeField]
		private GameObject playerUiPrefab;

		[Tooltip("The Beams GameObject to control")]
		[SerializeField]
		private GameObject beams;

		private bool IsFiring;

		private bool leavingRoom;

		public void Awake()
		{
			// Rebuilt from native code (token 0x060001F8, RVA 0x577848C)
			if (beams != null) {
				beams.SetActive(false);
			} else {
				Debug.LogError("<Color=Red><b>Missing</b></Color> Beams Reference.", this);
			}
			if (this.photonView.IsMine) {
				PlayerManager.LocalPlayerInstance = this.gameObject;
			}
			Object.DontDestroyOnLoad(this.gameObject);
		}

		public void Start()
		{
			// Rebuilt from native code (token 0x060001F9, RVA 0x57785D8)
			var cameraWork = this.gameObject.GetComponent<CameraWork>();
			if (cameraWork == null) {
				Debug.LogError("<Color=Red><b>Missing</b></Color> CameraWork Component on player Prefab.", this);
			} else if (this.photonView.IsMine) {
				cameraWork.OnStartFollowing();
			}
			if (playerUiPrefab == null) {
				Debug.LogWarning("<Color=Red><b>Missing</b></Color> PlayerUiPrefab reference on player Prefab.", this);
			} else {
				Instantiate(playerUiPrefab).SendMessage("SetTarget", this, SendMessageOptions.RequireReceiver);
			}
			SceneManager.sceneLoaded += OnSceneLoaded;
		}

		public override void OnDisable()
		{
			// Rebuilt from native code (token 0x060001FA, RVA 0x577881C)
			base.OnDisable();
			SceneManager.sceneLoaded -= OnSceneLoaded;
		}

		public void Update()
		{
			// Rebuilt from native code (token 0x060001FB, RVA 0x57788CC)
			if (this.photonView.IsMine) {
				ProcessInputs();
				if (!(!(Health <= 0) || leavingRoom)) {
					leavingRoom = PhotonNetwork.LeaveRoom(true);
				}
			}
			if (beams == null) return;
			if (IsFiring != beams.activeInHierarchy) {
				beams.SetActive(IsFiring);
			}
		}

		public override void OnLeftRoom()
		{
			// Rebuilt from native code (token 0x060001FC, RVA 0x5778A98)
			leavingRoom = false;
		}

		public void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x060001FD, RVA 0x5778AA0)
			if (!this.photonView.IsMine) return;
			if (!other.name.Contains("Beam")) return;
			Health = Health + -0.1f;
		}

		public void OnTriggerStay(Collider other)
		{
			// Rebuilt from native code (token 0x060001FE, RVA 0x5778B38)
			if (!this.photonView.IsMine) return;
			if (!other.name.Contains("Beam")) return;
			Health = Health + Time.deltaTime * -0.1f;
		}

		private void CalledOnLevelWasLoaded(int level)
		{
			// Rebuilt from native code (token 0x060001FF, RVA 0x5778BE4)
			if (!Physics.Raycast(this.transform.position, -Vector3.up, 5f)) {
				this.transform.position = new Vector3(0, 5f, 0);
			}
			Instantiate(playerUiPrefab).SendMessage("SetTarget", this, SendMessageOptions.RequireReceiver);
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode loadingMode)
		{
			// Rebuilt from native code (token 0x06000200, RVA 0x5778D74)
			var buildIndex = scene.buildIndex;
			CalledOnLevelWasLoaded(default(int));
		}

		private void ProcessInputs()
		{
			// Rebuilt from native code (token 0x06000201, RVA 0x57789E0)
			if (Input.GetButtonDown("Fire1")) {
				UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();
				if (!IsFiring) {
					IsFiring = true;
				}
			}
			if (!Input.GetButtonUp("Fire1")) return;
			if (!IsFiring) return;
			IsFiring = false;
		}

		public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x06000202, RVA 0x5778DA4)
			if (!stream.IsWriting) {
				IsFiring = (bool)stream.ReceiveNext();
				Health = (float)stream.ReceiveNext();
				return;
			}
			stream.SendNext((object)IsFiring);
			stream.SendNext((object)Health);
		}

		public PlayerManager()
		{
			// Rebuilt from native code (token 0x06000203, RVA 0x5778EA0)
			Health = 1f;
		}
	}
}
