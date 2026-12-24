using UnityEngine;

public class VolumeTestScene2 : MonoBehaviour
{
	public Transform secondFloor;

	public BakeryVolumeTrigger[] secondFloorVolumes;

	public float secondFloorHeight;

	public bool randomizeLastRoom;

	public Transform baseRoom;

	public Transform alternativeRoom;

	private void SwapRooms()
	{
		// Rebuilt from native code (token 0x06000031, RVA 0x319AC9C)
		var position = alternativeRoom.position;
		alternativeRoom.position = baseRoom.position;
		baseRoom.position = position;
	}

	private void UpdateRooms()
	{
		// Rebuilt from native code (token 0x06000032, RVA 0x319AD20)
		for (int local = 0; local < secondFloorVolumes.Length; local++) {
			secondFloorVolumes[local].UpdateBounds();
		}
	}

	private void Start()
	{
		// Rebuilt from native code (token 0x06000033, RVA 0x319AD7C)
		if (randomizeLastRoom) {
			if (!(UnityEngine.Random.Range(0, 2) != 1)) {
				SwapRooms();
			}
		}
		var position = secondFloor.position;
		secondFloor.position = new Vector3(position.x + Vector3.up.x * secondFloorHeight, position.y + Vector3.up.y * secondFloorHeight, position.z + Vector3.up.z * secondFloorHeight);
		UpdateRooms();
	}

	private void Update()
	{
		// Rebuilt from native code (token 0x06000034, RVA 0x319AE54)
		if (!Input.GetKeyDown(KeyCode.Space)) return;
		SwapRooms();
		UpdateRooms();
	}
}
