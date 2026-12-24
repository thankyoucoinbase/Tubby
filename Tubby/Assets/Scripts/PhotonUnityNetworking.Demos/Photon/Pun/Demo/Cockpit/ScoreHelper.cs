using UnityEngine;

namespace Photon.Pun.Demo.Cockpit
{
	public class ScoreHelper : MonoBehaviour
	{
		public int Score;

		private int _currentScore;

		private void Start()
		{
			// Rebuilt from native code (token 0x060001AE, RVA 0x5775894)

		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060001AF, RVA 0x5775898)
			if (PhotonNetwork.LocalPlayer == null) return;
			if (Score != _currentScore) {
				_currentScore = Score;
				Photon.Pun.UtilityScripts.ScoreExtensions.SetScore(PhotonNetwork.LocalPlayer, Score);
			}
		}
	}
}
