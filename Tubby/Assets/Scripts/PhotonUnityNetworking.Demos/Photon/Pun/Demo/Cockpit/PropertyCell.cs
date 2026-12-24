using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Cockpit
{
	public class PropertyCell : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CAdd_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PropertyCell _003C_003E4__this;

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
			public _003CAdd_003Ed__8(int _003C_003E1__state)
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
		private sealed class _003CRemove_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PropertyCell _003C_003E4__this;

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
			public _003CRemove_003Ed__9(int _003C_003E1__state)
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
		private sealed class _003CUpdateUIPing_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PropertyCell _003C_003E4__this;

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
			public _003CUpdateUIPing_003Ed__7(int _003C_003E1__state)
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

		public Text PropertyText;

		public Text ValueText;

		public Image isUpdatedFlag;

		public LayoutElement LayoutElement;

		public void UpdateInfo(string value)
		{
			// Rebuilt from native code (token 0x0600011A, RVA 0x576EAC8)
			var flag = String.Equals(ValueText.text, value);
			ValueText.text = value;
			if (this == null) return;
			if (!(flag & this.isActiveAndEnabled)) return;
			StartCoroutine(UpdateUIPing());
		}

		public void AddToList(string property, string value, bool animate = false)
		{
			// Rebuilt from native code (token 0x0600011B, RVA 0x576E66C)
			PropertyText.text = property;
			if (!animate) {
				ValueText.text = value;
				isUpdatedFlag.gameObject.SetActive(false);
				LayoutElement.minHeight = 30f; return;
			}
			UpdateInfo(value);
			StartCoroutine("Add");
		}

		public void RemoveFromList()
		{
			// Rebuilt from native code (token 0x0600011C, RVA 0x5770FC0)
			StartCoroutine("Remove");
		}

		[IteratorStateMachine(typeof(_003CUpdateUIPing_003Ed__7))]
		private IEnumerator UpdateUIPing()
		{
			// Rebuilt from native code (token 0x0600011D, RVA 0x5770F54)
			// Iterator rebuilt from _UpdateUIPing_d__7.MoveNext.
			this.isUpdatedFlag.gameObject.SetActive(true);
			yield return new WaitForSeconds(1f);
			this.isUpdatedFlag.gameObject.SetActive(false);
		}

		[IteratorStateMachine(typeof(_003CAdd_003Ed__8))]
		private IEnumerator Add()
		{
			// Rebuilt from native code (token 0x0600011E, RVA 0x5771034)
			// Iterator rebuilt from _Add_d__8.MoveNext.
			this.LayoutElement.minHeight = 0;
			while (this.LayoutElement.minHeight != 30f) {
				var minHeight = this.LayoutElement.minHeight;
				this.LayoutElement.minHeight = (!(Mathf.Abs(30f - minHeight) <= 2f) ? minHeight + (!(30f - minHeight >= 0) ? -2f : 2f) : 30f);
				yield return new WaitForEndOfFrame();
			}
		}

		[IteratorStateMachine(typeof(_003CRemove_003Ed__9))]
		private IEnumerator Remove()
		{
			// Rebuilt from native code (token 0x0600011F, RVA 0x57710C8)
			// Iterator rebuilt from _Remove_d__9.MoveNext.
			while (this.LayoutElement.minHeight != 0) {
				var minHeight = this.LayoutElement.minHeight;
				this.LayoutElement.minHeight = (!(Mathf.Abs(0 - minHeight) <= 2f) ? minHeight + (!(0 - minHeight >= 0) ? -2f : 2f) : 0);
				yield return new WaitForEndOfFrame();
			}
			UnityEngine.Object.Destroy(this.gameObject);
		}
	}
}
