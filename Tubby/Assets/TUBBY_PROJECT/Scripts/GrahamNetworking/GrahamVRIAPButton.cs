using System;
using System.Runtime.CompilerServices;
using Oculus.Platform;
using Oculus.Platform.Models;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace GrahamVR.Networking
{
	public class GrahamVRIAPButton : MonoBehaviour
	{
		[Header("Hand Trigger")]
		public float pressCooldown;

		[Header("IAP")]
		public TMP_Text price;

		public string sku;

		public string[] GrantItems;

		public bool RandomBundle;

		public UnityEvent onPurchase;

		public GrahamVRBundleCatalog Catalog;

		public string CatalogId;

		[Header("Cooldown Settings")]
		[SerializeField]
		private float purchaseCooldown;

		private static bool checkoutOpen;

		private bool isOnCooldown;

		private float cooldownTimer;

		private float nextPressTime;

		private bool metaOwned;

		private string itemName;

		[NonSerialized]
		public bool Locked;

		private string NoticeName
		{
			get
			{
				// Rebuilt from native code (token 0x060008FC, RVA 0x2FA24F8)
				string text;
				if (!RandomBundle) {
					if (!String.IsNullOrWhiteSpace(itemName)) {
						text = itemName;
						return text;
					}
					if (String.IsNullOrWhiteSpace(sku)) {
						text = null;
						return text;
					}
					var text2 = sku.Replace('_', ' ').Replace('-', ' ').Trim();
					return System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(text2.ToLowerInvariant());
				}
				text = "Random Bundle";
				return text;
			}
		}

		public bool Owned
		{
			get
			{
				// Rebuilt from native code (token 0x06000901, RVA 0x2FA2C10)
				bool flag;
				if (!RandomBundle && metaOwned) {
					flag = true;
					return flag;
				}
				var array = GrantItems;
				if (array == null || array.Length == 0) {
					flag = false;
					return flag;
				}
				return System.Linq.Enumerable.All<string>(array, new Func<string, bool>(GrahamVRPlayFab.Owns));
			}
		}

		public event Action<string> RandomOpened;

		private void Start()
		{
			// Rebuilt from native code (token 0x060008FD, RVA 0x2FA2624)
			if (Catalog != null) {
				if (!String.IsNullOrEmpty(CatalogId)) {
					var bundle = Catalog.Find(CatalogId);
					if (bundle != null) {
						if (!String.IsNullOrWhiteSpace(bundle.DisplayName)) {
							itemName = bundle.DisplayName;
						}
						if (!String.IsNullOrWhiteSpace(bundle.Sku)) {
							sku = bundle.Sku;
						}
						if (!(bundle.GrantItems == null || bundle.GrantItems.Length == 0)) {
							GrantItems = bundle.GrantItems;
						}
					}
				}
			}
			if (!String.IsNullOrWhiteSpace(sku)) {
				GrahamVRPlayFab.InventoryUpdated += RefreshOwned;
				GrahamVRMetaStore.Changed += RefreshStore;
				GrahamVRMetaStore.Want(new string[] { sku });
				RefreshStore();
				return;
			}
			SetLabel("N/A");
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060008FE, RVA 0x2FA2A2C)
			GrahamVRPlayFab.InventoryUpdated -= RefreshOwned;
			GrahamVRMetaStore.Changed -= RefreshStore;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060008FF, RVA 0x2FA2B34)
			if (!isOnCooldown) return;
			var deltaTime = Time.deltaTime;
			var local = cooldownTimer - deltaTime;
			cooldownTimer = cooldownTimer - deltaTime;
			if (!(local <= 0)) {
				return;
			}
			isOnCooldown = false;
		}

		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x06000900, RVA 0x2FA2B74)
			if (!other.CompareTag("HandTag")) return;
			if (!(Time.time < nextPressTime)) {
				nextPressTime = Time.time + pressCooldown;
				BuyProduct();
			}
		}

		public void OnButtonPressed()
		{
			// Rebuilt from native code (token 0x06000902, RVA 0x2FA2C0C)
			BuyProduct();
		}

		private void RefreshStore()
		{
			// Rebuilt from native code (token 0x06000903, RVA 0x2FA290C)
			if (!RandomBundle) {
				if (GrahamVRMetaStore.Owns(sku)) {
					metaOwned = true;
				}
			}
			string text;
			string text2 = default;
			if (!this.Owned) {
				if (!GrahamVRMetaStore.TryPrice(sku, out text2)) {
					text = (GrahamVRMetaStore.NotSold(sku) ? "N/A" : "...");
				} else {
					text = text2;
				}
				SetLabel(text);
				return;
			}
			SetOwned();
		}

		private void BuyProduct()
		{
			// Rebuilt from native code (token 0x06000904, RVA 0x2FA2CD8)
			if (String.IsNullOrWhiteSpace(sku) || Owned || Locked) {
				Sound(s => s.Denied);
				return;
			}
			if (isOnCooldown || checkoutOpen) {
				Sound(s => s.Denied);
				Debug.Log("[Graham IAP] Purchase is on cooldown. Please wait...");
				return;
			}
			GrahamVRUISound.Play(transform.position);
			StartCooldown();
			if (!Core.IsInitialized()) return;
			checkoutOpen = true;
			IAP.LaunchCheckoutFlow(sku).OnComplete(OnPurchaseComplete);
		}

		private void OnPurchaseComplete(Message<Purchase> msg)
		{
			// Rebuilt from native code (token 0x06000905, RVA 0x2FA31C0)
			StartCooldown();
			checkoutOpen = false;
			if (!msg.IsError) {
				Reward();
				return;
			}
			Sound(s => s.Failed);
			Debug.LogWarning("[Graham IAP] Purchase failed: " + msg.GetError().Message);
			GrahamVRPurchaseNotice.Failed(NoticeName, null, transform.position);
		}

		private void StartCooldown()
		{
			// Rebuilt from native code (token 0x06000906, RVA 0x2FA31AC)
			isOnCooldown = true;
			cooldownTimer = purchaseCooldown;
		}

		private void Reward()
		{
			// Rebuilt from native code (token 0x06000907, RVA 0x2FA33E0)
			Debug.Log("[Graham IAP] Purchase successful: " + sku);
			if (!RandomBundle) {
				Sound(s => s.Purchased);
			}
			GrahamVRPurchaseNotice.Success(NoticeName, transform.position);
			onPurchase?.Invoke();
			if (RandomBundle) {
				GrahamVRPlayFab.RedeemRandomBundle(prize => RandomOpened?.Invoke(prize));
				return;
			}
			metaOwned = true;
			GrahamVRMetaStore.MarkOwned(sku);
			SetOwned();
			string bought = NoticeName;
			GrahamVRPlayFab.GrantPurchase(sku, given => {
				if (!given) {
					GrahamVRPurchaseNotice.Pending(bought);
				}
			});
		}

		private void Sound(Func<GrahamVRIAPSounds, AudioSource> which)
		{
			// Rebuilt from native code (token 0x06000908, RVA 0x2FA3180)
			GrahamVRIAPSounds.Play(which, this.transform.position);
		}

		private void RefreshOwned()
		{
			// Rebuilt from native code (token 0x06000909, RVA 0x2FA37BC)
			if (!this.Owned) return;
			SetOwned();
		}

		private void SetOwned()
		{
			// Rebuilt from native code (token 0x0600090A, RVA 0x2FA3098)
			SetLabel("Owned");
		}

		private void SetLabel(string s)
		{
			// Rebuilt from native code (token 0x0600090B, RVA 0x2FA2870)
			if (!(bool)price) return;
			price.text = s;
		}

		public GrahamVRIAPButton()
		{
			// Rebuilt from native code (token 0x0600090C, RVA 0x2FA37E0)
			pressCooldown = 0.5f;
			GrantItems = new string[0];
			onPurchase = new UnityEvent();
			purchaseCooldown = 3f;
		}
	}
}
