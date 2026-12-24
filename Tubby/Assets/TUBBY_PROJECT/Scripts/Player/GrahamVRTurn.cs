using UnityEngine;

namespace GrahamVR
{
	public class GrahamVRTurn : MonoBehaviour
	{
		public Transform Head;

		public Rigidbody Body;

		public float Deadzone;

		private bool snapReady;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Boot()
		{
			// Rebuilt from native code (token 0x06000280, RVA 0x31168AC)
			UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene, UnityEngine.SceneManagement.LoadSceneMode> local = (s, m) => GrahamVRTurn.AttachAll();
			UnityEngine.SceneManagement.SceneManager.sceneLoaded += local;
			GrahamVRTurn.AttachAll();
		}

		private static void AttachAll()
		{
			// Rebuilt from native code (token 0x06000281, RVA 0x31169B0)
			Rigidbody rigidbody = default;
			Transform directionSource = default;
			var objectsByType = Object.FindObjectsByType<GrahamVRContinuousMovementPhysics>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			for (int local = 0; local < objectsByType.Length; local++) {
				var grahamVRContinuousMovementPhysics = objectsByType[(int)local];
				if (grahamVRContinuousMovementPhysics.enabled) {
					if (!(grahamVRContinuousMovementPhysics.GetComponent<GrahamVRTurn>() != null)) {
						var grahamVRTurn = grahamVRContinuousMovementPhysics.gameObject.AddComponent<GrahamVRTurn>();
						if (grahamVRContinuousMovementPhysics.rb == null) {
							rigidbody = grahamVRContinuousMovementPhysics.GetComponent<Rigidbody>();
						} else {
							rigidbody = grahamVRContinuousMovementPhysics.rb;
						}
						grahamVRTurn.Body = rigidbody;
						var camera = grahamVRContinuousMovementPhysics.GetComponentInChildren<Camera>();
						if (camera == null) {
							directionSource = grahamVRContinuousMovementPhysics.directionSource;
						} else {
							directionSource = camera.transform;
						}
						grahamVRTurn.Head = directionSource;
					}
				}
			}
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x06000282, RVA 0x3116BEC)
			var turn = GrahamVR.Networking.GrahamVRSettingsData.Turn;
			if (turn == GrahamVR.Networking.GrahamVRSettingsData.TurnMode.None) return;
			if (Head == null) return;
			var deviceAtXRNode = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.RightHand);
			if (!deviceAtXRNode.isValid) return;
			Vector2 vector2 = default;
			if (!deviceAtXRNode.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxis, out vector2)) return;
			float num;
			if (turn == GrahamVR.Networking.GrahamVRSettingsData.TurnMode.Smooth) {
				if (Mathf.Abs(vector2.x) < 0.2f) return;
				num = (!(vector2.x >= 0) ? -(((Mathf.Abs(vector2.x) + -0.2f) / 0.8f) < 0 ? 0 : ((Mathf.Abs(vector2.x) + -0.2f) / 0.8f > 1f ? 1f : (Mathf.Abs(vector2.x) + -0.2f) / 0.8f)) : (((Mathf.Abs(vector2.x) + -0.2f) / 0.8f) < 0 ? 0 : ((Mathf.Abs(vector2.x) + -0.2f) / 0.8f > 1f ? 1f : (Mathf.Abs(vector2.x) + -0.2f) / 0.8f))) * GrahamVR.Networking.GrahamVRSettingsData.TurnSpeed * Time.deltaTime;
				TurnBy(num);
				return;
			}
			if (!(Mathf.Abs(vector2.x) < 0.3f)) {
				if (!snapReady) return;
				if (!(Mathf.Abs(vector2.x) > Deadzone)) return;
				var x = vector2.x;
				snapReady = false;
				var snapAngle = GrahamVR.Networking.GrahamVRSettingsData.SnapAngle;
				num = (!(x >= 0) ? -(float)snapAngle : (float)snapAngle);
				TurnBy(num);
				return;
			}
			snapReady = true;
		}

		private void TurnBy(float degrees)
		{
			// Rebuilt from native code (token 0x06000283, RVA 0x3116E04)
			float num;
			float num2;
			float num3;
			float num4;
			float num5;
			float num6;
			float num7;
			Transform transform;
			var position = Head.position;
			var quaternion = Quaternion.AngleAxis(degrees, Vector3.up);
			if (Body == null) {
				var transform2 = this.transform;
				var position2 = this.transform.position;
				var vector3 = quaternion * new Vector3(position2.x - position.x, position2.y - position.y, position2.z - position.z);
				var rotation = this.transform.rotation;
				num = position.z + vector3.z;
				num2 = quaternion.z * rotation.x + (quaternion.w * rotation.y + quaternion.y * rotation.w) - quaternion.x * rotation.z;
				num3 = quaternion.x * rotation.y + (quaternion.w * rotation.z + quaternion.z * rotation.w) - quaternion.y * rotation.x;
				num4 = quaternion.w * rotation.w - quaternion.x * rotation.x - quaternion.y * rotation.y - quaternion.z * rotation.z;
				num5 = quaternion.y * rotation.z + (quaternion.w * rotation.x + quaternion.x * rotation.w) - quaternion.z * rotation.y;
				num6 = position.x + vector3.x;
				num7 = position.y + vector3.y;
				transform = transform2;
			} else {
				var rigidbody = Body;
				var position3 = rigidbody.position;
				var vector32 = quaternion * new Vector3(position3.x - position.x, position3.y - position.y, position3.z - position.z);
				rigidbody.position = new Vector3(position.x + vector32.x, position.y + vector32.y, position.z + vector32.z);
				var rotation2 = Body.rotation;
				Body.rotation = new Quaternion(quaternion.y * rotation2.z + (quaternion.w * rotation2.x + quaternion.x * rotation2.w) - quaternion.z * rotation2.y, quaternion.z * rotation2.x + (quaternion.w * rotation2.y + quaternion.y * rotation2.w) - quaternion.x * rotation2.z, quaternion.x * rotation2.y + (quaternion.w * rotation2.z + quaternion.z * rotation2.w) - quaternion.y * rotation2.x, quaternion.w * rotation2.w - quaternion.x * rotation2.x - quaternion.y * rotation2.y - quaternion.z * rotation2.z);
				var position4 = Body.position;
				var rotation3 = Body.rotation;
				num = position4.z;
				num2 = rotation3.y;
				num3 = rotation3.z;
				num4 = rotation3.w;
				num5 = rotation3.x;
				num6 = position4.x;
				num7 = position4.y;
				transform = this.transform;
			}
			transform.SetPositionAndRotation(new Vector3(num6, num7, num), new Quaternion(num5, num2, num3, num4));
		}

		public GrahamVRTurn()
		{
			// Rebuilt from native code (token 0x06000284, RVA 0x3117150)
			Deadzone = 0.5f;
			snapReady = true;
		}
	}
}
