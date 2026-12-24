using ExitGames.Client.Photon;
using Photon.Realtime;
using UnityEngine;

namespace Photon.Pun.Demo
{
	public class WebRpcImplementationExample : MonoBehaviour, IWebRpcCallback
	{
		public const string GetGameListWebRpcMethodName = "GetGameList";

		public void OnWebRpcResponse(OperationResponse response)
		{
		}

		public void WebRpcExampleCall()
		{
			// Rebuilt from native code (token 0x06000026, RVA 0x57658A0)
			WebRpcImplementationExample.WebRpcCall("GetGameList", null, false);
		}

		public static void WebRpcCall(string methodName, object parameters = null, bool sendAuthCookieIfAny = false)
		{
			// Rebuilt from native code (token 0x06000027, RVA 0x57658E8)
			if (!System.String.IsNullOrEmpty(methodName)) {
				if (!PhotonNetwork.WebRpc(methodName, parameters, sendAuthCookieIfAny)) {
					var array = new object[2];
					array[0] = methodName;
					array[1] = parameters;
					Debug.LogErrorFormat("Error sending WebRPC \"{0}\" (\"{1}\") request, check the previous error logs for more details", array); return;
				}
				return;
			}
			Debug.LogError("WebRpc method name must not be null nor empty");
		}

		private void OnEnable()
		{
			// Rebuilt from native code (token 0x06000028, RVA 0x5765AA0)
			PhotonNetwork.AddCallbackTarget(this);
		}

		private void OnDisable()
		{
			// Rebuilt from native code (token 0x06000029, RVA 0x5765AF8)
			PhotonNetwork.RemoveCallbackTarget(this);
		}
	}
}
