using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Photon.Pun.Demo.Hub
{
	public class DemoHubManager : MonoBehaviour
	{
		private struct DemoData
		{
			public string Title;

			public string Description;

			public string Scene;

			public string TutorialLink;

			public string DocLink;
		}

		public Text TitleText;

		public Text DescriptionText;

		public GameObject OpenSceneButton;

		public GameObject OpenTutorialLinkButton;

		public GameObject OpenDocLinkButton;

		private string MainDemoWebLink;

		private Dictionary<string, DemoData> _data;

		private string currentSelection;

		private void Awake()
		{
		}

		public void SelectDemo(string Reference)
		{
			// Rebuilt from native code (token 0x06000281, RVA 0x577F544)
			currentSelection = Reference;
			var demoData = _data[currentSelection];
			TitleText.text = demoData.Title;
			demoData = _data[currentSelection];
			DescriptionText.text = demoData.Description;
			demoData = _data[currentSelection];
			OpenSceneButton.SetActive(!System.String.IsNullOrEmpty(demoData.Scene));
			demoData = _data[currentSelection];
			OpenTutorialLinkButton.SetActive(!System.String.IsNullOrEmpty(demoData.TutorialLink));
			demoData = _data[currentSelection];
			OpenDocLinkButton.SetActive(!System.String.IsNullOrEmpty(demoData.DocLink));
		}

		public void OpenScene()
		{
			// Rebuilt from native code (token 0x06000282, RVA 0x577F6E0)
			if (!System.String.IsNullOrEmpty(currentSelection)) {
				UnityEngine.SceneManagement.SceneManager.LoadScene(_data[currentSelection].Scene);
				return;
			}
			Debug.LogError("Bad setup, a CurrentSelection is expected at this point");
		}

		public void OpenTutorialLink()
		{
			// Rebuilt from native code (token 0x06000283, RVA 0x577F7D8)
			if (!System.String.IsNullOrEmpty(currentSelection)) {
				UnityEngine.Application.OpenURL(_data[currentSelection].TutorialLink);
				return;
			}
			Debug.LogError("Bad setup, a CurrentSelection is expected at this point");
		}

		public void OpenDocLink()
		{
			// Rebuilt from native code (token 0x06000284, RVA 0x577F8D0)
			if (!System.String.IsNullOrEmpty(currentSelection)) {
				UnityEngine.Application.OpenURL(_data[currentSelection].DocLink);
				return;
			}
			Debug.LogError("Bad setup, a CurrentSelection is expected at this point");
		}

		public void OpenMainWebLink()
		{
			// Rebuilt from native code (token 0x06000285, RVA 0x577F9C8)
			UnityEngine.Application.OpenURL(MainDemoWebLink);
		}

		public DemoHubManager()
		{
			// Rebuilt from native code (token 0x06000286, RVA 0x577FA24)
			MainDemoWebLink = "https://doc.photonengine.com/en-us/pun/v2/getting-started/pun-intro";
			_data = new Dictionary<string, DemoData>();
		}
	}
}
