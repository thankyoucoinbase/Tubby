using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactables.Visuals;
using UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

namespace UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets
{
	public class MultiAnchorTeleportReticle : MonoBehaviour, IXRInteractableCustomReticle
	{
		[SerializeField]
		[Tooltip("Filled image that displays the progress towards evaluating a destination anchor.")]
		private Image m_TimerProgressFilledImage;

		[SerializeField]
		[Tooltip("Object that is rotated about its Z axis to point at the destination anchor.")]
		private GameObject m_DestinationIndicator;

		[SerializeField]
		[Tooltip("Object that is rotated about its Z axis to point at the potential destination while still evaluating.")]
		private GameObject m_PotentialDestinationIndicator;

		[SerializeField]
		[Tooltip("The amount of time, in seconds, between updates to the indicator pointing at the potential destination.")]
		private float m_PotentialIndicatorUpdateFrequency;

		private TeleportationMultiAnchorVolume m_AnchorVolume;

		private float m_LastPotentialIndicatorUpdateTime;

		public Image timerProgressFilledImage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public GameObject destinationIndicator
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public GameObject potentialDestinationIndicator
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public float potentialIndicatorUpdateFrequency
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public void OnReticleAttached(XRBaseInteractable interactable, IXRCustomReticleProvider reticleProvider)
		{
		}

		public void OnReticleDetaching()
		{
		}

		protected void Update()
		{
		}

		private void UpdatePotentialDestinationIndicator()
		{
		}

		private void OnDestinationAnchorChanged(TeleportationMultiAnchorVolume anchorVolume)
		{
		}

		private static void PointAtTarget(Transform indicatorTransform, Vector3 targetPosition)
		{
		}
	}
}
