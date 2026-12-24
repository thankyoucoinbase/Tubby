using System;
using UnityEngine.XR.Interaction.Toolkit.AffordanceSystem.State;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

namespace UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets
{
	[RequireComponent(typeof(XRInteractableAffordanceStateProvider))]
	[Obsolete("The Affordance System namespace and all associated classes have been deprecated. The existing affordance system will be moved, replaced and updated with a new interaction feedback system in a future version of XRI.")]
	public class TeleportVolumeAnchorAffordanceStateLink : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("The teleport volume that will drive affordance states when its destination anchor belongs to this interactable.")]
		private TeleportationMultiAnchorVolume m_ContainingTeleportVolume;

		private XRInteractableAffordanceStateProvider m_AffordanceStateProvider;

		private IXRInteractable m_Interactable;

		public TeleportationMultiAnchorVolume containingTeleportVolume
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		protected void OnEnable()
		{
		}

		protected void OnDisable()
		{
		}

		private void OnDestinationAnchorChanged(TeleportationMultiAnchorVolume anchorVolume)
		{
		}
	}
}
