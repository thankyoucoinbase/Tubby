using TMPro;
using UnityEngine;

namespace GrahamVR.Networking
{
	[CreateAssetMenu(menuName = "Tubby/Secure Login Settings", fileName = "SecureLogin")]
	public class GrahamVRSecureLoginSettings : ScriptableObject
	{
		public string WorkerUrl;

		public string ApiPath;

		[TextArea(2, 6)]
		public string SigningKeyN;

		public string SigningKeyE;

		public TMP_FontAsset Font;

		public GrahamVRSecureLoginSettings()
		{
			// Rebuilt from native code (token 0x06000B47, RVA 0x2FC90DC)
			WorkerUrl = "";
			ApiPath = "";
			SigningKeyN = "";
			SigningKeyE = "AQAB";
		}
	}
}
