using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	public class UniversalPoser : Poser
	{
		[Serializable]
		public class Map
		{
			public Transform bone;

			[HideInInspector]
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

			public void Update(float localRotationWeight, float localPositionWeight, Vector3 targetAxis1, Vector3 targetAxis2, Vector3 axis1, Vector3 axis2)
			{
			}

			public void BlendFromLastPose(float lerpTimer)
			{
			}
		}

		[Tooltip("Choose 2 axes of a finger bone. For example 1 pointing towards the next finger and 2 pointing up. Select a finger bone in the InteractionTarget hierarchy and see which local axis points towards the next bone and which local axis points up and set targetAxis1 and targetAxis2 accordingly. Then select a finger in this poser's hierarchy and do the same for axis1 and axis2.")]
		public Vector3 targetAxis1;

		[Tooltip("Choose 2 axes of a finger bone. For example 1 pointing towards the next finger and 2 pointing up. Select a finger bone in the InteractionTarget hierarchy and see which local axis points towards the next bone and which local axis points up and set targetAxis1 and targetAxis2 accordingly. Then select a finger in this poser's hierarchy and do the same for axis1 and axis2.")]
		public Vector3 targetAxis2;

		[Tooltip("Choose 2 axes of a finger bone. For example 1 pointing towards the next finger and 2 pointing up. Select a finger bone in the InteractionTarget hierarchy and see which local axis points towards the next bone and which local axis points up and set targetAxis1 and targetAxis2 accordingly. Then select a finger in this poser's hierarchy and do the same for axis1 and axis2.")]
		public Vector3 axis1;

		[Tooltip("Choose 2 axes of a finger bone. For example 1 pointing towards the next finger and 2 pointing up. Select a finger bone in the InteractionTarget hierarchy and see which local axis points towards the next bone and which local axis points up and set targetAxis1 and targetAxis2 accordingly. Then select a finger in this poser's hierarchy and do the same for axis1 and axis2.")]
		public Vector3 axis2;

		[Tooltip("List of bones must match InteractionTarget's list of bones in both array size and hierarchy.")]
		public Map[] bones;

		public override void AutoMapping()
		{
		}

		public override void AutoMapping(Transform[] bones)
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
