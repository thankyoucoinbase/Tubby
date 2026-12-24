using System.Collections.Generic;
using UnityEngine;

public class ftLocalStorage : ScriptableObject
{
	[SerializeField]
	public List<string> modifiedAssetPathList;

	[SerializeField]
	public List<int> modifiedAssetPaddingHash;

	public ftLocalStorage()
	{
		// Rebuilt from native code (token 0x06000045, RVA 0x319DD84)
		modifiedAssetPathList = new List<string>();
		modifiedAssetPaddingHash = new List<int>();
	}
}
