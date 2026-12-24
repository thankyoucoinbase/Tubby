using UnityEngine;

namespace RootMotion.FinalIK
{
	public abstract class Poser : SolverManager
	{
		public Transform poseRoot;

		[Range(0f, 1f)]
		public float weight;

		[Range(0f, 1f)]
		public float localRotationWeight;

		[Range(0f, 1f)]
		public float localPositionWeight;

		private bool initiated;

		protected Transform nextPoseRoot;

		protected bool storeCurrentPoseFlag;

		private bool isLerping;

		private float lerpTimer;

		private Transform[] autoMappingBones;

		private float blendSpeed;

		public abstract void AutoMapping();

		public virtual void AutoMapping(Transform[] bones)
		{
		}

		public void UpdateManual(float deltaTime)
		{
		}

		public void SetPoseRoot(Transform newPoseRoot, Transform[] autoMappingBones, float blendSpeed)
		{
		}

		protected abstract void InitiatePoser();

		protected abstract void UpdatePoser();

		protected abstract void StoreCurrentPose();

		protected abstract void BlendFromLastPose(float lerpTimer);

		protected abstract void FixPoserTransforms();

		private void UpdateLerping(float deltaTime)
		{
		}

		protected override void UpdateSolver()
		{
		}

		private void OnStoreCurrentPoseFlag()
		{
		}

		protected override void InitiateSolver()
		{
		}

		protected override void FixTransforms()
		{
		}
	}
}
