using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Photon.Pun.Demo.SlotRacer.Utils;
using UnityEngine;

namespace Photon.Pun.Demo.SlotRacer
{
	[RequireComponent(typeof(SplineWalker))]
	public class PlayerControl : MonoBehaviourPun, IPunObservable
	{
		[CompilerGenerated]
		private sealed class _003CStart_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PlayerControl _003C_003E4__this;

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
			public _003CStart_003Ed__12(int _003C_003E1__state)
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

		public GameObject[] CarPrefabs;

		public float MaximumSpeed;

		public float Drag;

		private float CurrentSpeed;

		private float CurrentDistance;

		private GameObject CarInstance;

		private SplineWalker SplineWalker;

		private bool m_firstTake;

		private float m_input;

		void IPunObservable.OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
		{
			// Rebuilt from native code (token 0x0600020C, RVA 0x57795F0)
			if (!stream.IsWriting) {
				if (m_firstTake) {
					m_firstTake = false;
				}
				CurrentDistance = (float)stream.ReceiveNext();
				CurrentSpeed = (float)stream.ReceiveNext();
				m_input = (float)stream.ReceiveNext();
				return;
			}
			stream.SendNext((object)CurrentDistance);
			stream.SendNext((object)CurrentSpeed);
			stream.SendNext((object)m_input);
		}

		private void SetupCarOnTrack(int gridStartIndex)
		{
			// Rebuilt from native code (token 0x0600020D, RVA 0x5779750)
			SplineWalker.spline = SlotLanes.Instance.GridPositions[(int)gridStartIndex].Spline;
			SplineWalker.currentDistance = SlotLanes.Instance.GridPositions[(int)gridStartIndex].currentDistance;
			SplineWalker.ExecutePositioning();
			CarInstance = Instantiate(CarPrefabs[(int)gridStartIndex], this.transform.position, this.transform.rotation);
			if (!this.photonView.IsMine) {
				CarInstance.SetActive(false);
			}
			if (!(PhotonNetwork.CurrentRoom.PlayerCount != 1)) {
				m_firstTake = false;
			}
			CarInstance.transform.SetParent(this.transform);
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600020E, RVA 0x5779AE8)
			SplineWalker = GetComponent<Photon.Pun.Demo.SlotRacer.Utils.SplineWalker>();
			m_firstTake = true;
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__12))]
		private IEnumerator Start()
		{
			// Rebuilt from native code (token 0x0600020F, RVA 0x5779B4C)
			// Iterator rebuilt from _Start_d__12.MoveNext.
			yield return new WaitUntil(() => (int)Photon.Pun.UtilityScripts.PlayerNumberingExtensions.GetPlayerNumber(this.photonView.Owner) >= 0);
			this.SetupCarOnTrack(Photon.Pun.UtilityScripts.PlayerNumberingExtensions.GetPlayerNumber(this.photonView.Owner));
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x06000210, RVA 0x5779BE0)
			Destroy(CarInstance);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000211, RVA 0x5779C3C)
			if (SplineWalker == null) return;
			if (CarInstance == null) return;
			float num;
			float num2;
			if (!this.photonView.IsMine) {
				if (m_input != 0) {
					num = CurrentSpeed;
				} else {
					var local = CurrentSpeed - Time.deltaTime * Drag;
					CurrentSpeed = local;
					num = local;
				}
				CurrentSpeed = (num < 0 ? 0 : (num > MaximumSpeed ? MaximumSpeed : num));
				SplineWalker.Speed = (num < 0 ? 0 : (num > MaximumSpeed ? MaximumSpeed : num));
				if (!(CurrentDistance == 0 || SplineWalker.currentDistance == CurrentDistance)) {
					SplineWalker.Speed = (num < 0 ? 0 : (num > MaximumSpeed ? MaximumSpeed : num)) + (CurrentDistance - SplineWalker.currentDistance) * Time.deltaTime * 50f;
				}
			} else {
				var axis = Input.GetAxis("Vertical");
				m_input = axis;
				if (axis != 0) {
					num2 = axis + CurrentSpeed;
				} else {
					num2 = CurrentSpeed - Time.deltaTime * Drag;
				}
				CurrentSpeed = (num2 < 0 ? 0 : (num2 > MaximumSpeed ? MaximumSpeed : num2));
				SplineWalker.Speed = (num2 < 0 ? 0 : (num2 > MaximumSpeed ? MaximumSpeed : num2));
				CurrentDistance = SplineWalker.currentDistance;
			}
			if (m_firstTake) return;
			if (!CarInstance.activeSelf) {
				CarInstance.SetActive(true);
				SplineWalker.Speed = CurrentSpeed;
				SplineWalker.currentDistance = CurrentDistance;
				SplineWalker.ExecutePositioning();
			}
		}

		public PlayerControl()
		{
			// Rebuilt from native code (token 0x06000212, RVA 0x5779E64)
			m_firstTake = true;
			MaximumSpeed = 20f; Drag = 5f;
		}
	}
}
