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
	public class PlayerListCell : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CAdd_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PlayerListCell _003C_003E4__this;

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
			public _003CAdd_003Ed__16(int _003C_003E1__state)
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
		private sealed class _003CRemove_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PlayerListCell _003C_003E4__this;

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
			public _003CRemove_003Ed__17(int _003C_003E1__state)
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

		public PlayerListView ListManager;

		public Text NumberText;

		public Text NameText;

		public Image ActiveFlag;

		public Color InactiveColor;

		public Color ActiveColor;

		public Text isLocalText;

		public Image isMasterFlag;

		public LayoutElement LayoutElement;

		private Player _player;

		public bool isInactiveCache;

		public void RefreshInfo(ExitGames.Client.Photon.Hashtable changedProps)
		{
			// Rebuilt from native code (token 0x060000F5, RVA 0x576F9FC)
			UpdateInfo();
		}

		public void AddToList(Player info, bool animate = false)
		{
			// Rebuilt from native code (token 0x060000F6, RVA 0x576FC40)
			_player = info;
			UpdateInfo();
			if (!animate) {
				LayoutElement.minHeight = 30f; return;
			}
			StartCoroutine("Add");
		}

		public void RemoveFromList()
		{
			// Rebuilt from native code (token 0x060000F7, RVA 0x576FCE4)
			StartCoroutine("Remove");
		}

		public void OnClick()
		{
			// Rebuilt from native code (token 0x060000F8, RVA 0x576FD30)
			ListManager.PlayerDetailManager.SetPlayerTarget(_player);
		}

		internal void UpdateInfo()
		{
			// Rebuilt from native code (token 0x060000F9, RVA 0x576FA00)
			if (String.IsNullOrEmpty(_player.NickName)) {
				var actorNumber = _player.ActorNumber;
				NameText.text = actorNumber.ToString();
			}
			var playerNumber = Photon.Pun.UtilityScripts.PlayerNumberingExtensions.GetPlayerNumber(_player);
			NumberText.text = "#" + playerNumber.ToString("00");
			NameText.text = _player.NickName;
			float b;
			float a;
			float r;
			float g;
			if (!_player.IsInactive) {
				b = ActiveColor.b;
				a = ActiveColor.a;
				r = ActiveColor.r;
				g = ActiveColor.g;
			} else {
				b = InactiveColor.b;
				a = InactiveColor.a;
				r = InactiveColor.r;
				g = InactiveColor.g;
			}
			ActiveFlag.color = new Color(r, g, b, a);
			isLocalText.gameObject.SetActive(_player.IsLocal);
			isMasterFlag.gameObject.SetActive(_player.IsMasterClient);
			if (playerNumber < 0) return;
			if (this.transform.GetSiblingIndex() == playerNumber) return;
			this.transform.SetSiblingIndex(playerNumber + 1);
		}

		[IteratorStateMachine(typeof(_003CAdd_003Ed__16))]
		private IEnumerator Add()
		{
			// Rebuilt from native code (token 0x060000FA, RVA 0x576FD6C)
			// Iterator rebuilt from _Add_d__16.MoveNext.
			this.isInactiveCache = false;
			this.LayoutElement.minHeight = 0;
			while (this.LayoutElement.minHeight != 30f) {
				var minHeight = this.LayoutElement.minHeight;
				this.LayoutElement.minHeight = (!(Mathf.Abs(30f - minHeight) <= 2f) ? minHeight + (!(30f - minHeight >= 0) ? -2f : 2f) : 30f);
				yield return new WaitForEndOfFrame();
			}
		}

		[IteratorStateMachine(typeof(_003CRemove_003Ed__17))]
		private IEnumerator Remove()
		{
			// Rebuilt from native code (token 0x060000FB, RVA 0x576FE00)
			// Iterator rebuilt from _Remove_d__17.MoveNext.
			while (this.LayoutElement.minHeight != 0) {
				var minHeight = this.LayoutElement.minHeight;
				this.LayoutElement.minHeight = (!(Mathf.Abs(0 - minHeight) <= 2f) ? minHeight + (!(0 - minHeight >= 0) ? -2f : 2f) : 0);
				yield return new WaitForEndOfFrame();
			}
			UnityEngine.Object.Destroy(this.gameObject);
		}
	}
}
