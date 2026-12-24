using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR.Admin
{
	public static class GrahamVRAdminInput
	{
		public static readonly string[] ButtonNames;

		public static readonly string[] HandNames;

		private static InputDevice left;

		private static InputDevice right;

		private static float nextLookup;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			// Rebuilt from native code (token 0x06001039, RVA 0x3046510)
			left = default(InputDevice);
			right = default(InputDevice);
			nextLookup = 0f;
		}

		public static InputDevice Device(GrahamAdminHand hand)
		{
			// Rebuilt from native code (token 0x0600103A, RVA 0x3046578)
			if ((!left.isValid || !right.isValid) && Time.unscaledTime >= nextLookup)
			{
				nextLookup = Time.unscaledTime + 1f;
				if (!left.isValid)
				{
					left = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
				}
				if (!right.isValid)
				{
					right = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
				}
			}
			return hand == GrahamAdminHand.Left ? left : right;
		}

		public static bool Get(GrahamAdminButton button)
		{
			// Rebuilt from native code (token 0x0600103B, RVA 0x304675C)
			switch (button)
			{
				case GrahamAdminButton.LeftMenu:
					return Bool(GrahamAdminHand.Left, CommonUsages.menuButton);
				case GrahamAdminButton.LeftPrimaryX:
					return Bool(GrahamAdminHand.Left, CommonUsages.primaryButton);
				case GrahamAdminButton.LeftSecondaryY:
					return Bool(GrahamAdminHand.Left, CommonUsages.secondaryButton);
				case GrahamAdminButton.LeftStickClick:
					return Bool(GrahamAdminHand.Left, CommonUsages.primary2DAxisClick);
				case GrahamAdminButton.LeftTrigger:
					return Trigger(GrahamAdminHand.Left) > 0.6f;
				case GrahamAdminButton.LeftGrip:
					return Grip(GrahamAdminHand.Left) > 0.6f;
				case GrahamAdminButton.RightPrimaryA:
					return Bool(GrahamAdminHand.Right, CommonUsages.primaryButton);
				case GrahamAdminButton.RightSecondaryB:
					return Bool(GrahamAdminHand.Right, CommonUsages.secondaryButton);
				case GrahamAdminButton.RightStickClick:
					return Bool(GrahamAdminHand.Right, CommonUsages.primary2DAxisClick);
				case GrahamAdminButton.RightTrigger:
					return Trigger(GrahamAdminHand.Right) > 0.6f;
				case GrahamAdminButton.RightGrip:
					return Grip(GrahamAdminHand.Right) > 0.6f;
				default:
					return false;
			}
		}

		public static float Trigger(GrahamAdminHand hand)
		{
			// Rebuilt from native code (token 0x0600103C, RVA 0x3046AE4)
			var num = 0f;
			return (GrahamVRAdminInput.Device(hand).TryGetFeatureValue(UnityEngine.XR.CommonUsages.trigger, out num) ? num : 0);
		}

		public static float Grip(GrahamAdminHand hand)
		{
			// Rebuilt from native code (token 0x0600103D, RVA 0x3046BA4)
			var num = 0f;
			return (GrahamVRAdminInput.Device(hand).TryGetFeatureValue(UnityEngine.XR.CommonUsages.grip, out num) ? num : 0);
		}

		public static Vector2 Stick(GrahamAdminHand hand)
		{
			// Rebuilt from native code (token 0x0600103E, RVA 0x3046C64)
			return Device(hand).TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 value) ? value : Vector2.zero;
		}

		public static bool StickClick(GrahamAdminHand hand)
		{
			// Rebuilt from native code (token 0x0600103F, RVA 0x3046D50)
			return GrahamVRAdminInput.Bool(hand, UnityEngine.XR.CommonUsages.primary2DAxisClick);
		}

		public static void Haptic(GrahamAdminHand hand, float amplitude, float seconds)
		{
			// Rebuilt from native code (token 0x06001040, RVA 0x3046DDC)
			var inputDevice = GrahamVRAdminInput.Device(hand);
			if (!inputDevice.isValid) return;
			inputDevice.SendHapticImpulse(0, (amplitude < 0 ? 0 : (amplitude > 1f ? 1f : amplitude)), seconds);
		}

		public static GrahamAdminHand Other(GrahamAdminHand hand)
		{
			// Rebuilt from native code (token 0x06001041, RVA 0x3046E90)
			return hand == GrahamAdminHand.Left ? GrahamAdminHand.Right : GrahamAdminHand.Left;
		}

		private static bool Bool(GrahamAdminHand hand, InputFeatureUsage<bool> usage)
		{
			// Rebuilt from native code (token 0x06001042, RVA 0x3046A48)
			bool flag = false;
			return GrahamVRAdminInput.Device(hand).TryGetFeatureValue(usage, out flag) & flag;
		}

		private static XRNode Node(GrahamAdminHand hand)
		{
			// Rebuilt from native code (token 0x06001043, RVA 0x3046E9C)
			return hand == GrahamAdminHand.Left ? XRNode.LeftHand : XRNode.RightHand;
		}

		static GrahamVRAdminInput()
		{
			// Rebuilt from native code (token 0x06001044, RVA 0x3046EAC)
			var array = new string[] { "None", "Left Menu", "Left X", "Left Y", "Left Stick Click", "Left Trigger", "Left Grip", "Right A", "Right B", "Right Stick Click", "Right Trigger", "Right Grip" };
			GrahamVRAdminInput.ButtonNames = array;
			GrahamVRAdminInput.HandNames = new string[] { "Left", "Right" };
		}
	}
}
