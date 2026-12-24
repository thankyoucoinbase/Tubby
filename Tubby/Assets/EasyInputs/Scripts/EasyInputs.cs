using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace easyInputs
{
	public static class EasyInputs
	{
		private static InputDevice leftDevice;

		private static InputDevice rightDevice;

		public static bool GetGripButtonDown(EasyHand easyHand)
		{
			// Rebuilt from native code (token 0x06001745, RVA 0x30EEF90)
			bool flag = false;
			EasyInputs.GetInputBool(easyHand, UnityEngine.XR.CommonUsages.gripButton, out flag);
			return flag;
		}

		public static bool GetTriggerButtonDown(EasyHand easyHand)
		{
			// Rebuilt from native code (token 0x06001746, RVA 0x30EF064)
			bool flag = false;
			EasyInputs.GetInputBool(easyHand, UnityEngine.XR.CommonUsages.triggerButton, out flag);
			return flag;
		}

		public static bool GetTriggerButtonTouched(EasyHand easyHand)
		{
			// Rebuilt from native code (token 0x06001747, RVA 0x30EF0DC)
			bool flag = false;
			EasyInputs.GetInputBool(easyHand, Unity.XR.Oculus.OculusUsages.indexTouch, out flag);
			return flag;
		}

		public static float GetGripButtonFloat(EasyHand easyHand)
		{
			// Rebuilt from native code (token 0x06001748, RVA 0x30EF154)
			var num = 0f;
			EasyInputs.GetInputFloat(easyHand, UnityEngine.XR.CommonUsages.grip, out num);
			return (num > GrahamVR.GrahamVRPCInput.grip[(uint)(easyHand != EasyHand.LeftHand ? 1 : 0)] ? num : GrahamVR.GrahamVRPCInput.grip[(uint)(easyHand != EasyHand.LeftHand ? 1 : 0)]);
		}

		public static float GetTriggerButtonFloat(EasyHand easyHand)
		{
			// Rebuilt from native code (token 0x06001749, RVA 0x30EF288)
			var num = 0f;
			EasyInputs.GetInputFloat(easyHand, UnityEngine.XR.CommonUsages.trigger, out num);
			return (num > GrahamVR.GrahamVRPCInput.trigger[(uint)(easyHand != EasyHand.LeftHand ? 1 : 0)] ? num : GrahamVR.GrahamVRPCInput.trigger[(uint)(easyHand != EasyHand.LeftHand ? 1 : 0)]);
		}

		public static bool GetPrimaryButtonDown(EasyHand easyHand)
		{
			// Rebuilt from native code (token 0x0600174A, RVA 0x30EF368)
			bool flag = false;
			EasyInputs.GetInputBool(easyHand, UnityEngine.XR.CommonUsages.primaryButton, out flag);
			return flag;
		}

		public static bool GetPrimaryButtonTouched(EasyHand easyHand)
		{
			// Rebuilt from native code (token 0x0600174B, RVA 0x30EF3E0)
			bool flag = false;
			EasyInputs.GetInputBool(easyHand, UnityEngine.XR.CommonUsages.primaryTouch, out flag);
			return flag;
		}

		public static bool GetSecondaryButtonDown(EasyHand easyHand)
		{
			// Rebuilt from native code (token 0x0600174C, RVA 0x30EF458)
			bool flag = false;
			EasyInputs.GetInputBool(easyHand, UnityEngine.XR.CommonUsages.secondaryButton, out flag);
			return flag;
		}

		public static bool GetSecondaryButtonTouched(EasyHand easyHand)
		{
			// Rebuilt from native code (token 0x0600174D, RVA 0x30EF4D0)
			bool flag = false;
			EasyInputs.GetInputBool(easyHand, UnityEngine.XR.CommonUsages.secondaryTouch, out flag);
			return flag;
		}

		public static bool GetThumbStickButtonDown(EasyHand easyHand)
		{
			// Rebuilt from native code (token 0x0600174E, RVA 0x30EF548)
			bool flag = false;
			EasyInputs.GetInputBool(easyHand, UnityEngine.XR.CommonUsages.primary2DAxisClick, out flag);
			return flag;
		}

		public static bool GetThumbStickButtonTouched(EasyHand easyHand)
		{
			// Rebuilt from native code (token 0x0600174F, RVA 0x30EF5C0)
			bool flag = false;
			EasyInputs.GetInputBool(easyHand, UnityEngine.XR.CommonUsages.primary2DAxisTouch, out flag);
			return flag;
		}

		public static Vector2 GetThumbStick2DAxis(EasyHand easyHand)
		{
			// Rebuilt from native code (token 0x06001750, RVA 0x30EF638)
			Vector2 vector2 = default;
			EasyInputs.GetInputVector2(easyHand, UnityEngine.XR.CommonUsages.primary2DAxis, out vector2);
			return new Vector2(vector2.x, vector2.y);
		}

		public static Vector3 GetDeviceVelocity(EasyHand easyHand)
		{
			// Rebuilt from native code (token 0x06001751, RVA 0x30EF704)
			Vector3 vector3 = default;
			EasyInputs.GetInputVector3(easyHand, UnityEngine.XR.CommonUsages.deviceVelocity, out vector3);
			return new Vector3(vector3.x, vector3.y, vector3.z);
		}

		private static bool GetInputBool(EasyHand hand, InputFeatureUsage<bool> usage, out bool value)
		{
			// Rebuilt from native code (token 0x06001752, RVA 0x30EF008)
			EasyInputs.GetDevice((hand != EasyHand.LeftHand ? XRNode.RightHand : XRNode.LeftHand)).TryGetFeatureValue(usage, out value);
			return value != false;
		}

		private static float GetInputFloat(EasyHand hand, InputFeatureUsage<float> usage, out float value)
		{
			// Rebuilt from native code (token 0x06001753, RVA 0x30EF234)
			EasyInputs.GetDevice((hand != EasyHand.LeftHand ? XRNode.RightHand : XRNode.LeftHand)).TryGetFeatureValue(usage, out value);
			return value;
		}

		private static Vector2 GetInputVector2(EasyHand hand, InputFeatureUsage<Vector2> usage, out Vector2 value)
		{
			// Rebuilt from native code (token 0x06001754, RVA 0x30EF6B0)
			EasyInputs.GetDevice((hand != EasyHand.LeftHand ? XRNode.RightHand : XRNode.LeftHand)).TryGetFeatureValue(usage, out value);
			return value;
		}

		private static Vector3 GetInputVector3(EasyHand hand, InputFeatureUsage<Vector3> usage, out Vector3 value)
		{
			// Rebuilt from native code (token 0x06001755, RVA 0x30EF784)
			EasyInputs.GetDevice((hand != EasyHand.LeftHand ? XRNode.RightHand : XRNode.LeftHand)).TryGetFeatureValue(usage, out value);
			return value;
		}

		private static InputDevice GetDevice(XRNode node)
		{
			// Rebuilt from native code (token 0x06001756, RVA 0x30EF7DC)
			if (node == XRNode.LeftHand)
			{
				if (!leftDevice.isValid)
				{
					leftDevice = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
				}
				return leftDevice;
			}
			if (!rightDevice.isValid)
			{
				rightDevice = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
			}
			return rightDevice;
		}

		public static IEnumerator Vibration(EasyHand hand, float amplitude, float duration)
		{
			// Rebuilt from native code (token 0x06001757, RVA 0x30EF8A4)
			float startTime = Time.time;
			uint channel = 0u;
			InputDevice device = GetDevice(hand == EasyHand.LeftHand ? XRNode.LeftHand : XRNode.RightHand);
			while (Time.time < startTime + duration)
			{
				device.SendHapticImpulse(channel, amplitude, duration);
				yield return new WaitForSeconds(duration * 0.9f);
			}
		}
	}
}
