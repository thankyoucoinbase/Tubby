using System.Collections.Generic;
using Photon.Realtime;
using UnityEngine;

namespace Photon.Pun.Demo.Cockpit
{
	public class RegionListView : MonoBehaviour
	{
		public RegionListCell CellPrototype;

		private Dictionary<string, RegionListCell> regionCellList;

		public void OnEnable()
		{
			// Rebuilt from native code (token 0x06000145, RVA 0x5771C34)
			ResetList();
			CellPrototype.gameObject.SetActive(false);
		}

		public void OnRegionListUpdate(List<Region> regionList)
		{
			// Rebuilt from native code (token 0x06000146, RVA 0x57679A4)
			var local = 0;
			foreach (var current in regionList) {
				regionCellList[current.Code] = Instantiate(CellPrototype);
				regionCellList[current.Code].gameObject.SetActive(true);
				regionCellList[current.Code].transform.SetParent(CellPrototype.transform.parent, false);
				regionCellList[current.Code].AddToList(current, local);
				local++;
			}
		}

		public void ResetList()
		{
			// Rebuilt from native code (token 0x06000147, RVA 0x5768128)
			foreach (var current in regionCellList) {
				var value2 = current.Value;
				if (value2 == null) {
					continue;
				}
				Object.Destroy(value2.gameObject);
			}
			regionCellList = new Dictionary<string, RegionListCell>();
		}

		public RegionListView()
		{
			// Rebuilt from native code (token 0x06000148, RVA 0x5771C68)
			regionCellList = new Dictionary<string, RegionListCell>();
		}
	}
}
