using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Photon.Pun.UtilityScripts;
using UnityEngine;

namespace Photon.Pun.Demo.Cockpit
{
	public class PunCockpitEmbed : MonoBehaviourPunCallbacks
	{
		[CompilerGenerated]
		private sealed class _003CStart_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PunCockpitEmbed _003C_003E4__this;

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
			public _003CStart_003Ed__6(int _003C_003E1__state)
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

		private string PunCockpit_scene;

		public bool EmbeddCockpit;

		public string CockpitGameTitle;

		public GameObject LoadingIndicator;

		public ConnectAndJoinRandom AutoConnect;

		private void Awake()
		{
			// Rebuilt from native code (token 0x060001B1, RVA 0x5775938)
			if (LoadingIndicator == null) return;
			LoadingIndicator.SetActive(false);
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__6))]
		private IEnumerator Start()
		{
			// Rebuilt from native code (token 0x060001B2, RVA 0x57759C0)
			// Iterator rebuilt from _Start_d__6.MoveNext.
			PunCockpit.EmbeddedGameTitle = this.CockpitGameTitle;
			PunCockpit.Embedded = this.EmbeddCockpit;
			UnityEngine.SceneManagement.SceneManager.LoadScene(this.PunCockpit_scene, UnityEngine.SceneManagement.LoadSceneMode.Additive);
			yield return new WaitForSeconds(1f);
			if (UnityEngine.SceneManagement.SceneManager.sceneCount != 1) {
				UnityEngine.Object.Destroy(this.AutoConnect);
			} else {
				this.AutoConnect.ConnectNow();
				if (this.LoadingIndicator != null) {
					this.LoadingIndicator.SetActive(true);
				}
			}
			yield return (object)0;
		}

		public override void OnJoinedRoom()
		{
			// Rebuilt from native code (token 0x060001B3, RVA 0x5775A54)
			if (LoadingIndicator != null) {
				LoadingIndicator.SetActive(false);
			}
			if (PunCockpit.Instance == null) return;
			PunCockpit.Instance.SwitchtoMinimalPanel();
		}

		public PunCockpitEmbed()
		{
			// Rebuilt from native code (token 0x060001B4, RVA 0x5775B58)
			PunCockpit_scene = "PunCockpit-Scene";
			EmbeddCockpit = true;
			CockpitGameTitle = "";
		}
	}
}
