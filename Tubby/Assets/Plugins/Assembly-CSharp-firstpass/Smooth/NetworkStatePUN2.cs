using System.IO;

namespace Smooth
{
	public class NetworkStatePUN2
	{
		public SmoothSyncPUN2 smoothSync;

		public StatePUN2 state;

		private byte positionMask;

		private byte rotationMask;

		private byte scaleMask;

		private byte velocityMask;

		private byte angularVelocityMask;

		private byte atPositionalRestMask;

		private byte atRotationalRestMask;

		public NetworkStatePUN2()
		{
		}

		public NetworkStatePUN2(SmoothSyncPUN2 smoothSyncScript)
		{
		}

		public void copyFromSmoothSync(SmoothSyncPUN2 smoothSyncScript)
		{
		}

		public void Serialize(BinaryWriter writer)
		{
		}

		public void Deserialize(BinaryReader reader, SmoothSyncPUN2 smoothSync)
		{
		}

		private byte encodeSyncInformation(bool sendPosition, bool sendRotation, bool sendScale, bool sendVelocity, bool sendAngularVelocity, bool atPositionalRest, bool atRotationalRest)
		{
			return 0;
		}

		private bool shouldSyncPosition(byte syncInformation)
		{
			return false;
		}

		private bool shouldSyncRotation(byte syncInformation)
		{
			return false;
		}

		private bool shouldSyncScale(byte syncInformation)
		{
			return false;
		}

		private bool shouldSyncVelocity(byte syncInformation)
		{
			return false;
		}

		private bool shouldSyncAngularVelocity(byte syncInformation)
		{
			return false;
		}

		private bool shouldBeAtPositionalRest(byte syncInformation)
		{
			return false;
		}

		private bool shouldBeAtRotationalRest(byte syncInformation)
		{
			return false;
		}
	}
}
