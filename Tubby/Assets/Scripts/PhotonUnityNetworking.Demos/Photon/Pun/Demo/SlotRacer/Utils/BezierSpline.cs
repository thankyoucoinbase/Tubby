using UnityEngine;

namespace Photon.Pun.Demo.SlotRacer.Utils
{
	public class BezierSpline : MonoBehaviour
	{
		[SerializeField]
		private Vector3[] points;

		[SerializeField]
		private float[] lengths;

		[SerializeField]
		private float[] lengthsTime;

		public float TotalLength;

		[SerializeField]
		private BezierControlPointMode[] modes;

		[SerializeField]
		private bool loop;

		public bool Loop
		{
			get
			{
				// Rebuilt from native code (token 0x06000228, RVA 0x577A6D4)
				return loop;
			}
			set
			{
			}
		}

		public int ControlPointCount
		{
			get
			{
				// Rebuilt from native code (token 0x0600022A, RVA 0x577A958)
				return points.Length;
			}
		}

		public int CurveCount
		{
			get
			{
				// Rebuilt from native code (token 0x06000231, RVA 0x577AEF8)
				return (points.Length - 1) / 3;
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x0600022B, RVA 0x577A970)
			ComputeLengths();
		}

		public Vector3 GetControlPoint(int index)
		{
			// Rebuilt from native code (token 0x0600022C, RVA 0x577AB54)
			return points[index];
		}

		public void SetControlPoint(int index, Vector3 point)
		{
			// Rebuilt from native code (token 0x0600022D, RVA 0x577A740)
			if ((ulong)(0x2AAAAAAA + index * 0xAAAAAAAB) > (ulong)(0x55555554)) {
				var num12 = index;
				points[num12].x = point.x;
				points[num12].y = point.y;
				points[num12].z = point.z;
				EnforceMode(index);
				return;
			}
			float num;
			float num2;
			float num3;
			float num4;
			float num5;
			float num6;
			int num7;
			float num8;
			float num9;
			float num10;
			int num11;
			if (!loop) {
				if (index < 1) {
					num = point.z - points[index].z;
					num2 = point.x - points[index].x;
					num3 = point.y - points[index].y;
				} else {
					var local = point.z - points[index].z;
					var local2 = point.x - points[index].x;
					var local3 = point.y - points[index].y;
					var local4 = point.z - points[index].z + points[index - 1].z;
					var local5 = index - 1;
					points[local5].x = point.x - points[index].x + points[index - 1].x;
					points[local5].y = point.y - points[index].y + points[index - 1].y;
					points[local5].z = local4;
					num = local;
					num2 = local2;
					num3 = local3;
				}
				if (index + 1 >= points.Length) {
					var num13 = index;
					points[num13].x = point.x;
					points[num13].y = point.y;
					points[num13].z = point.z;
					EnforceMode(index);
					return;
				}
				num8 = num;
				num9 = num2;
				num10 = num3;
				num11 = index + 1;
			} else {
				if (index == 0) {
					var local6 = point.z - points[index].z;
					var local7 = point.x - points[index].x;
					var local8 = point.y - points[index].y;
					var local9 = point.z - points[index].z + points[1].z;
					var vector3Array = points;
					vector3Array[1].x = point.x - points[index].x + points[1].x;
					vector3Array[1].y = point.y - points[index].y + points[1].y;
					vector3Array[1].z = local9;
					var local10 = local6 + points[points.Length - 2].z;
					var local11 = points.Length - 2;
					points[local11].x = local7 + points[points.Length - 2].x;
					points[local11].y = local8 + points[points.Length - 2].y;
					points[local11].z = local10;
					var local12 = points.Length - 1;
					points[local12].x = point.x;
					points[local12].y = point.y;
					points[local12].z = point.z;
					var num14 = index;
					points[num14].x = point.x;
					points[num14].y = point.y;
					points[num14].z = point.z;
					EnforceMode(index);
					return;
				}
				if (points.Length - 1 != index) {
					var local13 = point.z - points[index].z;
					var local14 = point.x - points[index].x;
					var local15 = point.y - points[index].y;
					var local16 = point.z - points[index].z + points[index - 1].z;
					var local17 = index - 1;
					points[local17].x = point.x - points[index].x + points[index - 1].x;
					points[local17].y = point.y - points[index].y + points[index - 1].y;
					points[local17].z = local16;
					num4 = local13;
					num5 = local14;
					num6 = local15;
					num7 = index + 1;
				} else {
					var local18 = point.z - points[index].z;
					var local19 = point.x - points[index].x;
					var local20 = point.y - points[index].y;
					var vector3Array2 = points;
					vector3Array2[0].x = point.x;
					vector3Array2[0].y = point.y;
					vector3Array2[0].z = point.z;
					var local21 = local18 + points[1].z;
					var vector3Array3 = points;
					vector3Array3[1].x = local19 + points[1].x;
					vector3Array3[1].y = local20 + points[1].y;
					vector3Array3[1].z = local21;
					num4 = local18;
					num5 = local19;
					num6 = local20;
					num7 = index - 1;
				}
				num8 = num4;
				num9 = num5;
				num10 = num6;
				num11 = num7;
			}
			var local22 = num8 + points[num11].z;
			var local23 = num11;
			points[local23].x = num9 + points[num11].x;
			points[local23].y = num10 + points[num11].y;
			points[local23].z = local22;
			var num15 = index;
			points[num15].x = point.x;
			points[num15].y = point.y;
			points[num15].z = point.z;
			EnforceMode(index);
		}

