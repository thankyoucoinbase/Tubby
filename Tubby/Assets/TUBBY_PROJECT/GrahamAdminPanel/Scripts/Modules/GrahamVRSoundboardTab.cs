using ExitGames.Client.Photon;
using GrahamVR.Networking;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace GrahamVR.Admin.Modules
{
	public sealed class SoundboardModule : GrahamVRAdminModule, IOnEventCallback, IInRoomCallbacks
	{
		public const byte EventCode = 189;

		private const byte OpStop = 0;

		private const byte OpPlay = 1;

		private const byte OpVolume = 2;

		public const float HearRange = 20f;

		private AudioSource source;

		private AudioClip current;

		private int starterActor;

		private bool startedByMe;

		private float volume;

		private float sentVolume;

		private float nextVolumeSend;

		private bool loop;

		private bool share;

		private readonly GrahamVRAdminText progress;

		public override string Tab
		{
			get
			{
				// Rebuilt from native code (token 0x06001271, RVA 0x30851CC)
				return "Fun";
			}
		}

		public override string Name
		{
			get
			{
				// Rebuilt from native code (token 0x06001272, RVA 0x308520C)
				return "Soundboard";
			}
		}

		public override int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001273, RVA 0x308524C)
				return -1;
			}
		}

		public override string Description
		{
			get
			{
				// Rebuilt from native code (token 0x06001274, RVA 0x3085254)
				return "Plays a song out loud from you, heard within 20 m.";
			}
		}

		public override string Keywords
		{
			get
			{
				// Rebuilt from native code (token 0x06001275, RVA 0x3085294)
				return "music song sound audio play";
			}
		}

		private AudioClip[] Clips
		{
			get
			{
				// Rebuilt from native code (token 0x06001276, RVA 0x30852D4)
				return Panel.soundboardClips;
			}
		}

		protected override void OnInit()
		{
			// Rebuilt from native code (token 0x06001277, RVA 0x30852EC)
			Photon.Pun.PhotonNetwork.AddCallbackTarget(this);
		}

		public override void OnShutdown()
		{
			// Rebuilt from native code (token 0x06001278, RVA 0x3085344)
			Photon.Pun.PhotonNetwork.RemoveCallbackTarget(this);
			this.Ticking = false;
			if (source != null) {
				Object.Destroy(source.gameObject);
				source = null;
			}
			current = null;
		}

		public override void OnGUI(GrahamVRAdminGui gui)
		{
			// Rebuilt from native code (token 0x06001279, RVA 0x308544C)
			var soundboardClips = Panel.soundboardClips;
			if (soundboardClips == null || soundboardClips.Length == 0) {
				gui.TextDim("No songs. Add clips to Soundboard Clips on the GrahamAdminPanel prefab.");
				return;
			}
			bool flag;
			if (source == null || !source.isPlaying) {
				flag = false;
			} else {
				flag = current != null;
			}
			int num = 0;
			bool flag2;
			if (!(soundboardClips.Length < 1)) {
				var local = 0;
				while (true) {
					var audioClip = soundboardClips[(int)local];
					if (!(audioClip == null)) {
						var text = SoundboardModule.Title(audioClip) + "##sb" + num.ToString();
						if (!flag) {
							flag2 = false;
						} else {
							flag2 = current == audioClip;
						}
						if (gui.ToggleButton(text, flag2, 0)) {
							if (!flag || !(current == audioClip)) {
								PlayForAll(audioClip);
							} else {
								StopForAll();
							}
						}
					}
					var local2 = num + 1;
					num = local2;
					if (local2 < soundboardClips.Length) {
						local = local2;
						continue;
					}
					break;
				}
			}
			if (flag) {
				progress.Clear();
				SoundboardModule.AppendTime(progress, source.time);
				var grahamVRAdminText2 = progress.Append(" / ");
				SoundboardModule.AppendTime(progress, current.length);
				var time = source.time;
				var length = current.length;
				gui.ProgressBar(((time / (length < 0.01f ? 0.01f : length)) < 0 ? 0 : ((time / (length < 0.01f ? 0.01f : length)) > 1f ? 1f : time / (length < 0.01f ? 0.01f : length))), progress, 0);
				if (gui.Button("Stop##sb", 0)) {
					StopForAll();
				}
			}
			if (gui.Slider("Volume##sb", ref volume, 0, 1f, 2, null)) {
				if (source != null) {
					source.volume = volume;
				}
				this.Ticking = true;
			}
			var flag3 = gui.Toggle("Loop##sb", ref loop);
			var flag4 = gui.Toggle("Everyone hears it##sb", ref share);
			gui.TextDim((Photon.Pun.PhotonNetwork.InRoom ? "Comes from you. Heard within 20 m." : "Not in a room: only you hear it."));
		}

		private Transform Speaker()
		{
			// Rebuilt from native code (token 0x0600127A, RVA 0x3085E18)
			Transform head;
			var manager = GrahamVR.Networking.GrahamVRNetworkManager.Manager;
			if (manager == null) {
			} else {
				if (!startedByMe && starterActor >= 0) {
					var playerByActorId = manager.GetPlayerByActorId(starterActor);
					if (playerByActorId != null) {
						if (playerByActorId.Head != null) {
							head = playerByActorId.Head;
							return head;
						}
					}
				}
				if (manager.Head != null) {
					head = manager.Head;
					return head;
				}
			}
			if (Camera.main == null) {
				head = null;
				return head;
			}
			return Camera.main.transform;
		}

		private void FollowSpeaker()
		{
			// Rebuilt from native code (token 0x0600127B, RVA 0x3085FF8)
			Transform transform;
			if (source == null) {
				transform = null;
			} else {
				transform = Speaker();
			}
			if (transform == null) return;
			source.transform.position = transform.position;
		}

		public override void OnUpdate()
		{
			// Rebuilt from native code (token 0x0600127C, RVA 0x30860D4)
			FollowSpeaker();
			if (source == null || !source.isPlaying) {
				current = null;
				startedByMe = false;
				starterActor = -1;
				this.Ticking = false;
				return;
			}
			if (!startedByMe) return;
			if (!share) return;
			if (!Photon.Pun.PhotonNetwork.InRoom) return;
			if (Mathf.Abs(volume - sentVolume) < ((Mathf.Abs(sentVolume) > Mathf.Abs(volume) ? Mathf.Abs(sentVolume) : Mathf.Abs(volume)) * 1e-06f > (Mathf.Epsilon * 8f) ? (Mathf.Abs(sentVolume) > Mathf.Abs(volume) ? Mathf.Abs(sentVolume) : Mathf.Abs(volume)) * 1e-06f : Mathf.Epsilon * 8f)) return;
			if (!(Time.unscaledTime >= nextVolumeSend)) return;
			sentVolume = volume;
			nextVolumeSend = Time.unscaledTime + 0.2f;
			SoundboardModule.Raise(new object[] { (byte)2, volume }, null);
		}

		private void PlayForAll(AudioClip clip)
		{
			// Rebuilt from native code (token 0x0600127D, RVA 0x3085AE0)
			Play(clip, volume, loop, 0);
			startedByMe = true;
			int num;
			if (!Photon.Pun.PhotonNetwork.InRoom) {
				num = -1;
			} else {
				num = Photon.Pun.PhotonNetwork.LocalPlayer.ActorNumber;
			}
			starterActor = num;
			sentVolume = volume;
			if (!share) return;
			if (!Photon.Pun.PhotonNetwork.InRoom) return;
			SoundboardModule.Raise(new object[] { (byte)1, clip.name, volume, loop, 0f }, null);
		}

		private void StopForAll()
		{
			// Rebuilt from native code (token 0x0600127E, RVA 0x30859B0)
			if (!Photon.Pun.PhotonNetwork.InRoom) {
				StopLocal();
				return;
			}
			if (!share) {
				var flag = startedByMe;
				StopLocal();
				if (flag) {
					return;
				}
			} else {
				StopLocal();
			}
			SoundboardModule.Raise(new object[] { (byte)0 }, null);
		}

		private static void Raise(object[] data, int[] targets)
		{
			// Rebuilt from native code (token 0x0600127F, RVA 0x3086368)
			var raiseEventOptions = new RaiseEventOptions();
			if (targets == null) {
				raiseEventOptions.Receivers = ReceiverGroup.Others;
			} else {
				raiseEventOptions.TargetActors = targets;
			}
			Photon.Pun.PhotonNetwork.RaiseEvent((byte)0xBD, data, raiseEventOptions, SendOptions.SendReliable);
		}

		public void OnEvent(EventData photonEvent)
		{
			// Rebuilt from native code (token 0x06001280, RVA 0x3086788)
			if (photonEvent.Code != EventCode)
			{
				return;
			}
			var room = PhotonNetwork.CurrentRoom;
			if (room == null || !GrahamVRModPass.IsAdmin(room.GetPlayer(photonEvent.Sender)))
			{
				return;
			}
			if (!(photonEvent.CustomData is object[] data) || data.Length < 1 || !(data[0] is byte op))
			{
				return;
			}
			switch (op)
			{
				case OpVolume:
					if (data.Length >= 2 && data[1] is float newVolume && source != null && photonEvent.Sender == starterActor)
					{
						volume = Mathf.Clamp01(newVolume);
						source.volume = Mathf.Clamp01(newVolume);
					}
					break;
				case OpPlay:
					if (data.Length >= 5 && data[1] is string clipName && data[2] is float clipVolume && data[3] is bool looping && data[4] is float offset)
					{
						var clip = Find(clipName);
						if (clip == null)
						{
							return;
						}
						Play(clip, Mathf.Clamp01(clipVolume), looping, offset);
						startedByMe = false;
						starterActor = photonEvent.Sender;
						FollowSpeaker();
					}
					break;
				case OpStop:
					StopLocal();
					break;
			}
		}

		public void OnPlayerEnteredRoom(Player newPlayer)
		{
			// Rebuilt from native code (token 0x06001281, RVA 0x3086C30)
			if (!startedByMe) return;
			if (!share) return;
			if (current == null) return;
			if (source == null) return;
			if (newPlayer == null) return;
			if (!source.isPlaying) return;
			var array = new object[] { (byte)1, current.name, volume, source.loop, source.time };
			var array2 = new int[] { newPlayer.ActorNumber };
			SoundboardModule.Raise(array, array2);
		}

		public void OnPlayerLeftRoom(Player otherPlayer)
		{
			// Rebuilt from native code (token 0x06001282, RVA 0x3086F14)
			if (otherPlayer == null) return;
			if (startedByMe) return;
			if (otherPlayer.ActorNumber != starterActor) return;
			StopLocal();
		}

		public void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
		{
			// Rebuilt from native code (token 0x06001283, RVA 0x3086F38)

		}

		public void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
		{
			// Rebuilt from native code (token 0x06001284, RVA 0x3086F3C)

		}

		public void OnMasterClientSwitched(Player newMasterClient)
		{
			// Rebuilt from native code (token 0x06001285, RVA 0x3086F40)

		}

		private void Play(AudioClip clip, float vol, bool looping, float offset)
		{
			// Rebuilt from native code (token 0x06001286, RVA 0x308645C)
			if (source == null) {
				source = new GameObject("GrahamAdminPanel Soundboard").AddComponent<AudioSource>();
				source.playOnAwake = false;
				source.spatialBlend = 1f;
				source.rolloffMode = AudioRolloffMode.Linear;
				source.minDistance = 1.5f;
				source.maxDistance = 20f;
				source.spread = 60f;
				source.dopplerLevel = 0;
				source.ignoreListenerPause = true;
			}
			source.Stop();
			source.clip = clip;
			source.volume = vol;
			source.loop = looping;
			float num;
			if (!(clip.length > 0.1f)) {
				num = 0;
			} else {
				var length = clip.length;
				num = (offset < 0 ? 0 : (length + -0.1f < offset ? length + -0.1f : offset));
			}
			source.time = num;
			FollowSpeaker();
			source.Play();
			current = clip;
			volume = vol;
			this.Ticking = true;
		}

		private void StopLocal()
		{
			// Rebuilt from native code (token 0x06001287, RVA 0x30866F0)
			if (source != null) {
				source.Stop();
			}
			current = null;
			startedByMe = false;
			starterActor = -1;
		}

		private AudioClip Find(string name)
		{
			// Rebuilt from native code (token 0x06001288, RVA 0x3086B24)
			UnityEngine.AudioClip audioClip;
			var soundboardClips = Panel.soundboardClips;
			if (!(soundboardClips == null || soundboardClips.Length < 1)) {
				var local = 0;
				var num = soundboardClips.Length & 0xFFFFFFFF;
				while (true) {
					if (soundboardClips[local] != null) {
						if (soundboardClips[local].name == name) {
							audioClip = soundboardClips[local];
							return audioClip;
						}
					}
					if (local + 1 < (int)soundboardClips.Length) {
						local++;
						num = soundboardClips.Length;
						continue;
					}
					break;
				}
			}
			audioClip = null;
			return audioClip;
		}

		private static string Title(AudioClip clip)
		{
			// Rebuilt from native code (token 0x06001289, RVA 0x308591C)
			var name = clip.name;
			var num = name.IndexOf(" (prod", System.StringComparison.OrdinalIgnoreCase);
			if (num < 1) {
				return name;
			}
			return name.Substring(0, num);
		}

		private static void AppendTime(GrahamVRAdminText text, float seconds)
		{
			// Rebuilt from native code (token 0x0600128A, RVA 0x3085D88)
			int total = Mathf.Max(0, (int)seconds);
			int remainder = total % 60;
			text.Append(total / 60).Append(':');
			if (remainder < 10)
			{
				text.Append('0');
			}
			text.Append(remainder);
		}

		public SoundboardModule()
		{
			// Rebuilt from native code (token 0x0600128B, RVA 0x3086F44)
			starterActor = -1;
			share = true;
			volume = 0.6f; sentVolume = -1f;
			progress = new GrahamVRAdminText(32);
		}
	}
}
