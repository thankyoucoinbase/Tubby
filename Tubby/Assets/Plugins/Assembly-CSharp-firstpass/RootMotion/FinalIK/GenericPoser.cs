using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	public class GenericPoser : Poser
	{
		[Serializable]
		public class Map
		{
			public Transform bone;

			public Transform target;

			private Vector3 defaultLocalPosition;

			private Quaternion defaultLocalRotation;

			private Vector3 lerpLocalPosition;

			private Quaternion lerpLocalRotation;

			public Map(Transform bone, Transform target)
			{
			}

			public void StoreDefaultState()
			{
			}

			public void StoreCurrentPose()
			{
			}

			public void FixTransform()
			{
			}

			public void Update(float localRotationWeight, float localPositionWeight)
			{
			}

			public void BlendFromLastPose(float lerpTimer)
			{
			}
		}

		public Map[] maps;

		[ContextMenu("Auto-Mapping")]
		public override void AutoMapping()
		{
		}

		protected override void InitiatePoser()
		{
		}

		protected override void UpdatePoser()
		{
		}

		protected override void StoreCurrentPose()
		{
		}

		protected override void BlendFromLastPose(float lerpTimer)
		{
		}

		protected override void FixPoserTransforms()
		{
		}

		private void StoreDefaultState()
		{
		}

		private Transform GetTargetNamed(string tName, Transform[] array)
		{
			return null;
		}
	}
}
