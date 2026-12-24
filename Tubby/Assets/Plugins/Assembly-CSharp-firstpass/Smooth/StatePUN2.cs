using UnityEngine;

namespace Smooth
{
	public class StatePUN2
	{
		public float ownerTimestamp;

		public Vector3 position;

		public Quaternion rotation;

		public Vector3 scale;

		public Vector3 velocity;

		public Vector3 angularVelocity;

		public bool teleport;

		public bool atPositionalRest;

		public bool atRotationalRest;

		public float receivedOnServerTimestamp;

		public Vector3 reusableRotationVector;

		public bool serverShouldRelayPosition;

		public bool serverShouldRelayRotation;

		public bool serverShouldRelayScale;

		public bool serverShouldRelayVelocity;

		public bool serverShouldRelayAngularVelocity;

		public bool serverShouldRelayTeleport;

		public float receivedTimestamp;

		public int localTimeResetIndicator;

		public StatePUN2 copyFromState(StatePUN2 state)
		{
			return null;
		}

		public static StatePUN2 Lerp(StatePUN2 targetTempState, StatePUN2 start, StatePUN2 end, float t)
		{
			return null;
		}

		public void resetTheVariables()
		{
		}

		public void copyFromSmoothSync(SmoothSyncPUN2 smoothSyncScript)
		{
		}
	}
}
