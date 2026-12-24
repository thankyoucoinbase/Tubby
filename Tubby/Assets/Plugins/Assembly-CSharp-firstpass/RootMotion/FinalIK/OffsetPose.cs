using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	public class OffsetPose : MonoBehaviour
	{
		[Serializable]
		public class EffectorLink
		{
			[Tooltip("The effector type (this is just an enum)")]
			public FullBodyBipedEffector effector;

			[Tooltip("Offset of the effector in this pose")]
			public Vector3 offset;

			[Tooltip("Pin position relative to the solver root Transform")]
			public Vector3 pin;

			[Tooltip("Pin weight vector")]
			public Vector3 pinWeight;

			[Tooltip("Only applies for end effectors (hands, feet)")]
			public Vector3 rotationOffset;

			public void Apply(IKSolverFullBodyBiped solver, float weight, Quaternion rotation)
			{
			}
		}

		public EffectorLink[] effectorLinks;

		public void Apply(IKSolverFullBodyBiped solver, float weight)
		{
		}

		public void Apply(IKSolverFullBodyBiped solver, float weight, Quaternion rotation)
		{
		}
	}
}
