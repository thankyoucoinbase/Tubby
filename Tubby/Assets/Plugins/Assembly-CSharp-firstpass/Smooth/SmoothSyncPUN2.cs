using System;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Smooth
{
	public class SmoothSyncPUN2 : MonoBehaviourPunCallbacks, IPunObservable, IOnPhotonViewOwnerChange, IPhotonViewCallback
	{
		public enum ExtrapolationMode
		{
			None = 0,
			Limited = 1,
			Unlimited = 2
		}

		public enum WhenToUpdateTransform
		{
			Update = 0,
			FixedUpdate = 1
		}

		public delegate bool validateStateDelegate(StatePUN2 receivedState, StatePUN2 latestVerifiedState);

		private enum RestState
		{
			AT_REST = 0,
			JUST_STARTED_MOVING = 1,
			MOVING = 2
		}

		public float interpolationBackTime;

		public ExtrapolationMode extrapolationMode;

		public bool useExtrapolationTimeLimit;

		public float extrapolationTimeLimit;

		public bool useExtrapolationDistanceLimit;

		public float extrapolationDistanceLimit;

		public float sendPositionThreshold;

		public float sendRotationThreshold;

		public float sendScaleThreshold;

		public float sendVelocityThreshold;

		public float sendAngularVelocityThreshold;

		public float receivedPositionThreshold;

		public float receivedRotationThreshold;

		public float snapPositionThreshold;

		public float snapRotationThreshold;

		public float snapScaleThreshold;

		[Range(0f, 1f)]
		public float positionLerpSpeed;

		[Range(0f, 1f)]
		public float rotationLerpSpeed;

		[Range(0f, 1f)]
		public float scaleLerpSpeed;

		[Range(0f, 5f)]
		public float timeCorrectionSpeed;

		public float snapTimeThreshold;

		public SyncMode syncPosition;

		public SyncMode syncRotation;

		public SyncMode syncScale;

		public SyncMode syncVelocity;

		public SyncMode syncAngularVelocity;

		public bool isPositionCompressed;

		public bool isRotationCompressed;

		public bool isScaleCompressed;

		public bool isVelocityCompressed;

		public bool isAngularVelocityCompressed;

		public bool automaticallyResetTime;

		private const int maxTimePower = 12;

		private readonly float maxLocalTime;

		private readonly float minTimePrecision;

		[NonSerialized]
		public int localTimeResetIndicator;

		public bool isSmoothingAuthorityChanges;

		public WhenToUpdateTransform whenToUpdateTransform;

		[NonSerialized]
		public validateStateDelegate validateStateMethod;

		private StatePUN2 latestValidatedState;

		public bool setVelocityInsteadOfPositionOnNonOwners;

		public bool useLocalTransformOnly;

		public float maxPositionDifferenceForVelocitySyncing;

		[NonSerialized]
		public StatePUN2[] stateBuffer;

		[NonSerialized]
		public int stateCount;

		[NonSerialized]
		public Rigidbody rb;

		[NonSerialized]
		public bool hasRigidbody;

		[NonSerialized]
		public Rigidbody2D rb2D;

		[NonSerialized]
		public bool hasRigidbody2D;

		private bool dontEasePosition;

		private bool dontEaseRotation;

		private bool dontEaseScale;

		private float firstReceivedMessageZeroTime;

		[NonSerialized]
		public float lastTimeStateWasSent;

		[NonSerialized]
		public Vector3 lastPositionWhenStateWasSent;

		[NonSerialized]
		public Quaternion lastRotationWhenStateWasSent;

		[NonSerialized]
		public Vector3 lastScaleWhenStateWasSent;

		[NonSerialized]
		public Vector3 lastVelocityWhenStateWasSent;

		[NonSerialized]
		public Vector3 lastAngularVelocityWhenStateWasSent;

		[NonSerialized]
		public GameObject realObjectToSync;

		[NonSerialized]
		public bool forceStateSend;

		[NonSerialized]
		public bool sendAtPositionalRestMessage;

		[NonSerialized]
		public bool sendAtRotationalRestMessage;

		[NonSerialized]
		public bool sendPosition;

		[NonSerialized]
		public bool sendRotation;

		[NonSerialized]
		public bool sendScale;

		[NonSerialized]
		public bool sendVelocity;

		[NonSerialized]
		public bool sendAngularVelocity;

		private StatePUN2 targetTempState;

		private NetworkStatePUN2 sendingTempState;

		[NonSerialized]
		public Vector3 latestReceivedVelocity;

		[NonSerialized]
		public Vector3 latestReceivedAngularVelocity;

		private float timeSpentExtrapolating;

		private bool extrapolatedLastFrame;

		private Vector3 positionLastAttemptedToSend;

		private bool changedPositionLastFrame;

		private Quaternion rotationLastAttemptedToSend;

		private bool changedRotationLastFrame;

		private int atRestThresholdCount;

		private int samePositionCount;

		private int sameRotationCount;

		private RestState restStatePosition;

		private RestState restStateRotation;

		private StatePUN2 latestEndStateUsed;

		private bool shouldSendNextPUNUpdate;

		private Vector3 latestTeleportedFromPosition;

		private Quaternion latestTeleportedFromRotation;

		private float latestAuthorityChangeTime;

		private int previousReceivedOwnerInt;

		public int ownerChangeIndicator;

		private bool triedToExtrapolateTooFar;

		private float lastTimeAttemptedToSend;

		private float _ownerTime;

		private float lastTimeOwnerTimeWasSet;

		public int receivedStatesCounter;

		public float localTime { get; private set; }

		public bool isSyncingXPosition => false;

		public bool isSyncingYPosition => false;

		public bool isSyncingZPosition => false;

		public bool isSyncingXRotation => false;

		public bool isSyncingYRotation => false;

		public bool isSyncingZRotation => false;

		public bool isSyncingXScale => false;

		public bool isSyncingYScale => false;

		public bool isSyncingZScale => false;

		public bool isSyncingXVelocity => false;

		public bool isSyncingYVelocity => false;

		public bool isSyncingZVelocity => false;

		public bool isSyncingXAngularVelocity => false;

		public bool isSyncingYAngularVelocity => false;

		public bool isSyncingZAngularVelocity => false;

		public float approximateNetworkTimeOnOwner
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public static bool validateState(StatePUN2 latestReceivedState, StatePUN2 latestValidatedState)
		{
			return false;
		}

		public void Awake()
		{
		}

		private void Update()
		{
		}

		private void FixedUpdate()
		{
		}

		private void SmoothSyncUpdate()
		{
		}

		public override void OnEnable()
		{
		}

		public override void OnDisable()
		{
		}

		public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
		}

		public void ResetLocalTime()
		{
		}

		public void OnRemoteTimeReset()
		{
		}

		public override void OnPlayerEnteredRoom(Player newPlayer)
		{
		}

		private void sendState()
		{
		}

		public void OnOwnerChange(Player newOwner, Player previousOwner)
		{
		}

		public void checkIfOwnerHasChanged(StatePUN2 newState)
		{
		}

		private void applyInterpolationOrExtrapolation()
		{
		}

		private void interpolate(float interpolationTime)
		{
		}

		private bool extrapolate(float interpolationTime)
		{
			return false;
		}

		private void shouldTeleport(StatePUN2 start, ref StatePUN2 end, float interpolationTime, ref float t)
		{
		}

		public Vector3 getPosition()
		{
			return default;
		}

		public Quaternion getRotation()
		{
			return default;
		}

		public Vector3 getScale()
		{
			return default;
		}

		public void setPosition(Vector3 position, bool isTeleporting)
		{
		}

		public void setRotation(Quaternion rotation, bool isTeleporting)
		{
		}

		public void setScale(Vector3 scale)
		{
		}

		private void resetFlags()
		{
		}

		private bool almostEqual(Vector3 v1, Vector3 v2, float precision)
		{
			return false;
		}

		public void addState(StatePUN2 state)
		{
		}

		public void stopEasing()
		{
		}

		public void clearBuffer()
		{
		}

		[PunRPC]
		public void RpcClearBuffer()
		{
		}

		public void teleport()
		{
		}

		public void teleportOwnedObjectFromOwner()
		{
		}

		public void teleportAnyObject(Vector3 newPosition, Quaternion newRotation, Vector3 newScale)
		{
		}

		[PunRPC]
		public void RpcNonServerOwnedTeleportFromServer(Vector3 newPosition, Vector3 newRotation, Vector3 newScale)
		{
		}

		[PunRPC]
		public void RpcTeleport(Vector3 position, Vector3 rotation, Vector3 scale, float tempOwnerTime)
		{
		}

		private void addTeleportState(StatePUN2 teleportState)
		{
		}

		public void forceStateSendNextOnPhotonSerializeView()
		{
		}

		public bool shouldSendPosition()
		{
			return false;
		}

		public bool shouldSendRotation()
		{
			return false;
		}

		public bool shouldSendScale()
		{
			return false;
		}

		public bool shouldSendVelocity()
		{
			return false;
		}

		public bool shouldSendAngularVelocity()
		{
			return false;
		}

		public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
		{
		}

		private void adjustOwnerTime()
		{
		}
	}
}