		public BezierControlPointMode GetControlPointMode(int index)
		{
			return BezierControlPointMode.Free;
		}

		public void SetControlPointMode(int index, BezierControlPointMode mode)
		{
			// Rebuilt from native code (token 0x0600022F, RVA 0x577AE74)
			var flag = loop;
			var bezierControlPointModeArray = modes;
			var length = modes.Length;
			modes[(int)((index + 1) / 3)] = mode;
			if (!flag) {
				EnforceMode(index);
				return;
			}
			int num;
			if ((ulong)(index + 3) > (ulong)(4)) {
				if ((index + 1) / 3 != length - 1) {
					EnforceMode(index);
					return;
				}
				num = 0;
			} else {
				num = (int)(length - 1);
			}
			bezierControlPointModeArray[num] = mode;
			EnforceMode(index);
		}

		private void EnforceMode(int index)
		{
			// Rebuilt from native code (token 0x06000230, RVA 0x577AB8C)
			if (modes[(int)((index + 1) / 3)] == 0) return;
			if (!loop) {
				if ((ulong)(index + 3) < (ulong)5) return;
				if ((index + 1) / 3 == modes.Length - 1) return;
			}
			int num;
			int num2;
			int num3;
			if ((int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1) >= index) {
				if (index + 1 <= 2) {
					num = points.Length - 2;
				} else {
					num = (int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1) - 1;
				}
				num2 = num;
				num3 = ((int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1) + 1 >= points.Length ? 1 : (int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1) + 1);
			} else {
				num2 = ((int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1) + 1 >= points.Length ? 1 : (int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1) + 1);
				num3 = (index + 1 > 2 ? (int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1) - 1 : points.Length - 2);
			}
			float z;
			float x;
			float y;
			float num4;
			float num5;
			float num6;
			if (modes[(int)((index + 1) / 3)] != BezierControlPointMode.Aligned) {
				num4 = points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].z - points[num2].z;
				num5 = points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].x - points[num2].x;
				num6 = points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].y - points[num2].y;
			} else {
				var local = (points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].x - points[num2].x) * (points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].x - points[num2].x);
				var local2 = (points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].y - points[num2].y) * (points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].y - points[num2].y);
				var local3 = (points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].z - points[num2].z) * (points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].z - points[num2].z);
				if (!(Mathf.Sqrt(local3 + (local + local2)) > 1e-05f)) {
					z = Vector3.zero.z;
					x = Vector3.zero.x;
					y = Vector3.zero.y;
				} else {
					z = (points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].z - points[num2].z) / Mathf.Sqrt(local3 + (local + local2));
					x = (points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].x - points[num2].x) / Mathf.Sqrt(local3 + (local + local2));
					y = (points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].y - points[num2].y) / Mathf.Sqrt(local3 + (local + local2));
				}
				var local4 = (points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].x - points[num3].x) * (points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].x - points[num3].x);
				var local5 = (points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].y - points[num3].y) * (points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].y - points[num3].y);
				var local6 = (points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].z - points[num3].z) * (points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].z - points[num3].z);
				num4 = z * Mathf.Sqrt(local6 + (local4 + local5));
				num5 = x * Mathf.Sqrt(local6 + (local4 + local5));
				num6 = y * Mathf.Sqrt(local6 + (local4 + local5));
			}
			var local7 = points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].z + num4;
			var local8 = num3;
			points[local8].x = points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].x + num5;
			points[local8].y = points[(int)((index + 1) / 3) + ((int)((index + 1) / 3) << 1)].y + num6;
			points[local8].z = local7;
		}

		public Vector3 GetPoint(float t)
		{
			return default;
		}

		public Vector3 GetVelocity(float t)
		{
			return default;
		}

		public Vector3 GetDirection(float t)
		{
			// Rebuilt from native code (token 0x06000234, RVA 0x577B220)
			float x;
			float y;
			float z;
			var velocity = GetVelocity(t);
			if (!(Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) > 1e-05f)) {
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			} else {
				x = velocity.x / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y));
				y = velocity.y / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y));
				z = velocity.z / Mathf.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y));
			}
			return new Vector3(x, y, z);
		}

		public void AddCurve()
		{
		}

		public void Reset()
		{
			// Rebuilt from native code (token 0x06000236, RVA 0x577B500)
			var vector3Array = new Vector3[4];
			vector3Array[0].z = 0f;
			vector3Array[0].x = 1f; vector3Array[0].y = 0f;
			vector3Array[1].z = 0f;
			vector3Array[1].x = 2f; vector3Array[1].y = 0f;
			vector3Array[2].z = 0f;
			vector3Array[2].x = 3f; vector3Array[2].y = 0f;
			vector3Array[3].z = 0f;
			vector3Array[3].x = 4f; vector3Array[3].y = 0f;
			points = vector3Array;
			modes = new BezierControlPointMode[2];
		}

		public void ComputeLengths()
		{
			// Rebuilt from native code (token 0x06000237, RVA 0x577A974)
			var local = points.Length * 100;
			lengths = new float[local];
			lengthsTime = new float[local];
			var point = GetPoint(0);
			float num;
			float num2;
			if (local - 1 < 1) {
				num = 0;
			} else {
				var z = point.z;
				float num3 = 0f;
				var x = point.x;
				var y = point.y;
				var local2 = 0;
				while (true) {
					var point2 = GetPoint((float)local2 / (float)local);
					num2 = (point2.z - z) * (point2.z - z) + ((point2.x - x) * (point2.x - x) + (point2.y - y) * (point2.y - y));
					var array = lengthsTime;
					lengths[local2] = num3 + Mathf.Sqrt(num2);
					array[local2] = (float)local2 / (float)local;
					if (local - 1 != local2 + 1) {
						z = point2.z;
						num3 += Mathf.Sqrt(num2);
						x = point2.x;
						y = point2.y;
						local2++;
						continue;
					}
					break;
				}
				num = num3 + Mathf.Sqrt(num2);
			}
			TotalLength = num;
		}

		public Vector3 GetPositionAtDistance(float distance, bool reverse = false)
		{
			return default;
		}
	}
}
