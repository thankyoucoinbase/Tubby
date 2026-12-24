using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR.Networking
{
	public class GrahamVRATMKey : MonoBehaviour
	{
		public float travel;

		public Vector3 pressDirection;

		public float cooldown;

		public Renderer lamp;

		public Color lampColour;

		private Vector3 restLocal;

		private float nextPress;

		private float push;

		private MaterialPropertyBlock block;

		public event Action Pressed;

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600087C, RVA 0x2F99D34)
			restLocal = this.transform.localPosition;
		}

		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x0600087D, RVA 0x2F99D64)
			if (!other.CompareTag("HandTag")) return;
			if (Time.unscaledTime < nextPress) return;
			push = 1f;
			nextPress = Time.unscaledTime + cooldown;
			GrahamVRUISound.Play(transform.position);
			List<InputDevice> devices = new List<InputDevice>();
			InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller, devices);
			foreach (InputDevice device in devices) {
				if (device.TryGetHapticCapabilities(out HapticCapabilities capabilities) && capabilities.supportsImpulse) {
					device.SendHapticImpulse(0u, 0.3f, 0.05f);
				}
			}
			Pressed?.Invoke();
		}

		public void Press()
		{
			// Rebuilt from native code (token 0x0600087E, RVA 0x2F99FD8)
			push = 1f;
			GrahamVRUISound.Play(this.transform.position);
			Pressed?.Invoke();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600087F, RVA 0x2F9A02C)
			var unscaledDeltaTime = Time.unscaledDeltaTime;
			push = (!(Mathf.Abs(0 - push) <= unscaledDeltaTime * 4f) ? push + (!(0 - push >= 0) ? -(unscaledDeltaTime * 4f) : unscaledDeltaTime * 4f) : 0);
			float x;
			float y;
			float z;
			float y_2;
			float x_2;
			float z_2;
			if (!(bool)this.transform.parent) {
				if (!(Mathf.Sqrt(pressDirection.z * pressDirection.z + (pressDirection.x * pressDirection.x + pressDirection.y * pressDirection.y)) > 1e-05f)) {
					x_2 = Vector3.zero.x;
					y_2 = Vector3.zero.y;
					z_2 = Vector3.zero.z;
				} else {
					var local = pressDirection.z / Mathf.Sqrt(pressDirection.z * pressDirection.z + (pressDirection.x * pressDirection.x + pressDirection.y * pressDirection.y));
					x_2 = pressDirection.x / Mathf.Sqrt(pressDirection.z * pressDirection.z + (pressDirection.x * pressDirection.x + pressDirection.y * pressDirection.y));
					y_2 = pressDirection.y / Mathf.Sqrt(pressDirection.z * pressDirection.z + (pressDirection.x * pressDirection.x + pressDirection.y * pressDirection.y));
					z_2 = local;
				}
			} else {
				var parent = this.transform.parent;
				if (!(Mathf.Sqrt(pressDirection.z * pressDirection.z + (pressDirection.x * pressDirection.x + pressDirection.y * pressDirection.y)) > 1e-05f)) {
					x = Vector3.zero.x;
					y = Vector3.zero.y;
					z = Vector3.zero.z;
				} else {
					x = pressDirection.x / Mathf.Sqrt(pressDirection.z * pressDirection.z + (pressDirection.x * pressDirection.x + pressDirection.y * pressDirection.y));
					y = pressDirection.y / Mathf.Sqrt(pressDirection.z * pressDirection.z + (pressDirection.x * pressDirection.x + pressDirection.y * pressDirection.y));
					z = pressDirection.z / Mathf.Sqrt(pressDirection.z * pressDirection.z + (pressDirection.x * pressDirection.x + pressDirection.y * pressDirection.y));
				}
				var vector3 = parent.InverseTransformDirection(new Vector3(x, y, z));
				x_2 = vector3.x;
				y_2 = vector3.y;
				z_2 = vector3.z;
			}
			float num;
			if (!(bool)this.transform.parent) {
				num = 1f;
			} else {
				var lossyScale = this.transform.parent.lossyScale;
				num = 1f / (lossyScale.x < 1e-04f ? 1e-04f : lossyScale.x);
			}
			var local2 = (push < 0 ? 0 : (push > 1f ? 1f : push)) * ((push < 0 ? 0 : (push > 1f ? 1f : push)) * 3f) - (push < 0 ? 0 : (push > 1f ? 1f : push)) * ((push < 0 ? 0 : (push > 1f ? 1f : push)) * ((push < 0 ? 0 : (push > 1f ? 1f : push)) + (push < 0 ? 0 : (push > 1f ? 1f : push))));
			this.transform.localPosition = new Vector3(restLocal.x + x_2 * travel * num * (local2 + (1f - local2) * 0), restLocal.y + y_2 * travel * num * (local2 + (1f - local2) * 0), restLocal.z + num * (z_2 * travel) * (local2 + (1f - local2) * 0));
			if (!(bool)lamp) return;
			if (block == null) {
				block = new MaterialPropertyBlock();
			}
			lamp.GetPropertyBlock(block);
			block.SetColor("_EmissionColor", new Color(lampColour.r * (push * 3f), lampColour.g * (push * 3f), lampColour.b * (push * 3f), lampColour.a * (push * 3f)));
			lamp.SetPropertyBlock(block);
		}

		public GrahamVRATMKey()
		{
			// Rebuilt from native code (token 0x06000880, RVA 0x2F9A4C0)
			travel = 0.008f;
			cooldown = 0.3f;
			lampColour = new Color(1f, 0.82f, 0.25f, 1f);
			pressDirection = Vector3.back;
		}
	}
}
