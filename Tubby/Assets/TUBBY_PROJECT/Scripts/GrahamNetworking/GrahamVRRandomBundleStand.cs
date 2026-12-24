using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Networking
{
	public class GrahamVRRandomBundleStand : MonoBehaviour
	{
		[Serializable]
		public class GambleBundle
		{
			public string bundleId;

			public GameObject displayObject;

			[Range(0f, 100f)]
			public float percentChance;

			public GambleBundle()
			{
				// Rebuilt from native code (token 0x06000AD3, RVA 0x2FC3F2C)
				percentChance = 10f;
			}
		}

		public GrahamVRIAPButton Button;

		public GrahamVRBundleInfoPanel Panel;

		[Header("Bundles")]
		public List<GambleBundle> bundles;

		[Header("Roll Animation")]
		public float rollDuration;

		public float startInterval;

		public float endInterval;

		public float idleInterval;

		public float serverTimeout;

		public float showPrizeTime;

		private bool isRolling;

		private string result;

		private bool resultIn;

		private Coroutine idle;

		private Coroutine roll;

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000AC4, RVA 0x2FC2C3C)
			if ((bool)Button) {
				Button.onPurchase.AddListener(new UnityEngine.Events.UnityAction(StartRoll));
				Button.RandomOpened += OnButtonResult;
			}
			GrahamVRPlayFab.RandomBundleOpened += OnServerPrize;
			HideAllDisplays();
			StartIdleShuffle();
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000AC5, RVA 0x2FC2F90)
			if ((bool)Button) {
				Button.onPurchase.RemoveListener(new UnityEngine.Events.UnityAction(StartRoll));
				Button.RandomOpened -= OnButtonResult;
				Button.Locked = false;
			}
			GrahamVRPlayFab.RandomBundleOpened -= OnServerPrize;
			StopAllCoroutines();
			roll = null;
			idle = null;
			isRolling = false;
		}

		private void OnServerPrize(string bundleId)
		{
			// Rebuilt from native code (token 0x06000AC6, RVA 0x2FC3158)
			result = bundleId;
			resultIn = true;
			if (!isRolling) {
				StartRoll();
			}
		}

		private void OnButtonResult(string bundleId)
		{
			// Rebuilt from native code (token 0x06000AC7, RVA 0x2FC3244)
			if (!String.IsNullOrEmpty(bundleId)) return;
			result = null;
			resultIn = true;
		}

		public void StartRoll()
		{
			// Rebuilt from native code (token 0x06000AC8, RVA 0x2FC31A0)
			if (!isRolling && bundles.Count != 0) {
				StopIdleShuffle();
				if (!resultIn) {
					result = null;
				}
				roll = StartCoroutine(RollRoutine());
			}
		}

		private IEnumerator RollRoutine()
		{
			// Rebuilt from native code (token 0x06000AC9, RVA 0x2FC32C0)
			isRolling = true;
			if ((bool)Button)
			{
				Button.Locked = true;
			}
			if ((bool)Panel && (bool)Panel.Title)
			{
				Panel.Title.text = "ROLLING...";
			}
			float waited = 0f;
			while (!resultIn && waited < serverTimeout)
			{
				ShowRandom();
				yield return new WaitForSeconds(startInterval);
				waited += startInterval;
			}
			float timer = 0f;
			float interval = startInterval;
			while (timer < rollDuration)
			{
				ShowRandom();
				timer += interval;
				interval = Mathf.Lerp(startInterval, endInterval, timer / rollDuration);
				yield return new WaitForSeconds(interval);
			}
			HideAllDisplays();
			GambleBundle prize = Find(result);
			Func<GrahamVRIAPSounds, AudioSource> sound;
			if (prize != null)
			{
				if ((bool)prize.displayObject)
				{
					prize.displayObject.SetActive(true);
				}
				if ((bool)Panel && (bool)Panel.Title)
				{
					Panel.Title.text = "YOU GOT\n" + BundleName(prize.bundleId);
				}
				sound = s => s.Prize;
			}
			else
			{
				if ((bool)Panel && (bool)Panel.Title)
				{
					Panel.Title.text = "OPENS ON\nNEXT LOGIN";
				}
				sound = s => s.Failed;
			}
			GrahamVRIAPSounds.Play(sound, transform.position + Vector3.up);
			resultIn = false;
			result = null;
			isRolling = false;
			if ((bool)Button)
			{
				Button.Locked = false;
			}
			yield return new WaitForSeconds(showPrizeTime);
			if ((bool)Panel)
			{
				Panel.Refresh();
			}
			roll = null;
			StartIdleShuffle();
		}

		private void ShowRandom()
		{
			// Rebuilt from native code (token 0x06000ACA, RVA 0x2FC3354)
			var position = this.transform.position;
			GrahamVRIAPSounds.Play(s => s.RollTick, new Vector3(position.x + Vector3.up.x, position.y + Vector3.up.y, position.z + Vector3.up.z));
			HideAllDisplays();
			var gambleBundle = bundles[UnityEngine.Random.Range(0, bundles.Count)];
			if (!(bool)gambleBundle.displayObject) return;
			gambleBundle.displayObject.SetActive(true);
		}

		public GambleBundle RollBundle()
		{
			// Rebuilt from native code (token 0x06000ACB, RVA 0x2FC356C)
			List<GambleBundle> fresh = new List<GambleBundle>();
			List<GambleBundle> partial = new List<GambleBundle>();
			GrahamVRBundleCatalog catalog = (bool)Panel ? Panel.Catalog : null;
			foreach (GambleBundle bundle in bundles)
			{
				if (!(bool)catalog || catalog.Find(bundle.bundleId) == null)
				{
					continue;
				}
				string[] grants = catalog.Find(bundle.bundleId).GrantItems;
				if (grants == null || grants.Length == 0)
				{
					continue;
				}
				int owned = 0;
				foreach (string item in grants)
				{
					if (GrahamVRPlayFab.Owns(item))
					{
						owned++;
					}
				}
				if (owned == 0)
				{
					fresh.Add(bundle);
				}
				else if (owned < grants.Length)
				{
					partial.Add(bundle);
				}
			}
			List<GambleBundle> pool = fresh.Count > 0 ? fresh : partial;
			if (pool.Count == 0)
			{
				return null;
			}
			float total = 0f;
			foreach (GambleBundle bundle in pool)
			{
				total += Mathf.Max(0f, bundle.percentChance);
			}
			if (total <= 0f)
			{
				return pool[UnityEngine.Random.Range(0, pool.Count)];
			}
			float pick = UnityEngine.Random.Range(0f, total);
			float sum = 0f;
			foreach (GambleBundle bundle in pool)
			{
				sum += Mathf.Max(0f, bundle.percentChance);
				if (pick <= sum)
				{
					return bundle;
				}
			}
			return pool[pool.Count - 1];
		}

		private GambleBundle Find(string id)
		{
			// Rebuilt from native code (token 0x06000ACC, RVA 0x2FC3BB4)
			if (string.IsNullOrEmpty(id))
			{
				return null;
			}
			foreach (GambleBundle bundle in bundles)
			{
				if (bundle != null && bundle.bundleId == id)
				{
					return bundle;
				}
			}
			return null;
		}

		private string BundleName(string id)
		{
			// Rebuilt from native code (token 0x06000ACD, RVA 0x2FC3D18)
			GrahamVRBundleCatalog catalog;
			if (!(bool)Panel) {
				catalog = null;
			} else {
				catalog = Panel.Catalog;
			}
			string text;
			if (!(bool)catalog) {
				text = id;
			} else {
				var bundle = catalog.Find(id);
				if (bundle == null) {
					text = id;
				} else if (String.IsNullOrEmpty(bundle.DisplayName)) {
					text = id;
				} else {
					text = bundle.DisplayName;
				}
			}
			return text.ToUpperInvariant();
		}

		private void StartIdleShuffle()
		{
			// Rebuilt from native code (token 0x06000ACE, RVA 0x2FC2F58)
			StopIdleShuffle();
			idle = StartCoroutine(IdleShuffleRoutine());
		}

		private void StopIdleShuffle()
		{
			// Rebuilt from native code (token 0x06000ACF, RVA 0x2FC327C)
			if (idle == null) return;
			StopCoroutine(idle);
			idle = null;
		}

		private IEnumerator IdleShuffleRoutine()
		{
			// Rebuilt from native code (token 0x06000AD0, RVA 0x2FC3DF8)
			// Iterator rebuilt from _IdleShuffleRoutine_d__27.MoveNext.
			var index = 0;
			while (true) {
				this.HideAllDisplays();
				if (!(this.bundles.Count < 1)) {
					var gambleBundle = this.bundles[index % this.bundles.Count];
					if ((bool)gambleBundle.displayObject) {
						gambleBundle.displayObject.SetActive(true);
					}
					index = index + 1;
				}
				yield return new WaitForSeconds(this.idleInterval);
			}
		}

		private void HideAllDisplays()
		{
			// Rebuilt from native code (token 0x06000AD1, RVA 0x2FC2DD4)
			foreach (var current in bundles) {
				if (current == null) {
					continue;
				}
				if (!(bool)current.displayObject) {
					continue;
				}
				current.displayObject.SetActive(false);
			}
		}

		public GrahamVRRandomBundleStand()
		{
			// Rebuilt from native code (token 0x06000AD2, RVA 0x2FC3E8C)
			bundles = new List<GambleBundle>();
			rollDuration = 2.5f; startInterval = 0.05f; endInterval = 0.25f; idleInterval = 0.35f;
			serverTimeout = 15f; showPrizeTime = 6f;
		}
	}
}
