using TMPro;
using UnityEngine;

namespace GrahamVR.Quests
{
	public class GrahamVRQuestClaimButton : MonoBehaviour
	{
		public TMP_Text label;

		public Transform fill;

		public Renderer[] edges;

		public float holdSeconds;

		private GrahamVRQuests.Quest quest;

		private float progress;

		private float cooldownUntil;

		private int handsInside;

		private MaterialPropertyBlock block;

		private Vector3 fillScale;

		private static readonly Color Dim;

		private static readonly Color Ready;

		private static readonly Color Done;

		private bool Claimable
		{
			get
			{
				// Rebuilt from native code (token 0x06000726, RVA 0x2F73850)
				if (quest == null || quest.progress < quest.goal || quest.claimed) {
					return false;
				}
				return Time.time >= cooldownUntil;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000724, RVA 0x2F73504)
			if (!(bool)fill) return;
			fillScale = fill.localScale;
			SetFill(0);
		}

		public void Set(GrahamVRQuests.Quest q)
		{
			// Rebuilt from native code (token 0x06000725, RVA 0x2F73208)
			quest = q;
			string text;
			string text2;
			if ((bool)label) {
				var tmP_Text = label;
				if (q == null) {
					text = "";
					text2 = text;
					tmP_Text.text = text2;
				} else if (!q.claimed) {
					if (q.progress >= q.goal) {
						text = "CLAIM";
						text2 = text;
						tmP_Text.text = text2;
					} else {
						text2 = q.progress.ToString() + " / " + q.goal.ToString();
						tmP_Text.text = text2;
					}
				} else {
					text = "Claimed";
					text2 = text;
					tmP_Text.text = text2;
				}
			}
			float b;
			float a;
			float r;
			float g;
			if (q != null) {
				if (!q.claimed) {
					if (q.progress >= q.goal) {
						b = GrahamVRQuestClaimButton.Ready.b;
						a = GrahamVRQuestClaimButton.Ready.a;
						r = GrahamVRQuestClaimButton.Ready.r;
						g = GrahamVRQuestClaimButton.Ready.g;
						Tint(new Color(r, g, b, a));
						return;
					}
				} else {
					b = GrahamVRQuestClaimButton.Done.b;
					a = GrahamVRQuestClaimButton.Done.a;
					r = GrahamVRQuestClaimButton.Done.r;
					g = GrahamVRQuestClaimButton.Done.g;
					Tint(new Color(r, g, b, a));
					return;
				}
			}
			b = GrahamVRQuestClaimButton.Dim.b;
			a = GrahamVRQuestClaimButton.Dim.a;
			r = GrahamVRQuestClaimButton.Dim.r;
			g = GrahamVRQuestClaimButton.Dim.g;
			Tint(new Color(r, g, b, a));
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000727, RVA 0x2F73898)
			if (handsInside < 1 || !this.Claimable) {
				if (progress <= 0) return;
				var deltaTime = Time.deltaTime;
				var local = (!(Mathf.Abs(0 - progress) <= deltaTime + deltaTime) ? progress + (!(0 - progress >= 0) ? -(deltaTime + deltaTime) : deltaTime + deltaTime) : 0);
				progress = local;
				SetFill(local);
				if (!(!(progress <= 0))) {
					Set(quest);
				}
			} else {
				var local2 = progress + Time.deltaTime / holdSeconds;
				progress = local2;
				SetFill(local2);
				Tint(new Color(1f, 1f, 1f, Mathf.Sin(Time.time * 18f) * 0.4f + 0.6f));
			}
			if (progress >= 1f) {
				progress = 0f;
				SetFill(0);
				cooldownUntil = Time.time + 3f;
				GrahamVRUISound.Play(this.transform.position);
				GrahamVRQuests.Claim(quest.id, this.transform.position);
				Set(quest);
			}
		}

		private void OnTriggerEnter(Collider other)
		{
			// Rebuilt from native code (token 0x06000728, RVA 0x2F73C30)
			if (!other.CompareTag("HandTag"))
			{
				return;
			}
			if (handsInside++ == 0 && quest != null && !Claimable && Time.time >= cooldownUntil)
			{
				cooldownUntil = Time.time + 1.5f;
				GrahamVRUISound.Play(transform.position);
				GrahamVRPurchaseNotice.Show("QUEST", quest.claimed ? "Already claimed this week" : quest.progress + "/" + quest.goal + " - not done yet", GrahamVRPurchaseNotice.Kind.Info, transform.position);
			}
		}

		private void OnTriggerExit(Collider other)
		{
			// Rebuilt from native code (token 0x06000729, RVA 0x2F73E08)
			if (!other.CompareTag("HandTag")) return;
			handsInside = System.Math.Max((int)(handsInside - 1), 0);
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x0600072A, RVA 0x2F73E78)
			handsInside = 0;
			progress = 0f;
			SetFill(0);
		}

		private void SetFill(float t)
		{
			// Rebuilt from native code (token 0x0600072B, RVA 0x2F7359C)
			if (!(bool)fill) return;
			fill.gameObject.SetActive((t < 0 ? 0 : (t > 1f ? 1f : t)) > 0.001f);
			fill.localScale = new Vector3((t < 0 ? 0 : (t > 1f ? 1f : t)) * fillScale.x, fillScale.y, fillScale.z);
			fill.localPosition = new Vector3(fillScale.x * 0.5f - (t < 0 ? 0 : (t > 1f ? 1f : t)) * (fillScale.x * 0.5f), fill.localPosition.y, fill.localPosition.z);
		}

		private void Tint(Color c)
		{
			// Rebuilt from native code (token 0x0600072C, RVA 0x2F736D4)
			var rendererArray2 = edges;
			if (rendererArray2 == null) return;
			Renderer[] rendererArray;
			if (block != null) {
				rendererArray = rendererArray2;
			} else {
				block = new MaterialPropertyBlock();
				rendererArray = edges;
			}
			if (rendererArray.Length < 1) return;
			var local = 0;
			var num = rendererArray.Length & 0xFFFFFFFF;
			while (true) {
				var renderer = rendererArray[local];
				if ((bool)renderer) {
					renderer.GetPropertyBlock(block);
					block.SetColor("_Color", c);
					renderer.SetPropertyBlock(block);
				}
				if (local + 1 < (int)rendererArray.Length) {
					local++;
					num = rendererArray.Length;
					continue;
				}
				break;
			}
		}

		public GrahamVRQuestClaimButton()
		{
			// Rebuilt from native code (token 0x0600072D, RVA 0x2F73E88)
			holdSeconds = 1.6f;
		}

		static GrahamVRQuestClaimButton()
		{
			// Rebuilt from native code (token 0x0600072E, RVA 0x2F73E9C)
			GrahamVRQuestClaimButton.Dim = new Color(1f, 1f, 1f, 0.35f);
			GrahamVRQuestClaimButton.Ready = new Color(1f, 1f, 1f, 0.9f);
			GrahamVRQuestClaimButton.Done = new Color(1f, 1f, 1f, 0.2f);
		}
	}
}
