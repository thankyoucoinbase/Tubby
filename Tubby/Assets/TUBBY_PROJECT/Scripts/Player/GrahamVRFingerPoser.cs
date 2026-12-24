using System;
using Photon.Pun;
using UnityEngine;
using UnityEngine.XR;

namespace GrahamVR
{
	public class GrahamVRFingerPoser : MonoBehaviour
	{
		[Serializable]
		public class HandBones
		{
			public XRNode node;

			public Transform[] triggerFinger;

			public Transform[] gripFinger;

			public Transform[] thumb;

			public HandBones()
			{
				// Rebuilt from native code (token 0x06000262, RVA 0x31140E4)
				triggerFinger = new Transform[0];
				gripFinger = new Transform[0];
				thumb = new Transform[0];
			}
		}

		private struct Joint
		{
			public Transform bone;

			public Quaternion rest;

			public Vector3 axis;
		}

		private struct PosedHand
		{
			public XRNode node;

			public Joint[] trigger;

			public Joint[] grip;

			public Joint[] thumb;

			public float triggerValue;

			public float gripValue;

			public float thumbValue;
		}

		public HandBones leftHand;

		public HandBones rightHand;

		public float fingerCurlAngle;

		public float thumbCurlAngle;

		public float curlSpeed;

		private PosedHand left;

		private PosedHand right;

		private PhotonView view;

		private readonly float[] remote;

		public float[] GetCurls()
		{
			// Rebuilt from native code (token 0x06000258, RVA 0x3113210)
			return new float[] { left.triggerValue, left.gripValue, left.thumbValue, right.triggerValue, right.gripValue, right.thumbValue };
		}

		public void SetRemoteCurls(float[] curls)
		{
			// Rebuilt from native code (token 0x06000259, RVA 0x31132C8)
			for (int i = 0; i < remote.Length && i < curls.Length; i++) {
				remote[i] = curls[i];
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600025A, RVA 0x3113338)
			left = Build(leftHand);
			right = Build(rightHand);
			PhotonView photonView;
			if (GetComponentInParent<GrahamVR.Networking.GrahamVRNetworkPlayer>() == null) {
				photonView = null;
			} else {
				photonView = GetComponentInParent<PhotonView>();
			}
			view = photonView;
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x0600025B, RVA 0x311350C)
			if (view == null) {
				Pose(ref left);
				Pose(ref right); return;
			}
			if (!PhotonNetwork.InRoom || view.IsMine) {
				Pose(ref left);
				Pose(ref right); return;
			}
			PoseRemote(ref left, remote[0], remote[1], remote[2]);
			PoseRemote(ref right, remote[3], remote[4], remote[5]);
		}

		private void PoseRemote(ref PosedHand hand, float trigger, float grip, float thumb)
		{
			// Rebuilt from native code (token 0x0600025C, RVA 0x3113644)
			var deltaTime = Time.deltaTime;
			var local = hand.triggerValue + (trigger - hand.triggerValue) * ((curlSpeed * deltaTime) < 0 ? 0 : (curlSpeed * deltaTime > 1f ? 1f : curlSpeed * deltaTime));
			var local2 = hand.gripValue + (grip - hand.gripValue) * ((curlSpeed * deltaTime) < 0 ? 0 : (curlSpeed * deltaTime > 1f ? 1f : curlSpeed * deltaTime));
			var local3 = hand.thumbValue + ((curlSpeed * deltaTime) < 0 ? 0 : (curlSpeed * deltaTime > 1f ? 1f : curlSpeed * deltaTime)) * (thumb - hand.thumbValue);
			var trigger2 = hand.trigger;
			hand.triggerValue = local; hand.gripValue = local2;
			hand.thumbValue = local3;
			Apply(trigger2, fingerCurlAngle * local);
			Apply(hand.grip, hand.gripValue * fingerCurlAngle);
			Apply(hand.thumb, hand.thumbValue * thumbCurlAngle);
		}

		private PosedHand Build(HandBones hand)
		{
			// Rebuilt from native code (token 0x0600025D, RVA 0x311345C)
			return new PosedHand {
				node = hand.node,
				trigger = BuildJoints(hand.triggerFinger),
				grip = BuildJoints(hand.gripFinger),
				thumb = BuildJoints(hand.thumb)
			};
		}

		private Joint[] BuildJoints(Transform[] bones)
		{
			// Rebuilt from native code (token 0x0600025E, RVA 0x31139FC)
			if (bones == null) return new Joint[0];
			Joint[] joints = new Joint[bones.Length];
			Vector3 up = transform.up;
			for (int i = 0; i < bones.Length; i++) {
				if (bones[i] == null) continue;
				Vector3 axis = Vector3.Cross(up, bones[i].up).normalized;
				joints[i] = new Joint {
					bone = bones[i],
					rest = bones[i].localRotation,
					axis = bones[i].InverseTransformDirection(axis)
				};
			}
			return joints;
		}

		private void Pose(ref PosedHand hand)
		{
			// Rebuilt from native code (token 0x0600025F, RVA 0x3113704)
			var num = GrahamVRPCInput.Trigger(hand.node);
			var num2 = GrahamVRPCInput.Grip(hand.node);
			var flag = GrahamVRPCInput.Button(hand.node, UnityEngine.XR.CommonUsages.primaryTouch);
			var flag2 = GrahamVRPCInput.Button(hand.node, UnityEngine.XR.CommonUsages.secondaryTouch);
			var deltaTime = Time.deltaTime;
			var local = ((curlSpeed * deltaTime) < 0 ? 0 : (curlSpeed * deltaTime > 1f ? 1f : curlSpeed * deltaTime)) * (((flag | flag2) ? 1f : 0) - hand.thumbValue);
			var local2 = hand.triggerValue + (num - hand.triggerValue) * ((curlSpeed * deltaTime) < 0 ? 0 : (curlSpeed * deltaTime > 1f ? 1f : curlSpeed * deltaTime));
			var local3 = hand.gripValue + (num2 - hand.gripValue) * ((curlSpeed * deltaTime) < 0 ? 0 : (curlSpeed * deltaTime > 1f ? 1f : curlSpeed * deltaTime));
			var thumbValue = hand.thumbValue;
			var trigger = hand.trigger;
			hand.triggerValue = local2; hand.gripValue = local3;
			hand.thumbValue = thumbValue + local;
			Apply(trigger, fingerCurlAngle * local2);
			Apply(hand.grip, hand.gripValue * fingerCurlAngle);
			Apply(hand.thumb, hand.thumbValue * thumbCurlAngle);
		}

		private void Apply(Joint[] joints, float angle)
		{
			// Rebuilt from native code (token 0x06000260, RVA 0x3113880)
			foreach (Joint joint in joints) {
				if (joint.bone != null) {
					joint.bone.localRotation = joint.rest * Quaternion.AngleAxis(angle, joint.axis);
				}
			}
		}

		public GrahamVRFingerPoser()
		{
			// Rebuilt from native code (token 0x06000261, RVA 0x3113FFC)
			leftHand = new HandBones { node = XRNode.LeftHand };
			rightHand = new HandBones { node = XRNode.RightHand };
			curlSpeed = 15f;
			fingerCurlAngle = 60f; thumbCurlAngle = 35f;
			remote = new float[6];
		}
	}
}
