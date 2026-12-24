namespace GrahamVR.Admin
{
	public abstract class GrahamVRAdminModule
	{
		internal bool ticking;

		public abstract string Tab { get; }

		public abstract string Name { get; }

		public virtual int Order
		{
			get
			{
				// Rebuilt from native code (token 0x06001047, RVA 0x3047228)
				return 0;
			}
		}

		public virtual bool DefaultOpen
		{
			get
			{
				// Rebuilt from native code (token 0x06001048, RVA 0x3047230)
				return true;
			}
		}

		public virtual bool Visible
		{
			get
			{
				// Rebuilt from native code (token 0x06001049, RVA 0x3047238)
				return true;
			}
		}

		public virtual string Description
		{
			get
			{
				// Rebuilt from native code (token 0x0600104A, RVA 0x3047240)
				return null;
			}
		}

		public virtual string Keywords
		{
			get
			{
				// Rebuilt from native code (token 0x0600104B, RVA 0x3047248)
				return null;
			}
		}

		public virtual bool Wide
		{
			get
			{
				// Rebuilt from native code (token 0x0600104C, RVA 0x3047250)
				return false;
			}
		}

		public GrahamVRAdminPanel Panel { get; private set; }

		protected GrahamVRAdminRig Rig
		{
			get
			{
				// Rebuilt from native code (token 0x0600104F, RVA 0x3047268)
				return Panel.Rig;
			}
		}

		internal bool Failed { get; set; }

		protected bool Ticking
		{
			get
			{
				// Rebuilt from native code (token 0x06001052, RVA 0x3047290)
				return ticking;
			}
			set
			{
				// Rebuilt from native code (token 0x06001053, RVA 0x3047298)
				if (ticking == value) return;
				ticking = value;
				if (Panel == null) return;
				Panel.SetTicking(this, value);
			}
		}

		internal void Attach(GrahamVRAdminPanel panel)
		{
			// Rebuilt from native code (token 0x06001054, RVA 0x304745C)
			Panel = panel;
			this.OnInit();
		}

		protected virtual void OnInit()
		{
			// Rebuilt from native code (token 0x06001055, RVA 0x3047480)

		}

		public abstract void OnGUI(GrahamVRAdminGui gui);

		public virtual void OnUpdate()
		{
			// Rebuilt from native code (token 0x06001057, RVA 0x3047484)

		}

		public virtual void OnFixedUpdate()
		{
			// Rebuilt from native code (token 0x06001058, RVA 0x3047488)

		}

		public virtual void OnLateUpdate()
		{
			// Rebuilt from native code (token 0x06001059, RVA 0x304748C)

		}

		public virtual void OnPanelOpened()
		{
			// Rebuilt from native code (token 0x0600105A, RVA 0x3047490)

		}

		public virtual void OnPanelClosed()
		{
			// Rebuilt from native code (token 0x0600105B, RVA 0x3047494)

		}

		public virtual void OnTabShown()
		{
			// Rebuilt from native code (token 0x0600105C, RVA 0x3047498)

		}

		public virtual void OnTabHidden()
		{
			// Rebuilt from native code (token 0x0600105D, RVA 0x304749C)

		}

		public virtual void OnShutdown()
		{
			// Rebuilt from native code (token 0x0600105E, RVA 0x30474A0)

		}

		protected void Notify(string message)
		{
			// Rebuilt from native code (token 0x0600105F, RVA 0x30474A4)
			if (Panel == null) return;
			Panel.Notify(message);
		}

		internal void ForceStopTicking()
		{
			// Rebuilt from native code (token 0x06001060, RVA 0x3047714)
			ticking = false;
		}
	}
}
