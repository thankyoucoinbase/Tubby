using UnityEngine;

namespace Photon.Pun.Demo.Asteroids
{
	public class Asteroid : MonoBehaviour
	{
		public bool isLargeAsteroid;

		private bool isDestroyed;

		private PhotonView photonView;

		private new Rigidbody rigidbody;

		public void Awake()
		{
			// Rebuilt from native code (token 0x0600028F, RVA 0x577FF80)
			photonView = GetComponent<PhotonView>();
			rigidbody = GetComponent<Rigidbody>();
			if (photonView.InstantiationData == null) return;
			rigidbody.AddForce((Vector3)photonView.InstantiationData[0]);
			rigidbody.AddTorque((Vector3)photonView.InstantiationData[1]);
			isLargeAsteroid = (bool)photonView.InstantiationData[2];
		}

		public void Update()
		{
			// Rebuilt from native code (token 0x06000290, RVA 0x5780140)
			if (!photonView.IsMine) return;
			if (!(Mathf.Abs(this.transform.position.x) > (Camera.main.orthographicSize * Camera.main.aspect))) {
				if (!(Mathf.Abs(this.transform.position.z) > Camera.main.orthographicSize)) return;
			}
			Destroy(this.gameObject);
		}

		public void OnCollisionEnter(Collision collision)
		{
			// Rebuilt from native code (token 0x06000291, RVA 0x578026C)
			if (!isDestroyed) {
				if (!collision.gameObject.CompareTag("Bullet")) {
					if (!collision.gameObject.CompareTag("Player") || !photonView.IsMine) {
						return;
					}
					var photonView2 = collision.gameObject.GetComponent<PhotonView>();
					photonView2.RPC("DestroySpaceship", RpcTarget.All, System.Array.Empty<object>());
					DestroyAsteroidGlobally();
					return;
				}
				if (!photonView.IsMine) {
					DestroyAsteroidLocally();
					return;
				}
				Photon.Pun.UtilityScripts.ScoreExtensions.AddScore(collision.gameObject.GetComponent<Bullet>().Owner, (isLargeAsteroid ? 2 : 1));
				DestroyAsteroidGlobally();
			}
		}

		private void DestroyAsteroidGlobally()
		{
			// Rebuilt from native code (token 0x06000292, RVA 0x578046C)
			isDestroyed = true;
			float x;
			float y;
			float z;
			if (isLargeAsteroid) {
				var num = UnityEngine.Random.Range(3, 6);
				if (num < 1) {
				} else {
					var local = 0;
					do {
						var vector3 = Quaternion.Euler(0f, (float)local * 360f / (float)num, 0f) * Vector3.forward;
						var num2 = UnityEngine.Random.Range(0.5f, 1.5f);
						var insideUnitSphere = UnityEngine.Random.insideUnitSphere;
						var num3 = UnityEngine.Random.Range(500f, 1500f);
						var array = new object[4];
						var obj = (object)new Vector3(vector3.x * num2 * 300f, vector3.y * num2 * 300f, vector3.z * num2 * 300f);
						array[0] = obj;
						var obj2 = (object)new Vector3(insideUnitSphere.x * num3, insideUnitSphere.y * num3, insideUnitSphere.z * num3);
						array[1] = obj2;
						var obj3 = (object)false;
						array[2] = obj3;
						var obj4 = (object)PhotonNetwork.Time;
						array[3] = obj4;
						var position = this.transform.position;
						var local2 = vector3.x * num2 * 300f * (vector3.x * num2 * 300f) + vector3.y * num2 * 300f * (vector3.y * num2 * 300f);
						if (!(Mathf.Sqrt(vector3.z * num2 * 300f * (vector3.z * num2 * 300f) + local2) > 1e-05f)) {
							x = Vector3.zero.x;
							y = Vector3.zero.y;
							z = Vector3.zero.z;
						} else {
							x = vector3.x * num2 * 300f / Mathf.Sqrt(vector3.z * num2 * 300f * (vector3.z * num2 * 300f) + local2);
							y = vector3.y * num2 * 300f / Mathf.Sqrt(vector3.z * num2 * 300f * (vector3.z * num2 * 300f) + local2);
							z = vector3.z * num2 * 300f / Mathf.Sqrt(vector3.z * num2 * 300f * (vector3.z * num2 * 300f) + local2);
						}
						var quaternion = Quaternion.Euler(0f, UnityEngine.Random.value * 180f, 0f);
						var gameObject = PhotonNetwork.InstantiateRoomObject("SmallAsteroid", new Vector3(position.x + x * 10f, position.y + y * 10f, position.z + z * 10f), quaternion, (byte)0, array);
						local++;
					} while (num != local);
				}
			}
			PhotonNetwork.Destroy(this.gameObject);
		}

		private void DestroyAsteroidLocally()
		{
			// Rebuilt from native code (token 0x06000293, RVA 0x5780970)
			isDestroyed = true;
			GetComponent<Renderer>().enabled = false;
		}
	}
}
