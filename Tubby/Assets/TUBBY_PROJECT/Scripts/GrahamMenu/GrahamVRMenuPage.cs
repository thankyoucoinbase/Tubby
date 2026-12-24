using UnityEngine;

namespace GrahamVR.Company
{
	public abstract class GrahamVRMenuPage : MonoBehaviour
	{
		[SerializeField]
		[HideInInspector]
		private bool embedded;

		private float nextRefresh;

		protected GrahamVRMenu Menu { get; private set; }

		protected virtual float RefreshInterval
		{
			get
			{
				// Rebuilt from native code (token 0x06001479, RVA 0x30B21C0)
				return 0.5f;
			}
		}

		protected bool Embedded
		{
			get
			{
				// Rebuilt from native code (token 0x0600147A, RVA 0x30B21C8)
				return embedded;
			}
		}

		public void Build(GrahamVRMenu menu, bool insidePage = false)
		{
			// Rebuilt from native code (token 0x0600147B, RVA 0x30B21D0)
			Menu = menu;
			embedded = insidePage;
			this.BuildUI((RectTransform)this.transform);
		}

		public void Bind(GrahamVRMenu menu)
		{
			// Rebuilt from native code (token 0x0600147C, RVA 0x30B2274)
			Menu = menu;
			this.OnBind();
			if (!this.isActiveAndEnabled) return;
			this.Refresh();
		}

		protected abstract void BuildUI(RectTransform root);

		protected abstract void OnBind();

		public abstract void Refresh();

		protected virtual void OnEnable()
		{
			// Rebuilt from native code (token 0x06001480, RVA 0x30B22C0)
			if (Menu != null) {
				this.Refresh();
			}
			nextRefresh = Time.unscaledTime + this.RefreshInterval;
		}

		protected virtual void Update()
		{
			// Rebuilt from native code (token 0x06001481, RVA 0x30B2364)
			if (Menu == null) return;
			if (Time.unscaledTime < nextRefresh) return;
			nextRefresh = Time.unscaledTime + RefreshInterval;
			Refresh();
		}
	}
}
