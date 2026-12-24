using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrahamVR.Admin
{
	[CreateAssetMenu(menuName = "Graham/Admin Panel Wire Library", fileName = "GrahamAdminWireLibrary")]
	public sealed class GrahamVRAdminWireLibrary : ScriptableObject
	{
		[Serializable]
		public struct Entry
		{
			public Mesh source;

			public Mesh wire;
		}

		public List<Entry> entries;

		[NonSerialized]
		private Dictionary<Mesh, Mesh> lookup;

		public Mesh Find(Mesh source)
		{
			// Rebuilt from native code (token 0x06001157, RVA 0x3073560)
			if (source == null)
			{
				return null;
			}
			if (lookup == null || lookup.Count != entries.Count)
			{
				lookup = new Dictionary<Mesh, Mesh>(entries.Count);
				for (int i = 0; i < entries.Count; i++)
				{
					if (entries[i].source == null || entries[i].wire == null)
					{
						continue;
					}
					lookup[entries[i].source] = entries[i].wire;
				}
			}
			return lookup.TryGetValue(source, out Mesh wire) ? wire : null;
		}

		public bool Contains(Mesh source)
		{
			// Rebuilt from native code (token 0x06001158, RVA 0x30737EC)
			int count;
			var local = 0;
			while (true) {
				count = entries.Count;
				if (local >= count) {
					break;
				}
				if (entries[local].source == source) {
					if (entries[local].wire != null) {
						break;
					}
				}
				local++;
			}
			return local < count;
		}

		public void ClearLookup()
		{
			// Rebuilt from native code (token 0x06001159, RVA 0x3073904)
			lookup = null;
		}

		public GrahamVRAdminWireLibrary()
		{
			// Rebuilt from native code (token 0x0600115A, RVA 0x3073910)
			entries = new List<Entry>();
		}
	}
}
