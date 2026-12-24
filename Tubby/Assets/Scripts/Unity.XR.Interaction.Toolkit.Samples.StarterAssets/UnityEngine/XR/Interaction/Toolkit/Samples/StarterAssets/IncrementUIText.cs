using UnityEngine.UI;

namespace UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets
{
	public class IncrementUIText : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("The Text component this behavior uses to display the incremented value.")]
		private Text m_Text;

		private int m_Count;

		public Text text
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		protected void Awake()
		{
		}

		public void IncrementText()
		{
		}
	}
}
