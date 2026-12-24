using System;
using System.Collections;
using Oculus.Platform;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GrahamVR.Networking
{
	public class GrahamVRATM : MonoBehaviour
	{
		[Serializable]
		public class Pack
		{
			public string sku;

			public int gold;

			public string tag;

			public GrahamVRATMKey key;

			public TMP_Text goldText;

			public TMP_Text priceText;

			public TMP_Text tagText;

			public Graphic rowFrame;

			public Graphic arrow;

			[NonSerialized]
			public string price;
		}

		public enum State
		{
			Idle = 0,
			Packs = 1,
			Busy = 2,
			Done = 3,
			Failed = 4
		}

		[Header("Screens")]
		public GameObject idleScreen;

		public GameObject packsScreen;

		public GameObject busyScreen;

		public GameObject doneScreen;

		public GameObject failedScreen;

		[Header("Idle")]
		public RectTransform logo;

		public float logoSpinSpeed;

		public TMP_Text touchText;

		[Header("Packs")]
		public Pack[] packs;

		public TMP_Text[] balanceTexts;

		[Header("Busy / done")]
		public RectTransform busyCoin;

		public RectTransform busyBar;

		public float busyBarTravel;

		public TMP_Text busyText;

		public TMP_Text busyAmount;

		public TMP_Text doneAmount;

		public TMP_Text doneBalance;

		public RectTransform doneBurst;

		public TMP_Text failedText;

		[Header("Timing")]
		public float packsTimeout;

		public float doneTime;

		public float failedTime;

		public float serverTimeout;

		[Header("Look")]
		public Color liveColour;

		public Color sleepColour;

		private static bool checkoutOpen;

		private float stateSince;

		private float lastPress;

		private int picked;

		private Coroutine flow;

		public State Current { get; private set; }

		private void Start()
		{
			// Rebuilt from native code (token 0x0600084C, RVA 0x2F96A84)
			for (int local = 0; local < packs.Length; local++) {
				int k = local;
				if (packs[local] != null) {
					if ((bool)packs[local].key) {
						var key = packs[local].key;
						key.Pressed += () => this.Press(k);
					}
				}
			}
			GrahamVRPlayFab.Changed += RefreshBalance;
			GrahamVRPlayFab.InventoryUpdated += RefreshBalance;
			GrahamVRMetaStore.Changed += FetchPrices;
			var packArray = packs;
			if (!(packArray.Length < 1)) {
				var local2 = 0;
				var num = packArray.Length & 0xFFFFFFFF;
				while (true) {
					if (packArray[local2] != null) {
						var array = new string[] { packArray[local2].sku };
						GrahamVRMetaStore.Want(array);
					}
					if (local2 + 1 < (int)packArray.Length) {
						local2 = local2 + 1; num = packArray.Length;
						continue;
					}
					break;
				}
			}
			FetchPrices();
			DrawPacks();
			Show(State.Idle);
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x0600084D, RVA 0x2F975B4)
			GrahamVRPlayFab.Changed -= RefreshBalance;
			GrahamVRPlayFab.InventoryUpdated -= RefreshBalance;
			GrahamVRMetaStore.Changed -= FetchPrices;
		}

		private void Press(int i)
		{
			// Rebuilt from native code (token 0x0600084E, RVA 0x2F977BC)
			lastPress = Time.time;
			switch (Current) {
			case State.Idle:
				Sound(x => x.Press);
				Show(State.Packs);
				break;
			case State.Packs:
				if (i >= 0 && i < packs.Length && packs[i] != null && !String.IsNullOrWhiteSpace(packs[i].sku)) {
					picked = i;
					Buy();
				} else {
					Sound(x => x.Denied);
				}
				break;
			case State.Done:
			case State.Failed:
				Sound(x => x.Press);
				picked = -1;
				Show(State.Idle);
				break;
			default:
				Sound(x => x.Denied);
				break;
			}
		}

		private void Buy()
		{
			// Rebuilt from native code (token 0x0600084F, RVA 0x2F97B20)
			if (picked < 0 || picked >= packs.Length || packs[picked] == null || GrahamVRATM.checkoutOpen) {
				Sound(x => x.Denied); return;
			}
			if (flow != null) {
				StopCoroutine(flow);
			}
			flow = StartCoroutine(BuyFlow(packs[picked]));
		}

		private void Show(State s)
		{
			// Rebuilt from native code (token 0x06000850, RVA 0x2F973E8)
			Current = s;
			stateSince = Time.time;
			lastPress = Time.time;
			if ((bool)idleScreen) {
				idleScreen.SetActive(s == State.Idle);
			}
			if ((bool)packsScreen) {
				packsScreen.SetActive(s == State.Packs);
			}
			if ((bool)busyScreen) {
				busyScreen.SetActive(s == State.Busy);
			}
			if ((bool)doneScreen) {
				doneScreen.SetActive(s == State.Done);
			}
			if ((bool)failedScreen) {
				failedScreen.SetActive(s == State.Failed);
			}
			bool num;
			if (s == State.Packs) {
				DrawPacks();
				num = true;
			} else if (s != State.Idle) {
				num = false;
			} else {
				picked = -1;
				num = false;
			}
			LightRows(num);
			RefreshBalance();
		}

		private void LightRows(bool live)
		{
			// Rebuilt from native code (token 0x06000851, RVA 0x2F97D48)
			var packArray = packs;
			if (packArray.Length < 1) return;
			var local = 0;
			var num = packArray.Length & 0xFFFFFFFF;
			bool flag;
			while (true) {
				var pack = packArray[local];
				if (pack != null) {
					if (!live) {
						flag = false;
					} else {
						flag = !String.IsNullOrWhiteSpace(pack.sku);
					}
					if ((bool)pack.rowFrame) {
						pack.rowFrame.color = new Color((flag ? liveColour.r : sleepColour.r), (flag ? liveColour.g : sleepColour.g), (flag ? liveColour.b : sleepColour.b), (flag ? liveColour.a : sleepColour.a));
					}
					if ((bool)pack.arrow) {
						pack.arrow.gameObject.SetActive(flag);
					}
				}
				if (local + 1 < (int)packArray.Length) {
					local++;
					num = packArray.Length;
					continue;
				}
				break;
			}
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000852, RVA 0x2F98084)
			var time = Time.time;
			if (Current <= State.Packs) {
				if (Current == State.Idle) {
					if ((bool)logo) {
						var time2 = Time.time;
						var num2 = Mathf.Cos(Time.time * logoSpinSpeed);
						var num3 = Mathf.Sin(time2 * 1.7f);
						logo.localScale = new Vector3((Mathf.Abs(num2) < 0.04f ? 0.04f : Mathf.Abs(num2)) * (num3 * 0.03f + 1f), num3 * 0.03f + 1f, num3 * 0.03f + 1f);
					}
					if (!(bool)touchText) return;
					var num4 = Mathf.Sin(Time.time * 2.2f);
					touchText.alpha = Mathf.Abs(num4) * 0.55f + 0.45f;
					return;
				}
				if (Current != State.Packs) return;
				if (Time.time - lastPress > packsTimeout) {
					Show(State.Idle);
					return;
				}
				return;
			}
			if (Current == State.Busy) {
				if ((bool)busyCoin) {
					var num5 = Mathf.Cos(Time.time * 5f);
					busyCoin.localScale = new Vector3((Mathf.Abs(num5) < 0.06f ? 0.06f : Mathf.Abs(num5)), 1f, 1f);
				}
				if (!(bool)busyBar) return;
				var anchoredPosition = busyBar.anchoredPosition;
				var num6 = Mathf.Sin(Time.time * 2.2f);
				busyBar.anchoredPosition = new Vector2(num6 * busyBarTravel, anchoredPosition.y);
				return;
			}
			var local = time - stateSince;
			float num;
			if (Current == State.Done) {
				if ((bool)doneBurst) {
					var local2 = (1f - ((local / 0.6f) < 0 ? 0 : (local / 0.6f > 1f ? 1f : local / 0.6f))) * (1f - ((local / 0.6f) < 0 ? 0 : (local / 0.6f > 1f ? 1f : local / 0.6f)));
					doneBurst.localScale = new Vector3(((1f - local2) < 0 ? 0.3f : (1f - local2 > 1f ? 1f : 1f - local2) * 0.95f + 0.3f) * Vector3.one.x, ((1f - local2) < 0 ? 0.3f : (1f - local2 > 1f ? 1f : 1f - local2) * 0.95f + 0.3f) * Vector3.one.y, ((1f - local2) < 0 ? 0.3f : (1f - local2 > 1f ? 1f : 1f - local2) * 0.95f + 0.3f) * Vector3.one.z);
					doneBurst.localRotation = Quaternion.Euler(0f, 0f, local * 25f);
					var graphic = doneBurst.GetComponent<Graphic>();
					if ((bool)graphic) {
						var color = graphic.color;
						graphic.color = new Color(color.r, color.g, color.b, (((local / 0.6f) < 0 ? 0 : (local / 0.6f > 1f ? 1f : local / 0.6f)) < 0 ? 0 : ((local / 0.6f) < 0 ? 0 : (local / 0.6f > 1f ? 1f : local / 0.6f))) * -0.71999997f + 0.9f);
					}
				}
				num = doneTime;
			} else {
				if (Current != State.Failed) return;
				num = failedTime;
			}
			if (!(local > num)) return;
			Show(State.Idle);
		}

		private IEnumerator BuyFlow(Pack p)
		{
			// Rebuilt from native code (token 0x06000853, RVA 0x2F97CC0; MoveNext 0x2F98F8C)
			Sound(x => x.Press);
			Show(State.Busy);
			if ((bool)busyText) {
				busyText.text = "OPENING CHECKOUT...";
			}
			if ((bool)busyAmount) {
				busyAmount.text = N(p.gold) + " GD";
			}
			if (!Core.IsInitialized()) {
				Fail("META ISN'T READY");
				GrahamVRPurchaseNotice.Failed(N(p.gold) + " GD", "Meta isn't ready yet.", transform.position);
				yield break;
			}
			bool paid = false;
			bool finished = false;
			checkoutOpen = true;
			IAP.LaunchCheckoutFlow(p.sku).OnComplete(msg => {
				checkoutOpen = false;
				paid = !msg.IsError;
				if (msg.IsError) {
					Debug.LogWarning("[Graham ATM] Checkout: " + msg.GetError().Message);
				}
				finished = true;
			});
			float giveUp = Time.time + 600f;
			while (!finished && Time.time < giveUp) {
				yield return null;
			}
			checkoutOpen = false;
			if (!paid) {
				Fail("PURCHASE CANCELLED");
				GrahamVRPurchaseNotice.Failed(N(p.gold) + " GD", null, transform.position);
				yield break;
			}
			if ((bool)busyText) {
				busyText.text = "CHECKING PURCHASE...";
			}
			finished = false;
			int got = 0;
			GrahamVRPlayFab.RedeemGoldPacks(g => {
				got = g;
				finished = true;
			});
			giveUp = Time.time + serverTimeout;
			while (!finished && Time.time < giveUp) {
				yield return null;
			}
			if (got < 1) {
				Fail("PAID! YOUR GOLD ARRIVES\nON YOUR NEXT LOGIN");
				GrahamVRPurchaseNotice.Show("PURCHASE PENDING", "Paid! Your " + N(p.gold) + " GD arrives on your next login.", GrahamVRPurchaseNotice.Kind.Info, transform.position);
				yield break;
			}
			Done(got, GrahamVRPlayFab.Gold);
		}

		private void Done(int gold, int balance)
		{
			// Rebuilt from native code (token 0x06000854, RVA 0x2F98564)
			Sound(x => x.Purchased);
			GrahamVRPurchaseNotice.Success(N(gold) + " GD", transform.position);
			Show(State.Done);
			if (flow != null) {
				StopCoroutine(flow);
			}
			flow = StartCoroutine(CountUp(gold, balance));
		}

		private IEnumerator CountUp(int gold, int balance)
		{
			// Rebuilt from native code (token 0x06000855, RVA 0x2F987B4; MoveNext 0x2F997FC)
			float t = 0f;
			while (t < 1f) {
				t += Time.deltaTime / 1.4f;
				float eased = 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f);
				if ((bool)doneAmount) {
					doneAmount.text = "+" + N(Mathf.RoundToInt(eased * gold)) + " GD";
					doneAmount.transform.localScale = Vector3.one * (1f + Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI) * 0.12f);
				}
				yield return null;
			}
			if ((bool)doneAmount) {
				doneAmount.text = "+" + N(gold) + " GD";
				doneAmount.transform.localScale = Vector3.one;
			}
			if ((bool)doneBalance) {
				doneBalance.text = "NEW BALANCE  " + N(balance) + " GD";
			}
		}

		private void Fail(string why)
		{
			// Rebuilt from native code (token 0x06000856, RVA 0x2F9885C)
			Sound(x => x.Failed);
			Show(State.Failed);
			if (!(bool)failedText) return;
			failedText.text = why;
		}

		private string Price(Pack p)
		{
			// Rebuilt from native code (token 0x06000857, RVA 0x2F989B8)
			return String.IsNullOrEmpty(p.price) ? "" : p.price;
		}

		private void FetchPrices()
		{
			// Rebuilt from native code (token 0x06000858, RVA 0x2F97114)
			string text = default;
			var packArray = packs;
			if (!(packArray.Length < 1)) {
				var local = 0;
				var num = packArray.Length & 0xFFFFFFFF;
				while (true) {
					var pack = packArray[local];
					if (pack != null) {
						if (GrahamVRMetaStore.TryPrice(pack.sku, out text)) {
							pack.price = text;
						}
					}
					if (local + 1 < (int)packArray.Length) {
						local++;
						num = packArray.Length;
						continue;
					}
					break;
				}
			}
			DrawPacks();
		}

		private void DrawPacks()
		{
			// Rebuilt from native code (token 0x06000859, RVA 0x2F971F4)
			var packArray = packs;
			if (packArray.Length < 1) return;
			var local = 0;
			var num = packArray.Length & 0xFFFFFFFF;
			while (true) {
				var pack = packArray[local];
				if (pack != null) {
					if ((bool)pack.goldText) {
						pack.goldText.text = GrahamVRATM.N(pack.gold) + " GD";
					}
					if ((bool)pack.priceText) {
						pack.priceText.text = Price(pack);
					}
					if ((bool)pack.tagText) {
						pack.tagText.text = (pack.tag == null ? "" : pack.tag);
						pack.tagText.gameObject.SetActive(!String.IsNullOrEmpty(pack.tag));
					}
				}
				if (local + 1 < (int)packArray.Length) {
					local++;
					num = packArray.Length;
					continue;
				}
				break;
			}
		}

		private void RefreshBalance()
		{
			// Rebuilt from native code (token 0x0600085A, RVA 0x2F97ED4)
			string text;
			if (!GrahamVRPlayFab.LoggedIn) {
				text = "NOT SIGNED IN";
			} else {
				text = "BALANCE  " + GrahamVRATM.N(GrahamVRPlayFab.Gold) + " GD";
			}
			var tmP_TextArray = balanceTexts;
			if (tmP_TextArray.Length < 1) return;
			var local = 0;
			var num = tmP_TextArray.Length & 0xFFFFFFFF;
			while (true) {
				var tmP_Text = tmP_TextArray[local];
				if ((bool)tmP_Text) {
					tmP_Text.text = text;
				}
				if (local + 1 < (int)tmP_TextArray.Length) {
					local++;
					num = tmP_TextArray.Length;
					continue;
				}
				break;
			}
		}

		private static string N(int v)
		{
			// Rebuilt from native code (token 0x0600085B, RVA 0x2F98734)
			return v.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
		}

		private void Sound(Func<GrahamVRIAPSounds, AudioSource> which)
		{
			// Rebuilt from native code (token 0x0600085C, RVA 0x2F97AF4)
			GrahamVRIAPSounds.Play(which, this.transform.position);
		}

		public GrahamVRATM()
		{
			// Rebuilt from native code (token 0x0600085D, RVA 0x2F98C5C)
			logoSpinSpeed = 1.1f;
			packs = new Pack[4];
			balanceTexts = new TMP_Text[0];
			busyBarTravel = 0.1f;
			packsTimeout = 45f; doneTime = 5f; failedTime = 3.5f; serverTimeout = 25f;
			liveColour = new Color(1f, 0.8f, 0.22f, 1f);
			sleepColour = new Color(1f, 1f, 1f, 0.22f);
			picked = -1;
		}
	}
}
