using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR
{
	public static class GrahamVRPCInput
	{
		public static readonly float[] trigger;

		public static readonly float[] grip;

		public static readonly bool[] primary;

		public static readonly bool[] secondary;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		public static void Clear()
		{
			// Rebuilt from native code (token 0x06000270, RVA 0x3115214)
			for (int local = 0; local < 2; local++) {
				var trigger2 = GrahamVRPCInput.trigger;
				GrahamVRPCInput.grip[local] = 0f;
				var secondary2 = GrahamVRPCInput.secondary;
				trigger2[local] = 0f;
				var primary2 = GrahamVRPCInput.primary;
				secondary2[local] = false;
				primary2[local] = false;
			}
		}

		private static int Index(XRNode node)
		{
			// Rebuilt from native code (token 0x06000271, RVA 0x31152F0)
			return (node != XRNode.LeftHand ? 1 : 0);
		}

		public static float Grip(XRNode node)
		{
			// Rebuilt from native code (token 0x06000272, RVA 0x31067D0)
			var num = 0f;
			var num2 = GrahamVRPCInput.grip[(uint)(node != XRNode.LeftHand ? 1 : 0)];
			var tryGetFeatureValue = InputDevices.GetDeviceAtXRNode(node).TryGetFeatureValue(UnityEngine.XR.CommonUsages.grip, out num);
			return (num2 > (tryGetFeatureValue ? num : 0) ? num2 : (tryGetFeatureValue ? num : 0));
		}

		public static float Trigger(XRNode node)
		{
			// Rebuilt from native code (token 0x06000273, RVA 0x3113D14)
			var num = 0f;
			var num2 = GrahamVRPCInput.trigger[(uint)(node != XRNode.LeftHand ? 1 : 0)];
			var tryGetFeatureValue = InputDevices.GetDeviceAtXRNode(node).TryGetFeatureValue(UnityEngine.XR.CommonUsages.trigger, out num);
			return (num2 > (tryGetFeatureValue ? num : 0) ? num2 : (tryGetFeatureValue ? num : 0));
		}

		public static bool Button(XRNode node, InputFeatureUsage<bool> usage)
		{
			// Rebuilt from native code (token 0x06000274, RVA 0x3113E24)
			bool flag;
			bool flag2 = false;
			var deviceAtXRNode = InputDevices.GetDeviceAtXRNode(node);
			if (!deviceAtXRNode.TryGetFeatureValue(usage, out flag2) || !flag2) {
				if (usage == UnityEngine.XR.CommonUsages.primaryButton || !(!(usage == UnityEngine.XR.CommonUsages.primaryTouch))) {
					flag = GrahamVRPCInput.primary[(uint)(node != XRNode.LeftHand ? 1 : 0)];
					return flag;
				}
				if (usage == UnityEngine.XR.CommonUsages.secondaryButton || !(!(usage == UnityEngine.XR.CommonUsages.secondaryTouch))) {
					flag = GrahamVRPCInput.secondary[(uint)(node != XRNode.LeftHand ? 1 : 0)];
					return flag;
				}
				flag = false;
				return flag;
			}
			flag = true;
			return flag;
		}

		static GrahamVRPCInput()
		{
			// Rebuilt from native code (token 0x06000275, RVA 0x31152FC)
			GrahamVRPCInput.trigger = new float[2];
			GrahamVRPCInput.grip = new float[2];
			GrahamVRPCInput.primary = new bool[2];
			GrahamVRPCInput.secondary = new bool[2];
		}
	}
}
