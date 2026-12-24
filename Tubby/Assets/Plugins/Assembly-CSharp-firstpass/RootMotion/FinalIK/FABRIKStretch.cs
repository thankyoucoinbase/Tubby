using UnityEngine;

namespace RootMotion.FinalIK
{
	public class FABRIKStretch : MonoBehaviour
	{
		public FABRIK ik;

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
