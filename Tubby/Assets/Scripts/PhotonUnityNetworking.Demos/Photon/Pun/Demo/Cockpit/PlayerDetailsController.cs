using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class PlayerDetailsController : MonoBehaviourPunCallbacks
	{
		[CompilerGenerated]
		private sealed class _003CUpdateUIPing_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PlayerDetailsController _003C_003E4__this;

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
			public _003CUpdateUIPing_003Ed__25(int _003C_003E1__state)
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

		public GameObject ContentPanel;

		public PropertyCell PropertyCellPrototype;

		public Text UpdateStatusText;

		public Transform BuiltInPropertiesPanel;

		public Transform PlayerNumberingExtensionPanel;

		public Transform ScoreExtensionPanel;

		public Transform TeamExtensionPanel;

		public Transform TurnExtensionPanel;

		public Transform CustomPropertiesPanel;

		public GameObject MasterClientToolBar;

		public GameObject NotInRoomLabel;

		private Dictionary<string, PropertyCell> builtInPropsCellList;

		private Player _player;

		private void Awake()
		{
			// Rebuilt from native code (token 0x060000C6, RVA 0x576DE4C)
			PropertyCellPrototype.gameObject.SetActive(false);
		}

		public override void OnEnable()
		{
			// Rebuilt from native code (token 0x060000C7, RVA 0x576DE78)
			base.OnEnable();
			UpdateStatusText.text = string.Empty;
			NotInRoomLabel.SetActive(false);
			Photon.Pun.UtilityScripts.PlayerNumbering.OnPlayerNumberingChanged += OnPlayerNumberingChanged;
		}

		public override void OnDisable()
		{
			// Rebuilt from native code (token 0x060000C8, RVA 0x576DF40)
			base.OnDisable();
			Photon.Pun.UtilityScripts.PlayerNumbering.OnPlayerNumberingChanged -= OnPlayerNumberingChanged;
		}

		public void SetPlayerTarget(Player player)
		{
		}

		private void AddProperty(string property, string value, Transform parent)
		{
			// Rebuilt from native code (token 0x060000CA, RVA 0x576E554)
			var spawned = Instantiate(PropertyCellPrototype);
			builtInPropsCellList.Add(property, spawned);
			spawned.transform.SetParent(parent, false);
			spawned.gameObject.SetActive(true);
			spawned.AddToList(property, value, false);
		}

		private string ParseKey(object key)
		{
			return null;
		}

		public void KickOutPlayer()
		{
			// Rebuilt from native code (token 0x060000CC, RVA 0x576E760)
			PhotonNetwork.CloseConnection(_player);
		}

		public void SetAsMaster()
		{
			// Rebuilt from native code (token 0x060000CD, RVA 0x576E7BC)
			PhotonNetwork.SetMasterClient(_player);
		}

		public override void OnPlayerLeftRoom(Player otherPlayer)
		{
			// Rebuilt from native code (token 0x060000CE, RVA 0x576E818)
			NotInRoomLabel.SetActive(_player == otherPlayer);
			ContentPanel.SetActive(_player != otherPlayer);
		}

		public override void OnMasterClientSwitched(Player newMasterClient)
		{
			// Rebuilt from native code (token 0x060000CF, RVA 0x576E86C)
			MasterClientToolBar.SetActive(_player == newMasterClient);
		}

		public override void OnPlayerPropertiesUpdate(Player target, ExitGames.Client.Photon.Hashtable changedProps)
		{
		}

		private void OnPlayerNumberingChanged()
		{
			// Rebuilt from native code (token 0x060000D1, RVA 0x576EBBC)
			if (_player == null) return;
			var propertyCell = builtInPropsCellList["Player Number"];
			var playerNumber = Photon.Pun.UtilityScripts.PlayerNumberingExtensions.GetPlayerNumber(_player);
			propertyCell.UpdateInfo("#" + playerNumber.ToString("00"));
		}

		[IteratorStateMachine(typeof(_003CUpdateUIPing_003Ed__25))]
		private IEnumerator UpdateUIPing()
		{
			// Rebuilt from native code (token 0x060000D2, RVA 0x576ECB0)
			// Iterator rebuilt from _UpdateUIPing_d__25.MoveNext.
			this.UpdateStatusText.text = "Updated";
			yield return new WaitForSeconds(1f);
			this.UpdateStatusText.text = string.Empty;
		}

		public void ResetList()
		{
			// Rebuilt from native code (token 0x060000D3, RVA 0x576DFCC)
			foreach (var current in builtInPropsCellList) {
				var value2 = current.Value;
				if (value2 == null) {
					continue;
				}
				UnityEngine.Object.Destroy(value2.gameObject);
			}
			builtInPropsCellList = new Dictionary<string, PropertyCell>();
		}

		private ExitGames.Client.Photon.Hashtable GetAllPlayerBuiltIntProperties()
		{
			// Rebuilt from native code (token 0x060000D4, RVA 0x576E1CC)
			string userId;
			string nickName;
			var hashtable = new ExitGames.Client.Photon.Hashtable();
			if (_player != null) {
				hashtable["ID"] = (object)_player.ActorNumber;
				if (_player.UserId != null) {
					userId = _player.UserId;
				} else {
					userId = string.Empty;
				}
				hashtable[(byte)0xFD] = userId;
				if (_player.NickName != null) {
					nickName = _player.NickName;
				} else {
					nickName = string.Empty;
				}
				hashtable["NickName"] = nickName;
				hashtable["IsLocal"] = (object)_player.IsLocal;
				hashtable[(byte)0xFE] = (object)_player.IsInactive;
				hashtable["IsMasterClient"] = (object)_player.IsMasterClient;
			}
			UnityEngine.Debug.Log(Photon.Realtime.Extensions.ToStringFull(hashtable));
			return hashtable;
		}

		public PlayerDetailsController()
		{
			// Rebuilt from native code (token 0x060000D5, RVA 0x576ED44)
			builtInPropsCellList = new Dictionary<string, PropertyCell>();
		}
	}
}
