using System;
using System.Collections.Generic;
using UnityEngine;

namespace RootMotion.FinalIK
{
	[Serializable]
	public class InteractionEffector
	{
		private Poser poser;

		private IKEffector effector;

		private float timer;

		private float length;

		private float weight;

		private float fadeInSpeed;

		private float defaultPositionWeight;

		private float defaultRotationWeight;

		private float defaultPull;

		private float defaultReach;

		private float defaultPush;

		private float defaultPushParent;

		private float defaultBendGoalWeight;

		private float defaultPoserWeight;

		private float resetTimer;

		private float prevPositionWeight;

		private float prevRotationWeight;

		private float prevRotateBoneWeight;

		private float prevPull;

		private float prevReach;

		private float prevPush;

		private float prevPushParent;

		private float prevBendGoalWeight;

		private float prevPoserWeight;

		private float switchTimer;

		private bool positionWeightUsed;

		private bool rotationWeightUsed;

		private bool pullUsed;

		private bool reachUsed;

		private bool pushUsed;

		private bool pushParentUsed;

		private bool bendGoalWeightUsed;

		private bool poserUsed;

		private bool prevPositionWeightUsed;

		private bool prevRotationWeightUsed;

		private bool prevRotateBoneWeightUsed;

		private bool prevPullUsed;

		private bool prevReachUsed;

		private bool prevPushUsed;

		private bool prevPushParentUsed;

		private bool prevBendGoalWeightUsed;

		private bool prevPoserUsed;

		private bool pickedUp;

		private bool defaults;

		private bool pickUpOnPostFBBIK;

		private Vector3 pickUpPosition;

		private Vector3 pausePositionRelative;

		private Vector3 prevTargetPosition;

		private Quaternion pickUpRotation;

		private Quaternion pauseRotationRelative;

		private Quaternion prevTargetRotation;

		private Quaternion prevRotateBoneValue;

		private InteractionTarget interactionTarget;

		private Transform target;

		private List<bool> triggered;

		private InteractionSystem interactionSystem;

		private bool started;

		private bool isSwitching;

		public FullBodyBipedEffector effectorType { get; private set; }

		public bool isPaused { get; private set; }

		public InteractionObject interactionObject { get; private set; }

		public bool inInteraction => false;

		public float progress => 0f;

		public InteractionEffector(FullBodyBipedEffector effectorType)
		{
		}

		public void Initiate(InteractionSystem interactionSystem)
		{
		}

		public void StoreDefaults()
		{
		}

		public void StorePrevious(InteractionObject interactionObject)
		{
		}

		public bool Switch(float speed, float deltaTime)
		{
			return false;
		}

		public bool ResetToDefaults(float speed, float deltaTime)
		{
			return false;
		}

		public bool Pause()
		{
			return false;
		}

		public bool Resume()
		{
			return false;
		}

		public bool Start(InteractionObject interactionObject, string tag, float fadeInTime, bool interrupt)
		{
			return false;
		}

		public bool Start(InteractionObject interactionObject, InteractionTarget interactionTarget, float fadeInTime, bool interrupt)
		{
			return false;
		}

		public void Update(Transform root, float speed, float deltaTime)
		{
		}

		private void TriggerUntriggeredEvents(bool checkTime, out bool pickUp, out bool pause)
		{
			pickUp = default;
			pause = default;
		}

		private void PickUp(Transform root)
		{
		}

		public bool Stop()
		{
			return false;
		}

		public void OnPostFBBIK()
		{
		}
	}
}
