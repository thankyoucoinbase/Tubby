using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Asteroids
{
	public class AsteroidsGameManager : MonoBehaviourPunCallbacks
	{
		[CompilerGenerated]
		private sealed class _003CEndOfGame_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AsteroidsGameManager _003C_003E4__this;

			public string winner;

			public int score;

			private float _003Ctimer_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CEndOfGame_003Ed__8(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CSpawnAsteroid_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CSpawnAsteroid_003Ed__7(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public static AsteroidsGameManager Instance;

		public Text InfoText;

		public GameObject[] AsteroidPrefabs;

		public void Awake()
		{
			// Rebuilt from native code (token 0x06000295, RVA 0x57809DC)
			AsteroidsGameManager.Instance = this;
		}

		public override void OnEnable()
		{
			// Rebuilt from native code (token 0x06000296, RVA 0x5780A34)
			base.OnEnable();
			Photon.Pun.UtilityScripts.CountdownTimer.OnCountdownTimerHasExpired += OnCountdownTimerIsExpired;
		}

		public void Start()
		{
			// Rebuilt from native code (token 0x06000297, RVA 0x5780AC0)
			var hashtable = new ExitGames.Client.Photon.Hashtable();
			hashtable.Add("PlayerLoadedLevel", (object)true);
			PhotonNetwork.LocalPlayer.SetCustomProperties(hashtable, null, null);
		}

		public override void OnDisable()
		{
			// Rebuilt from native code (token 0x06000298, RVA 0x5780BB4)
			base.OnDisable();
			Photon.Pun.UtilityScripts.CountdownTimer.OnCountdownTimerHasExpired -= OnCountdownTimerIsExpired;
		}

		[IteratorStateMachine(typeof(_003CSpawnAsteroid_003Ed__7))]
		private IEnumerator SpawnAsteroid()
		{
			// Rebuilt from native code (token 0x06000299, RVA 0x5780C40)
			// Iterator rebuilt from _SpawnAsteroid_d__7.MoveNext.
			float num = default;
			float num2 = default;
			float x = default;
			float y = default;
			float z = default;
			float x_2 = default;
			float y_2 = default;
			float z_2 = default;
			while (true) {
				yield return new WaitForSeconds(UnityEngine.Random.Range(5f, 10f));
				var insideUnitCircle = UnityEngine.Random.insideUnitCircle;
				if (!(Mathf.Abs(insideUnitCircle.x) > Mathf.Abs(insideUnitCircle.y))) {
					var orthographicSize = Camera.main.orthographicSize;
					num = insideUnitCircle.x * Camera.main.orthographicSize * Camera.main.aspect;
					num2 = (!(insideUnitCircle.y >= 0) ? -orthographicSize : orthographicSize);
				} else {
					var orthographicSize2 = Camera.main.orthographicSize;
					num = (!(insideUnitCircle.x >= 0) ? -orthographicSize2 : orthographicSize2) * Camera.main.aspect;
					num2 = insideUnitCircle.y * Camera.main.orthographicSize;
				}
				if (!(Mathf.Sqrt(num * num + num2 * num2) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = num / Mathf.Sqrt(num * num + num2 * num2);
					y = 0f / Mathf.Sqrt(num * num + num2 * num2);
					z = num2 / Mathf.Sqrt(num * num + num2 * num2);
				}
				var local = (num2 + z * -0.1f) * (num2 + z * -0.1f) + ((num + x * -0.1f) * (num + x * -0.1f) + (0f + y * -0.1f) * (0f + y * -0.1f));
				if (!(Mathf.Sqrt(local) > 1e-05f)) {
					x_2 = Vector3.zero.x;
					y_2 = Vector3.zero.y;
					z_2 = Vector3.zero.z;
				} else {
					x_2 = (num + x * -0.1f) / Mathf.Sqrt(local);
					y_2 = (0f + y * -0.1f) / Mathf.Sqrt(local);
					z_2 = (num2 + z * -0.1f) / Mathf.Sqrt(local);
				}
				var insideUnitSphere = UnityEngine.Random.insideUnitSphere;
				var num3 = UnityEngine.Random.Range(500f, 1500f);
				var array = new object[] { (object)new Vector3(x_2 * -1000f, y_2 * -1000f, z_2 * -1000f), (object)new Vector3(insideUnitSphere.x * num3, insideUnitSphere.y * num3, insideUnitSphere.z * num3), true };
				var quaternion = Quaternion.Euler(UnityEngine.Random.value * 360f, UnityEngine.Random.value * 360f, UnityEngine.Random.value * 360f);
				var gameObject = PhotonNetwork.InstantiateRoomObject("BigAsteroid", new Vector3(num + x * -0.1f, 0f + y * -0.1f, num2 + z * -0.1f), quaternion, (byte)0, array);
			}
		}

		[IteratorStateMachine(typeof(_003CEndOfGame_003Ed__8))]
		private IEnumerator EndOfGame(string winner, int score)
		{
			// Rebuilt from native code (token 0x0600029A, RVA 0x5780CC0)
			// Iterator rebuilt from _EndOfGame_d__8.MoveNext.
			var timer = 5f;
			while (true) {
				this.InfoText.text = String.Format("Player {0} won with {1} points.\n\n\nReturning to login screen in {2} seconds.", winner, score, timer.ToString("n2"));
				yield return new WaitForEndOfFrame();
				var deltaTime = Time.deltaTime;
				var local = timer - deltaTime;
				timer = timer - deltaTime;
				if (!(local > 0)) {
					PhotonNetwork.LeaveRoom(true);
					yield break;
				}
			}
		}

		public override void OnDisconnected(DisconnectCause cause)
		{
			// Rebuilt from native code (token 0x0600029B, RVA 0x5780D78)
			UnityEngine.SceneManagement.SceneManager.LoadScene("DemoAsteroids-LobbyScene");
		}

		public override void OnLeftRoom()
		{
			// Rebuilt from native code (token 0x0600029C, RVA 0x5780DE0)
			PhotonNetwork.Disconnect();
		}

		public override void OnMasterClientSwitched(Player newMasterClient)
		{
			// Rebuilt from native code (token 0x0600029D, RVA 0x5780E30)
			if (PhotonNetwork.LocalPlayer.ActorNumber != newMasterClient.ActorNumber) return;
			StartCoroutine(SpawnAsteroid());
		}

		public override void OnPlayerLeftRoom(Player otherPlayer)
		{
			// Rebuilt from native code (token 0x0600029E, RVA 0x5780ED0)
			CheckEndOfGame();
		}

		public override void OnPlayerPropertiesUpdate(Player targetPlayer, ExitGames.Client.Photon.Hashtable changedProps)
		{
			// Rebuilt from native code (token 0x0600029F, RVA 0x57810F8)
			int num = 0;
			if (!changedProps.ContainsKey("PlayerLives")) {
				if (!PhotonNetwork.IsMasterClient) return;
				var tryGetStartTime = Photon.Pun.UtilityScripts.CountdownTimer.TryGetStartTime(out num);
				if (!changedProps.ContainsKey("PlayerLoadedLevel")) return;
				if (!CheckAllPlayerLoadedLevel()) {
					UnityEngine.Debug.Log("setting text waiting for players! ", InfoText);
					InfoText.text = "Waiting for other players...";
					return;
				}
				if (tryGetStartTime) return;
				Photon.Pun.UtilityScripts.CountdownTimer.SetStartTime();
				return;
			}
			CheckEndOfGame();
		}

		private void StartGame()
		{
			// Rebuilt from native code (token 0x060002A0, RVA 0x57813C4)
			UnityEngine.Debug.Log("StartGame!");
			var playerCount = PhotonNetwork.CurrentRoom.PlayerCount;
			var playerNumber = Photon.Pun.UtilityScripts.PlayerNumberingExtensions.GetPlayerNumber(PhotonNetwork.LocalPlayer);
			var num2 = 360f / (float)playerCount * (float)playerNumber * 0.017453292f;
			var sinResult = Mathf.Sin(num2);
			float num = Mathf.Cos(num2);
			var quaternion = Quaternion.Euler(0f, 360f / (float)playerCount * (float)playerNumber, 0f);
			var gameObject = PhotonNetwork.Instantiate("Spaceship", new Vector3(sinResult * 20f, 0, num * 20f), quaternion, (byte)0, null);
			if (!PhotonNetwork.IsMasterClient) return;
			StartCoroutine(SpawnAsteroid());
		}

		private bool CheckAllPlayerLoadedLevel()
		{
			return false;
		}

		private void CheckEndOfGame()
		{
		}

		private void OnCountdownTimerIsExpired()
		{
			// Rebuilt from native code (token 0x060002A3, RVA 0x5781570)
			StartGame();
		}
	}
}
