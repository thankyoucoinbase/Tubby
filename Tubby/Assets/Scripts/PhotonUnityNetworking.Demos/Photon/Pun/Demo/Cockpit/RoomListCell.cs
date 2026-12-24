using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class RoomListCell : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CAnimateAddition_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RoomListCell _003C_003E4__this;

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
			public _003CAnimateAddition_003Ed__11(int _003C_003E1__state)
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
		private sealed class _003CAnimateRemove_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RoomListCell _003C_003E4__this;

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
			public _003CAnimateRemove_003Ed__12(int _003C_003E1__state)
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

		public RoomListView ListManager;

		public Text RoomNameText;

		public Text PlayerCountText;

		public Text OpenText;

		public CanvasGroup JoinButtonCanvasGroup;

		public LayoutElement LayoutElement;

		public RoomInfo info;

		public void RefreshInfo(RoomInfo info)
		{
			// Rebuilt from native code (token 0x06000149, RVA 0x5771CF0)
			this.info = info;
			RoomNameText.text = info.Name;
			var text = PlayerCountText;
			var playerCount = info.PlayerCount;
			var text2 = playerCount.ToString();
			playerCount = info.MaxPlayers;
			text.text = text2 + "/" + playerCount.ToString();
			float num;
			if (!info.IsOpen) {
				OpenText.text = "Closed";
				OpenText.color = new Color(1f, 0, 0, 1f);
				JoinButtonCanvasGroup.blocksRaycasts = false;
				num = 0;
			} else {
				OpenText.text = "Open";
				OpenText.color = new Color(0, 1f, 0, 1f);
				JoinButtonCanvasGroup.blocksRaycasts = true;
				num = 1f;
			}
			JoinButtonCanvasGroup.alpha = num;
		}

		public void OnJoinRoomButtonClick()
		{
			// Rebuilt from native code (token 0x0600014A, RVA 0x5771EE0)
			ListManager.OnRoomCellJoinButtonClick(info.Name);
		}

		public void AddToList(RoomInfo info, bool animate = false)
		{
			// Rebuilt from native code (token 0x0600014B, RVA 0x5771F5C)
			RefreshInfo(info);
			if (!animate) {
				LayoutElement.minHeight = 30f; return;
			}
			StartCoroutine("AnimateAddition");
		}

		public void RemoveFromList()
		{
			// Rebuilt from native code (token 0x0600014C, RVA 0x5771FF4)
			StartCoroutine("AnimateRemove");
		}

		[IteratorStateMachine(typeof(_003CAnimateAddition_003Ed__11))]
		private IEnumerator AnimateAddition()
		{
			// Rebuilt from native code (token 0x0600014D, RVA 0x5772040)
			// Iterator rebuilt from _AnimateAddition_d__11.MoveNext.
			this.LayoutElement.minHeight = 0;
			while (this.LayoutElement.minHeight != 30f) {
				var minHeight = this.LayoutElement.minHeight;
				this.LayoutElement.minHeight = (!(Mathf.Abs(30f - minHeight) <= 2f) ? minHeight + (!(30f - minHeight >= 0) ? -2f : 2f) : 30f);
				yield return new WaitForEndOfFrame();
			}
		}

		[IteratorStateMachine(typeof(_003CAnimateRemove_003Ed__12))]
		private IEnumerator AnimateRemove()
		{
			// Rebuilt from native code (token 0x0600014E, RVA 0x57720D4)
			// Iterator rebuilt from _AnimateRemove_d__12.MoveNext.
			while (this.LayoutElement.minHeight != 0) {
				var minHeight = this.LayoutElement.minHeight;
				this.LayoutElement.minHeight = (!(Mathf.Abs(0 - minHeight) <= 2f) ? minHeight + (!(0 - minHeight >= 0) ? -2f : 2f) : 0);
				yield return new WaitForEndOfFrame();
			}
			UnityEngine.Object.Destroy(this.gameObject);
		}
	}
}
