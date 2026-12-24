using UnityEngine;

namespace RootMotion.FinalIK
{
	public class CCDStretch : MonoBehaviour
	{
		public CCDIK ik;

		[Range(0f, 0.999f)]
		public float maxSquash;

		public float maxStretch;

		private Vector3[] defaultLocalPositions;

		private void Start()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
