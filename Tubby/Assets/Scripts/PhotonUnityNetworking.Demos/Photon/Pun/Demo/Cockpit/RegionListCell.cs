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
	public class RegionListCell : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CAnimateAddition_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RegionListCell _003C_003E4__this;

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
			public _003CAnimateAddition_003Ed__10(int _003C_003E1__state)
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
		private sealed class _003CAnimateRemove_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RegionListCell _003C_003E4__this;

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
			public _003CAnimateRemove_003Ed__11(int _003C_003E1__state)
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

		public RegionListView ListManager;

		public Text CodeText;

		public Text IpText;

		public Text PingText;

		public LayoutElement LayoutElement;

		private int _index;

		private Region info;

		public void RefreshInfo(Region info)
		{
			// Rebuilt from native code (token 0x06000133, RVA 0x57715CC)
			this.info = info;
			CodeText.text = this.info.Code;
			IpText.text = this.info.HostAndPort;
			var ping = this.info.Ping;
			PingText.text = ping.ToString() + "ms";
		}

		public void AddToList(Region info, int index)
		{
			// Rebuilt from native code (token 0x06000134, RVA 0x57716C4)
			RefreshInfo(info);
			_index = index;
			StartCoroutine("AnimateAddition");
		}

		public void RemoveFromList()
		{
			// Rebuilt from native code (token 0x06000135, RVA 0x5771730)
			StartCoroutine("AnimateRemove");
		}

		[IteratorStateMachine(typeof(_003CAnimateAddition_003Ed__10))]
		private IEnumerator AnimateAddition()
		{
			// Rebuilt from native code (token 0x06000136, RVA 0x577177C)
			this.LayoutElement.minHeight = 0;
			yield return new WaitForSeconds((float)this._index * 0.04f);
			if (this.LayoutElement.minHeight == 30f) {
				yield break;
			} else {
				var minHeight = this.LayoutElement.minHeight;
				this.LayoutElement.minHeight = (!(Mathf.Abs(30f - minHeight) <= 2f) ? minHeight + (!(30f - minHeight >= 0) ? -2f : 2f) : 30f);
				yield return new WaitForEndOfFrame();
				while (true) {
					if (this.LayoutElement.minHeight == 30f) {
						yield break;
					}
					minHeight = this.LayoutElement.minHeight;
					this.LayoutElement.minHeight = (!(Mathf.Abs(30f - minHeight) <= 2f) ? minHeight + (!(30f - minHeight >= 0) ? -2f : 2f) : 30f);
					yield return new WaitForEndOfFrame();
				}
			}
		}

		[IteratorStateMachine(typeof(_003CAnimateRemove_003Ed__11))]
		private IEnumerator AnimateRemove()
		{
			// Rebuilt from native code (token 0x06000137, RVA 0x5771810)
			// Iterator rebuilt from _AnimateRemove_d__11.MoveNext.
			while (this.LayoutElement.minHeight != 0) {
				var minHeight = this.LayoutElement.minHeight;
				this.LayoutElement.minHeight = (!(Mathf.Abs(0 - minHeight) <= 2f) ? minHeight + (!(0 - minHeight >= 0) ? -2f : 2f) : 0);
				yield return new WaitForEndOfFrame();
			}
			UnityEngine.Object.Destroy(this.gameObject);
		}
	}
}
