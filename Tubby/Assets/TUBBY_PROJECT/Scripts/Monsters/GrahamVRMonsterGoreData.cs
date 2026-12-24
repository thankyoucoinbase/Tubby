using System;
using UnityEngine;

namespace GrahamVR.Bots
{
	public class GrahamVRMonsterGoreData : ScriptableObject
	{
		[Serializable]
		public class Cut
		{
			public string rootBone;

			public Mesh limb;

			public Vector3 stumpPos;

			public Vector3 stumpDir;

			public Vector3 endPos;

			public Vector3 endDir;

			public float stumpRadius;

			public float endRadius;

			public Quaternion bindLocalRotation;

			public Cut()
			{
				// Rebuilt from native code (token 0x0600083F, RVA 0x2F959EC): base constructor only
			}
		}

		public Mesh body;

		public Cut[] cuts;

		public GrahamVRMonsterGoreData()
		{
			// Rebuilt from native code (token 0x0600083E, RVA 0x2F95988)
			cuts = new Cut[0];
		}
	}
}
