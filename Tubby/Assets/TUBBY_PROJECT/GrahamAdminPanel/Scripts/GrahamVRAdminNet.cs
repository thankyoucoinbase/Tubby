using ExitGames.Client.Photon;
using GrahamVR.Networking;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace GrahamVR.Admin
{
	public sealed class GrahamVRAdminNet : IOnEventCallback
	{
		public const byte EventCode = 187;

		private readonly GrahamVRAdminPanel panel;

		private Vector3 frozenRoot;

		private bool movementWasDisabled;

		public bool Frozen { get; private set; }

		public bool LocalIsModerator
		{
			get
			{
				// Rebuilt from native code (token 0x06001066, RVA 0x304776C)
				return PhotonNetwork.InRoom && IsModerator(PhotonNetwork.LocalPlayer);
			}
		}

		public bool LocalIsAdmin
		{
			get
			{
				// Rebuilt from native code (token 0x06001067, RVA 0x3047848)
				if (!UnityEngine.Application.isEditor || !panel.editorIsAdmin) {
					return GrahamVR.Networking.GrahamVRModPass.LocalIsModerator;
				}
				return true;
			}
		}

		public GrahamVRAdminNet(GrahamVRAdminPanel panel)
		{
			// Rebuilt from native code (token 0x06001063, RVA 0x304772C)
			this.panel = panel;
		}

		public void Enable()
		{
			// Rebuilt from native code (token 0x06001068, RVA 0x30478F0)
			Photon.Pun.PhotonNetwork.AddCallbackTarget(this);
		}

		public void Disable()
		{
			// Rebuilt from native code (token 0x06001069, RVA 0x3047948)
			Photon.Pun.PhotonNetwork.RemoveCallbackTarget(this);
			SetFrozen(false);
		}

		public bool IsModerator(Player player)
		{
			// Rebuilt from native code (token 0x0600106A, RVA 0x30477F0)
			return GrahamVR.Networking.GrahamVRModPass.IsModerator(player);
		}

		public bool Send(GrahamAdminModAction action, Player target, Vector3 position = default(Vector3))
		{
			// Rebuilt from native code (token 0x0600106B, RVA 0x3047A94)
			bool flag;
			if (target == null || !this.LocalIsModerator) {
				flag = false;
			} else if (!target.IsLocal) {
				var array = new object[] { (byte)action, position };
				var raiseEventOptions = new RaiseEventOptions();
				raiseEventOptions.TargetActors = new int[] { target.ActorNumber };
				flag = Photon.Pun.PhotonNetwork.RaiseEvent((byte)0xBB, array, raiseEventOptions, SendOptions.SendReliable);
			} else {
				Apply(action, position, target);
				flag = true;
			}
			return flag;
		}

		public void OnEvent(EventData photonEvent)
		{
			// Rebuilt from native code (token 0x0600106C, RVA 0x3048030)
			if (photonEvent.Code != EventCode)
			{
				return;
			}
			Player sender = PhotonNetwork.CurrentRoom != null ? PhotonNetwork.CurrentRoom.GetPlayer(photonEvent.Sender) : null;
			if (!IsModerator(sender))
			{
				Debug.LogWarning("[GrahamAdminPanel] Ignored a moderation request from " + (sender != null ? sender.NickName : "unknown") + " (not a moderator).");
				return;
			}
			if (GrahamVRModPass.IsAdmin(PhotonNetwork.LocalPlayer) && !GrahamVRModPass.IsAdmin(sender))
			{
				Debug.LogWarning("[GrahamAdminPanel] Ignored a moderation request from moderator " + sender.NickName + " (you outrank them).");
				return;
			}
			if (!(photonEvent.CustomData is object[] data) || data.Length < 1 || !(data[0] is byte action))
			{
				return;
			}
			Vector3 position = data.Length > 1 && data[1] is Vector3 at ? at : Vector3.zero;
			Apply((GrahamAdminModAction)action, position, sender);
		}

		public void SetFrozen(bool frozen)
		{
			// Rebuilt from native code (token 0x0600106D, RVA 0x30479AC)
			if (Frozen == frozen) return;
			var rig = panel.Rig;
			if (!frozen) {
				Frozen = false;
				if (rig == null) return;
			} else {
				if (rig == null) return;
				if (!rig.Refresh()) return;
				Frozen = true;
			}
			if (!rig.Valid) return;
			rig.gravityHolds = (int)((rig.gravityHolds & 0xFFFFFFFB) | (frozen ? 4 : 0));
			if (!frozen) {
				rig.MovementDisabled = movementWasDisabled;
				return;
			}
			movementWasDisabled = rig.MovementDisabled;
			rig.MovementDisabled = true;
			frozenRoot = rig.Root.position;
			GrahamVRAdminNet.StopBody(rig);
		}

		internal void Tick()
		{
			// Rebuilt from native code (token 0x0600106E, RVA 0x3048558)
			var rig = panel.Rig;
			if (rig == null || !Photon.Pun.PhotonNetwork.InRoom) {
				SetFrozen(false); return;
			}
			if (!rig.Refresh()) {
				SetFrozen(false); return;
			}
			var position = rig.Root.position;
			if (!((frozenRoot.z - position.z) * (frozenRoot.z - position.z) + ((frozenRoot.x - position.x) * (frozenRoot.x - position.x) + (frozenRoot.y - position.y) * (frozenRoot.y - position.y)) > 1e-06f)) {
				GrahamVRAdminNet.StopBody(rig); return;
			}
			rig.MoveBy(new Vector3(frozenRoot.x - position.x, frozenRoot.y - position.y, frozenRoot.z - position.z), false);
			GrahamVRAdminNet.StopBody(rig);
		}

		private void Apply(GrahamAdminModAction action, Vector3 position, Player sender)
		{
			// Rebuilt from native code (token 0x0600106F, RVA 0x3047D04)
			string name = sender != null ? sender.NickName : "a moderator";
			string message;
			switch (action)
			{
				case GrahamAdminModAction.Kick:
					SetFrozen(false);
					panel.Notify("Kicked from the room by " + name);
					if (PhotonNetwork.InRoom)
					{
						PhotonNetwork.LeaveRoom();
					}
					return;
				case GrahamAdminModAction.Freeze:
					SetFrozen(true);
					message = "Frozen by ";
					break;
				case GrahamAdminModAction.Unfreeze:
					SetFrozen(false);
					message = "Unfrozen by ";
					break;
				case GrahamAdminModAction.Bring:
				{
					var rig = panel.Rig;
					if (rig == null || !rig.Refresh())
					{
						return;
					}
					bool frozen = Frozen;
					SetFrozen(false);
					rig.TeleportHead(position);
					SetFrozen(frozen);
					message = "Teleported by ";
					break;
				}
				case GrahamAdminModAction.Warn:
					panel.Notify("Warning from moderator " + name);
					GrahamVRAdminInput.Haptic(GrahamAdminHand.Left, 0.8f, 0.4f);
					GrahamVRAdminInput.Haptic(GrahamAdminHand.Right, 0.8f, 0.4f);
					return;
				case GrahamAdminModAction.Respawn:
				{
					var rig = panel.Rig;
					if (rig == null || !rig.Refresh())
					{
						return;
					}
					bool frozen = Frozen;
					SetFrozen(false);
					rig.TeleportRoot(rig.Default.spawnPosition);
					SetFrozen(frozen);
					message = "Sent to spawn by ";
					break;
				}
				default:
					return;
			}
			panel.Notify(message + name);
		}

		private static void StopBody(GrahamVRAdminRig rig)
		{
			// Rebuilt from native code (token 0x06001070, RVA 0x30484FC)
			rig.SetVelocity(Vector3.zero);
		}
	}
}
