using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace GrahamVR.Networking
{
	[RequireComponent(typeof(GrahamVRSceneButton))]
	public class GrahamVRSceneTravelButton : MonoBehaviour
	{
		public TMP_Text label;

		public string idleText;

		public string goingText;

		public TMP_Text status;

		public string goingStatus;

		public bool changeSize;

		[Header("Press")]
		public float pressCooldown;

		public Vector3 pressOffset;

		public float grow;

		public float growTime;

		public float loadDelay;

		private GrahamVRSceneButton scene;

		private Vector3 baseScale;

		private Vector3 basePos;

		private float nextPress;

		private bool going;

		private float idlePulse;

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000AEF, RVA 0x2FC4DEC)
			scene = GetComponent<GrahamVRSceneButton>();
			baseScale = this.transform.localScale;
			basePos = this.transform.localPosition;
			if (!(bool)label) return;
			label.text = idleText;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000AF0, RVA 0x2FC4EE8)
			if (!going && changeSize) {
				var local = idlePulse + Time.deltaTime;
				idlePulse = local;
				var transform = this.transform;
				var num = Mathf.Sin(local * 2.6f);
				transform.localScale = new Vector3((num * 0.025f + 1f) * baseScale.x, (num * 0.025f + 1f) * baseScale.y, (num * 0.025f + 1f) * baseScale.z);
			}
		}

		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x06000AF1, RVA 0x2FC4F94)
			if (going) return;
			if (!other.CompareTag("HandTag")) return;
			if (!(Time.time < nextPress)) {
				nextPress = Time.time + pressCooldown;
				Press();
			}
		}

		public void Press()
		{
			// Rebuilt from native code (token 0x06000AF2, RVA 0x2FC5034)
			if (!going) {
				going = true;
				GrahamVRUISound.Play(this.transform.position);
				if ((bool)label) {
					label.text = goingText;
				}
				if ((bool)status) {
					status.text = goingStatus;
				}
				StartCoroutine(PressRoutine());
			}
		}

		private IEnumerator PressRoutine()
		{
			// Rebuilt from native code (token 0x06000AF3, RVA 0x2FC5148)
			float t = 0f;
			while (t < 1f)
			{
				t += Time.deltaTime / 0.08f;
				float k = Mathf.Clamp01(t);
				transform.localPosition = basePos + pressOffset * k;
				if (changeSize)
				{
					transform.localScale = baseScale * Mathf.Lerp(1f, 0.92f, k);
				}
				yield return null;
			}
			t = 0f;
			bool started = false;
			while (t < 1f)
			{
				t += Time.deltaTime / Mathf.Max(growTime, 0.05f);
				float k = Mathf.Clamp01(t);
				float back = 1f - k;
				float ease = 1f - back * back;
				float pop = Mathf.Sin(k * Mathf.PI);
				transform.localPosition = Vector3.Lerp(basePos + pressOffset, basePos, ease);
				if (changeSize)
				{
					transform.localScale = baseScale * (Mathf.Lerp(0.92f, grow, ease) + pop * 0.08f);
				}
				if (!started && t * growTime >= loadDelay)
				{
					started = true;
					scene.Go();
				}
				yield return null;
			}
			if (!started)
			{
				scene.Go();
			}
			GrahamVRIAPSounds.Play(s => s.Purchased, transform.position);
		}

		public GrahamVRSceneTravelButton()
		{
			// Rebuilt from native code (token 0x06000AF4, RVA 0x2FC51DC)
			idleText = "GO";
			goingText = "GOING...";
			goingStatus = "GOING BACK...";
			loadDelay = 0.5f;
			pressCooldown = 1f; pressOffset = new Vector3(0f, 0f, 0f);
			grow = 1.25f; growTime = 0.45f;
		}
	}
}
