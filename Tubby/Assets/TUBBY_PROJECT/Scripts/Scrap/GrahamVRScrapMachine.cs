using System;
using System.Collections;
using System.Collections.Generic;
using GrahamVR.Networking;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.Scrap
{
	public class GrahamVRScrapMachine : MonoBehaviour
	{
		public enum Category
		{
			All = 0,
			Consumables = 1,
			Weapons = 2,
			Utils = 3
		}

		[Serializable]
		public class Offer
		{
			public string title;

			public string prefab;

			public Category category;

			public int price;

			public Sprite icon;
		}

		[Serializable]
		public class Slot
		{
			public GameObject root;

			public GrahamVRPokeButton button;

			public Image icon;

			public TMP_Text nameText;

			public TMP_Text priceText;

			[NonSerialized]
			public int offer;

			[NonSerialized]
			public float shake;

			public Slot()
			{
				// Rebuilt from native code (token 0x060006D2, RVA 0x2F6EAA8)
				offer = -1;
			}
		}

		[Serializable]
		public class Tab
		{
			public Category category;

			public GrahamVRPokeButton button;

			public TMP_Text label;

			public Graphic fill;
		}

		public Offer[] offers;

		[Header("Screen")]
		public Slot[] slots;

		public Tab[] tabs;

		public GrahamVRPokeButton prevButton;

		public GrahamVRPokeButton nextButton;

		public GrahamVRPokeButton purchaseButton;

		public TMP_Text titleText;

		public TMP_Text pageText;

		public TMP_Text purchaseText;

		public TMP_Text[] balanceTexts;

		public RectTransform[] gearIcons;

		[Header("Colours")]
		public Color accent;

		public Color affordable;

		public Color tooExpensive;

		public Color selectedColour;

		public Color priceOk;

		public Color priceBad;

		public Color good;

		public Color bad;

		[Header("Dispensing")]
		public Transform dispensePoint;

		public float dispenseKick;

		public float cooldown;

		public AudioSource audioSource;

		public AudioClip vendClunk;

		private Category category;

		private int page;

		private int selected;

		private int shownBalance;

		private float shownF;

		private float nextBuy;

		private float messageUntil;

		private string message;

		private Color messageColour;

		private readonly List<int> visible;

		private int Pages
		{
			get
			{
				// Rebuilt from native code (token 0x060006C2, RVA 0x2F6D4F8)
				return (Mathf.Ceil((float)visible.Count / (float)(slots.Length > 1 ? slots.Length : 1)) != float.PositiveInfinity ? (Mathf.CeilToInt((float)visible.Count / (float)(slots.Length > 1 ? slots.Length : 1)) > 1 ? Mathf.CeilToInt((float)visible.Count / (float)(slots.Length > 1 ? slots.Length : 1)) : 1) : 1);
			}
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x060006C0, RVA 0x2F6C394)
			GrahamVRPokeButton button = default;
			for (int local = 0; local < slots.Length; local++) {
				int k = local;
				if (slots[local] == null) {
					button = null;
				} else {
					button = slots[local].button;
				}
				if ((bool)button) {
					slots[local].button.OnPressed.AddListener(() => this.Pick(k));
				}
			}
			var tabArray = tabs;
			for (int local2 = 0; local2 < tabArray.Length; local2++) {
				var tab = tabArray[(int)local2];
				Category c = tab.category;
				if ((bool)tab.button) {
					tab.button.OnPressed.AddListener(() => {
						this.page = 0;
						this.category = c;
						this.Draw();
					});
				}
			}
			if ((bool)prevButton) {
				prevButton.OnPressed.AddListener(() => Turn(-1));
			}
			if ((bool)nextButton) {
				nextButton.OnPressed.AddListener(() => Turn(1));
			}
			if ((bool)purchaseButton) {
				purchaseButton.OnPressed.AddListener(new UnityEngine.Events.UnityAction(Purchase));
			}
			GrahamVRScrapWallet.Changed += Draw;
			var balance = GrahamVRScrapWallet.Balance;
			shownBalance = balance;
			shownF = (float)balance;
			Draw();
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060006C1, RVA 0x2F6D380)
			GrahamVRScrapWallet.Changed -= Draw;
		}

		private void SetCategory(Category c)
		{
			// Rebuilt from native code (token 0x060006C3, RVA 0x2F6D5B8)
			category = c;
			page = 0;
			Draw();
		}

		private void Turn(int d)
		{
			// Rebuilt from native code (token 0x060006C4, RVA 0x2F6D5C4)
			var pages = this.Pages;
			if ((page + d < 0 ? 0 : (page + d < pages - 1 ? page + d : pages - 1)) != page) {
				page = (page + d < 0 ? 0 : (page + d < pages - 1 ? page + d : pages - 1));
				Draw(); return;
			}
			Sound(x => x.Denied);
		}

		private void Pick(int slot)
		{
			// Rebuilt from native code (token 0x060006C5, RVA 0x2F6D790)
			if (slots[(int)slot].offer < 0) return;
			message = null;
			selected = (selected != slots[(int)slot].offer ? slots[(int)slot].offer : -1);
			Draw();
		}

		[ContextMenu("Redraw")]
		public void Redraw()
		{
			// Rebuilt from native code (token 0x060006C6, RVA 0x2F6D7FC)
			Draw();
		}

		private void Draw()
		{
			// Rebuilt from native code (token 0x060006C7, RVA 0x2F6C97C)
			visible.Clear();
			for (int i = 0; i < offers.Length; i++)
			{
				if (offers[i] != null && (category == Category.All || offers[i].category == category))
				{
					visible.Add(i);
				}
			}
			page = Mathf.Clamp(page, 0, Pages - 1);
			if ((bool)titleText)
			{
				titleText.text = "CATEGORY: " + category.ToString().ToUpper();
			}
			foreach (Tab tab in tabs)
			{
				bool on = tab.category == category;
				if ((bool)tab.label)
				{
					tab.label.color = on ? accent : Color.white;
				}
				Color fill = on ? new Color(accent.r, accent.g, accent.b, 0.18f) : new Color(1f, 1f, 1f, 0f);
				if ((bool)tab.fill)
				{
					tab.fill.color = fill;
				}
				if ((bool)tab.button)
				{
					tab.button.FillIdle = fill;
					tab.button.FillHover = on ? new Color(accent.r, accent.g, accent.b, 0.26f) : new Color(1f, 1f, 1f, 0.1f);
					tab.button.Idle = on ? accent : new Color(1f, 1f, 1f, 0.75f);
					tab.button.Hover = on ? accent : Color.white;
				}
			}
			int balance = GrahamVRScrapWallet.Balance;
			for (int i = 0; i < slots.Length; i++)
			{
				Slot slot = slots[i];
				int index = i + page * slots.Length;
				slot.offer = index < visible.Count ? visible[index] : -1;
				if ((bool)slot.root)
				{
					slot.root.SetActive(slot.offer >= 0);
				}
				if (slot.offer < 0)
				{
					continue;
				}
				Offer offer = offers[slot.offer];
				bool picked = slot.offer == selected;
				bool canAfford = balance >= offer.price;
				if ((bool)slot.icon)
				{
					slot.icon.sprite = offer.icon;
					slot.icon.enabled = (bool)offer.icon;
					slot.icon.color = new Color(1f, 1f, 1f, picked || canAfford ? 1f : 0.45f);
				}
				if ((bool)slot.nameText)
				{
					slot.nameText.text = offer.title;
				}
				if ((bool)slot.priceText)
				{
					slot.priceText.text = "[" + offer.price.ToString("N0") + "]";
					slot.priceText.color = canAfford ? priceOk : priceBad;
				}
				if (!(bool)slot.button)
				{
					continue;
				}
				Color colour = picked ? selectedColour : (canAfford ? affordable : tooExpensive);
				slot.button.Idle = colour;
				slot.button.Hover = Color.Lerp(colour, Color.white, 0.5f);
				slot.button.FillIdle = new Color(1f, 1f, 1f, picked ? 0.2f : 0f);
				slot.button.FillHover = new Color(1f, 1f, 1f, picked ? 0.16f : 0.06f);
			}
			if ((bool)pageText)
			{
				pageText.text = "PAGE " + (page + 1) + "/" + Pages;
			}
			if ((bool)prevButton)
			{
				prevButton.Interactable = page > 0;
			}
			if ((bool)nextButton)
			{
				nextButton.Interactable = page < Pages - 1;
			}
			DrawPurchase();
		}

		private void DrawPurchase()
		{
			// Rebuilt from native code (token 0x060006C8, RVA 0x2F6D800)
			if (!(bool)purchaseText) return;
			if (message != null) {
				if (!(!(Time.time < messageUntil))) {
					purchaseText.text = message;
					purchaseText.color = messageColour;
					return;
				}
			}
			message = null;
			purchaseText.color = new Color(1f, 1f, 1f, 1f);
			var tmP_Text = purchaseText;
			string text;
			if (selected < 0) {
				text = "PURCHASE:\nNONE";
			} else {
				text = "PURCHASE:\n" + offers[selected].title.ToUpper() + " [" + offers[selected].price.ToString("N0") + "]";
			}
			tmP_Text.text = text;
		}

		private void Say(string s, Color c, float seconds)
		{
			// Rebuilt from native code (token 0x060006C9, RVA 0x2F6DAE4)
			message = s;
			messageColour = c;
			messageUntil = Time.time + seconds;
			DrawPurchase();
		}

		private void Purchase()
		{
			// Rebuilt from native code (token 0x060006CA, RVA 0x2F6DB50)
			if (selected < 0)
			{
				Sound(x => x.Denied);
				Say("PICK AN\nITEM FIRST", bad, 2f);
				return;
			}
			Offer o = offers[selected];
			if (Time.time < nextBuy || GrahamVRScrapWallet.Busy)
			{
				Sound(x => x.Denied);
				return;
			}
			nextBuy = Time.time + cooldown;
			Say("VENDING...", Color.white, 10f);
			int which = selected;
			GrahamVRScrapWallet.Buy(o.prefab, o.price, (bought, error) =>
			{
				if (!(bool)this)
				{
					return;
				}
				if (!bought)
				{
					for (int i = 0; i < slots.Length; i++)
					{
						if (slots[i].offer == which)
						{
							slots[i].shake = 1f;
						}
					}
					Sound(x => x.Denied);
					Say(error.Replace(" MORE ", "\nMORE "), bad, 2.5f);
					if (error.StartsWith("NEED"))
					{
						GrahamVRPurchaseNotice.NotEnough(o.title, o.price, GrahamVRScrapWallet.Balance, transform.position, "SP", "SCRAP");
					}
					else
					{
						GrahamVRPurchaseNotice.Failed(o.title, null, transform.position);
					}
					return;
				}
				Sound(x => x.Purchased);
				GrahamVRPurchaseNotice.Success(o.title, transform.position);
				Say("ENJOY YOUR\n" + o.title.ToUpper() + "!", good, 2.5f);
				StartCoroutine(Dispense(o));
			});
		}

		private IEnumerator Dispense(Offer o)
		{
			// Rebuilt from native code (token 0x060006CB, RVA 0x2F6E234)
			// Iterator rebuilt from _Dispense_d__50.MoveNext.
			Transform transform = default;
			GameObject gameObject = default;
			Rigidbody rigidbody = default;
			yield return new WaitForSeconds(0.35f);
			var gameObject2 = UnityEngine.Resources.Load<GameObject>(o.prefab);
			if (!(bool)gameObject2) {
				UnityEngine.Debug.LogWarning("[Scrap Machine] No Resources prefab " + o.prefab);
				yield break;
			}
			if (!(bool)this.dispensePoint) {
				transform = this.transform;
			} else {
				transform = this.dispensePoint;
			}
			if ((bool)this.vendClunk) {
				AudioSource.PlayClipAtPoint(this.vendClunk, transform.position, 1f);
			}
			if (!Photon.Pun.PhotonNetwork.InRoom) {
				gameObject = Instantiate(gameObject2, transform.position, transform.rotation);
			} else if (!(bool)gameObject2.GetComponent<Photon.Pun.PhotonView>()) {
				gameObject = Instantiate(gameObject2, transform.position, transform.rotation);
			} else {
				gameObject = Photon.Pun.PhotonNetwork.Instantiate(o.prefab, transform.position, transform.rotation, (byte)0, null);
			}
			if (!(bool)gameObject) {
				rigidbody = null;
			} else {
				rigidbody = gameObject.GetComponent<Rigidbody>();
			}
			if (!(bool)rigidbody) {
				yield break;
			}
			rigidbody.isKinematic = false;
			var forward = transform.forward;
			rigidbody.linearVelocity = new Vector3(forward.x * this.dispenseKick, forward.y * this.dispenseKick, forward.z * this.dispenseKick);
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060006CC, RVA 0x2F6E2E4)
			double local;
			double num;
			var balance = GrahamVRScrapWallet.Balance;
			if (!(shownBalance == balance)) {
				var deltaTime = Time.deltaTime;
				var local2 = shownF + (!((float)balance - shownF >= 0) ? -(deltaTime * (Mathf.Abs((float)balance - shownF) * 6f < 20f ? 20f : Mathf.Abs((float)balance - shownF) * 6f)) : deltaTime * (Mathf.Abs((float)balance - shownF) * 6f < 20f ? 20f : Mathf.Abs((float)balance - shownF) * 6f));
				var local3 = (!(Mathf.Abs((float)balance - shownF) <= deltaTime * (Mathf.Abs((float)balance - shownF) * 6f < 20f ? 20f : Mathf.Abs((float)balance - shownF) * 6f)) ? local2 : (float)balance);
				shownF = local3;
				var num2 = (double)local3;
				var num3 = System.Math.Truncate(num2);
				var num4 = num2 - System.Math.Truncate(num2);
				if (local3 >= 0) {
					if (num4 != 0.5) {
						num = System.Math.Floor((double)local3 + 0.5);
					} else {
						local = 1.0;
						num = (((long)num3 & 1) == 0 ? num3 : num3 + local);
					}
				} else if (num4 != -0.5) {
					num = System.Math.Ceiling((double)local3 + -0.5);
				} else {
					local = -1.0;
					num = (((long)num3 & 1) == 0 ? num3 : num3 + local);
				}
				if ((num == double.PositiveInfinity ? -0x80000000 : (int)num) <= shownBalance) {
					shownBalance = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
				} else {
					var rectTransformArray = gearIcons;
					if (rectTransformArray.Length < 1) {
						shownBalance = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
					} else {
						var local4 = 0;
						var num5 = rectTransformArray.Length & 0xFFFFFFFF;
						while (true) {
							var rectTransform = rectTransformArray[local4];
							if ((bool)rectTransform) {
								rectTransform.localScale = new Vector3(Vector3.one.x * 1.3f, Vector3.one.y * 1.3f, Vector3.one.z * 1.3f);
							}
							if (local4 + 1 < (int)rectTransformArray.Length) {
								local4++;
								num5 = rectTransformArray.Length;
								continue;
							}
							break;
						}
						shownBalance = (num == double.PositiveInfinity ? -0x80000000 : (int)num);
					}
				}
			}
			var text = shownBalance.ToString("N0");
			var tmP_TextArray = balanceTexts;
			if (!(tmP_TextArray.Length < 1)) {
				var local5 = 0;
				var num6 = tmP_TextArray.Length & 0xFFFFFFFF;
				while (true) {
					var tmP_Text = tmP_TextArray[local5];
					if ((bool)tmP_Text) {
						if (tmP_Text.text != text) {
							tmP_Text.text = text;
						}
					}
					if (local5 + 1 < (int)tmP_TextArray.Length) {
						local5++;
						num6 = tmP_TextArray.Length;
						continue;
					}
					break;
				}
			}
			var rectTransformArray2 = gearIcons;
			if (!(rectTransformArray2.Length < 1)) {
				var local6 = 0;
				var num7 = rectTransformArray2.Length & 0xFFFFFFFF;
				while (true) {
					var rectTransform2 = rectTransformArray2[local6];
					if ((bool)rectTransform2) {
						var localScale = rectTransform2.localScale;
						var deltaTime2 = Time.deltaTime;
						rectTransform2.localScale = new Vector3(localScale.x + (Vector3.one.x - localScale.x) * ((deltaTime2 * 8f) < 0 ? 0 : (deltaTime2 * 8f > 1f ? 1f : deltaTime2 * 8f)), localScale.y + (Vector3.one.y - localScale.y) * ((deltaTime2 * 8f) < 0 ? 0 : (deltaTime2 * 8f > 1f ? 1f : deltaTime2 * 8f)), localScale.z + (Vector3.one.z - localScale.z) * ((deltaTime2 * 8f) < 0 ? 0 : (deltaTime2 * 8f > 1f ? 1f : deltaTime2 * 8f)));
						rectTransform2.localRotation = Quaternion.Euler(0f, 0f, Time.time * -30f);
					}
					if (local6 + 1 < (int)rectTransformArray2.Length) {
						local6++;
						num7 = rectTransformArray2.Length;
						continue;
					}
					break;
				}
			}
			if (!(message == null || !(Time.time >= messageUntil))) {
				DrawPurchase();
			}
			var slotArray = slots;
			if (slotArray.Length < 1) return;
			var local7 = 0;
			var num8 = slotArray.Length & 0xFFFFFFFF;
			while (true) {
				var slot = slotArray[local7];
				if (!(slot == null || !(bool)slot.button)) {
					var deltaTime3 = Time.deltaTime;
					slot.shake = (!(Mathf.Abs(0 - slot.shake) <= deltaTime3 * 2.5f) ? slot.shake + (!(0 - slot.shake >= 0) ? -(deltaTime3 * 2.5f) : deltaTime3 * 2.5f) : 0);
					var transform = slot.button.transform;
					var num9 = Mathf.Sin(Time.time * 60f);
					transform.localRotation = Quaternion.Euler(0f, 0f, slot.shake * (num9 * 2.5f));
				}
				if (local7 + 1 < (int)slotArray.Length) {
					local7++;
					num8 = slotArray.Length;
					continue;
				}
				break;
			}
		}

		private void Sound(Func<GrahamVRIAPSounds, AudioSource> which)
		{
			// Rebuilt from native code (token 0x060006CD, RVA 0x2F6D6F0)
			MonoBehaviour monoBehaviour;
			if (!(bool)purchaseButton) {
				monoBehaviour = this;
			} else {
				monoBehaviour = purchaseButton;
			}
			GrahamVRIAPSounds.Play(which, monoBehaviour.transform.position);
		}

		public GrahamVRScrapMachine()
		{
			// Rebuilt from native code (token 0x060006CE, RVA 0x2F6E8A8)
			offers = new Offer[0];
			slots = new Slot[0];
			tabs = new Tab[0];
			balanceTexts = new TMP_Text[0];
			gearIcons = new RectTransform[0];
			affordable = new Color(0.94f, 0.94f, 0.95f, 1f);
			priceOk = new Color(0.94f, 0.94f, 0.95f, 1f);
			tooExpensive = new Color(0.42f, 0.42f, 0.45f, 1f);
			priceBad = new Color(1f, 0.36f, 0.3f, 1f);
			accent = new Color(1f, 1f, 1f, 1f);
			selectedColour = new Color(1f, 1f, 1f, 1f);
			good = new Color(0.4f, 1f, 0.5f, 1f);
			bad = new Color(1f, 0.38f, 0.3f, 1f);
			dispenseKick = 0.3f; cooldown = 1.2f;
			selected = -1;
			visible = new List<int>();
		}
	}
}
