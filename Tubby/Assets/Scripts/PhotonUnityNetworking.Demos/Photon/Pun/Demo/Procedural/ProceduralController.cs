using UnityEngine;

namespace Photon.Pun.Demo.Procedural
{
	public class ProceduralController : MonoBehaviour
	{
		private Camera cam;

		public void Awake()
		{
			// Rebuilt from native code (token 0x06000265, RVA 0x577D400)
			cam = Camera.main;
		}

		public void Update()
		{
			// Rebuilt from native code (token 0x06000266, RVA 0x577D424)
			float y;
			float x;
			float z;
			float x_2;
			float y_2;
			float z_2;
			Transform transform;
			float y_7;
			float x_7;
			var axisRaw = Input.GetAxisRaw("Horizontal");
			var axisRaw2 = Input.GetAxisRaw("Vertical");
			if (axisRaw >= 0.1f) {
				var transform4 = cam.transform;
				var position = transform4.position;
				y_7 = position.y;
				x_7 = position.x;
				x = position.x;
				y = position.y;
				z = Vector3.right.z;
				x_2 = Vector3.right.x;
				y_2 = Vector3.right.y;
				z_2 = position.z;
				transform = transform4;
				var deltaTime = Time.deltaTime;
				transform.position = new Vector3(x + x_2 * 10f * deltaTime, y + y_2 * 10f * deltaTime, z_2 + z * 10f * deltaTime);
			} else if (!(!(axisRaw <= -0.1f))) {
				var transform5 = cam.transform;
				var position2 = transform5.position;
				y_7 = position2.y;
				x_7 = position2.x;
				x = position2.x;
				y = position2.y;
				z = Vector3.left.z;
				x_2 = Vector3.left.x;
				y_2 = Vector3.left.y;
				z_2 = position2.z;
				transform = transform5;
				var deltaTime2 = Time.deltaTime;
				transform.position = new Vector3(x + x_2 * 10f * deltaTime2, y + y_2 * 10f * deltaTime2, z_2 + z * 10f * deltaTime2);
			}
			float y_3;
			float x_3;
			float z_3;
			float x_4;
			float y_4;
			float z_4;
			Transform transform2;
			if (axisRaw2 >= 0.1f) {
				var transform6 = cam.transform;
				var position3 = transform6.position;
				y_7 = position3.y;
				x_7 = position3.x;
				x_3 = position3.x;
				y_3 = position3.y;
				z_3 = Vector3.forward.z;
				x_4 = Vector3.forward.x;
				y_4 = Vector3.forward.y;
				z_4 = position3.z;
				transform2 = transform6;
				var deltaTime3 = Time.deltaTime;
				transform2.position = new Vector3(x_3 + x_4 * 10f * deltaTime3, y_3 + y_4 * 10f * deltaTime3, z_4 + z_3 * 10f * deltaTime3);
			} else if (!(!(axisRaw2 <= -0.1f))) {
				var transform7 = cam.transform;
				var position4 = transform7.position;
				y_7 = position4.y;
				x_7 = position4.x;
				x_3 = position4.x;
				y_3 = position4.y;
				z_3 = Vector3.back.z;
				x_4 = Vector3.back.x;
				y_4 = Vector3.back.y;
				z_4 = position4.z;
				transform2 = transform7;
				var deltaTime4 = Time.deltaTime;
				transform2.position = new Vector3(x_3 + x_4 * 10f * deltaTime4, y_3 + y_4 * 10f * deltaTime4, z_4 + z_3 * 10f * deltaTime4);
			}
			float y_5;
			float x_5;
			float z_5;
			float x_6;
			float y_6;
			float z_6;
			Transform transform3;
			if (!Input.GetKey(KeyCode.Q)) {
				if (Input.GetKey(KeyCode.E)) {
					var transform8 = cam.transform;
					var position5 = transform8.position;
					y_7 = position5.y;
					x_7 = position5.x;
					x_5 = position5.x;
					y_5 = position5.y;
					z_5 = Vector3.down.z;
					x_6 = Vector3.down.x;
					y_6 = Vector3.down.y;
					z_6 = position5.z;
					transform3 = transform8;
					var deltaTime5 = Time.deltaTime;
					transform3.position = new Vector3(x_5 + x_6 * 10f * deltaTime5, y_5 + y_6 * 10f * deltaTime5, z_6 + z_5 * 10f * deltaTime5);
				}
			} else {
				var transform9 = cam.transform;
				var position6 = transform9.position;
				y_7 = position6.y;
				x_7 = position6.x;
				x_5 = position6.x;
				y_5 = position6.y;
				z_5 = Vector3.up.z;
				x_6 = Vector3.up.x;
				y_6 = Vector3.up.y;
				z_6 = position6.z;
				transform3 = transform9;
				var deltaTime6 = Time.deltaTime;
				transform3.position = new Vector3(x_5 + x_6 * 10f * deltaTime6, y_5 + y_6 * 10f * deltaTime6, z_6 + z_5 * 10f * deltaTime6);
			}
			Ray ray;
			if (Input.GetMouseButtonDown(0)) {
				ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			} else {
				if (!Input.GetMouseButtonDown(1)) return;
				ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			}
			if (!Physics.Raycast(ray, out var raycastHit, 100f)) return;
			var block = raycastHit.transform.GetComponent<Photon.Pun.Demo.Procedural.Block>();
			if (block == null) return;
			if (!Input.GetMouseButtonDown(0)) {
				if (!Input.GetMouseButtonDown(1)) return;
				WorldGenerator.Instance.IncreaseBlockHeight(block.ClusterId, block.BlockId);
				return;
			}
			WorldGenerator.Instance.DecreaseBlockHeight(block.ClusterId, block.BlockId);
		}
	}
}
