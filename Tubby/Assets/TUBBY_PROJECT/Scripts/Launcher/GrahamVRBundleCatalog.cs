using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Networking
{
	[CreateAssetMenu(menuName = "Graham Company/Bundle Catalog", fileName = "BundleCatalog")]
	public class GrahamVRBundleCatalog : ScriptableObject
	{
		[Serializable]
		public class Bundle
		{
			public string Id;

			public string DisplayName;

			[TextArea]
			public string Description;

			public string Sku;

			public string[] GrantItems;

			public int Gold;

			public Sprite Render;

			public Bundle()
			{
				// Rebuilt from native code (token 0x06000B54, RVA 0x2FCA0E4)
				GrantItems = new string[0];
			}
		}

		public List<Bundle> Bundles;

		public static bool IsShown(Bundle b)
		{
			// Rebuilt from native code (token 0x06000B51, RVA 0x2FC9ED0)
			bool flag;
			if (b != null) {
				if (!String.IsNullOrEmpty(b.Id)) {
					if (b.Render == null) {
						if (b.GrantItems != null) {
							flag = b.GrantItems.Length != 0;
							return flag;
						}
					} else {
						flag = true;
						return flag;
					}
				}
			}
			flag = false;
			return flag;
		}

		public Bundle Find(string id)
		{
			// Rebuilt from native code (token 0x06000B52, RVA 0x2FC9F70)
			return Bundles.Find(b => {
				if (b == null) {
					return false;
				}
				return b.Id == id;
			});
		}

		public GrahamVRBundleCatalog()
		{
			// Rebuilt from native code (token 0x06000B53, RVA 0x2FCA05C)
			Bundles = new List<Bundle>();
		}
	}
}
