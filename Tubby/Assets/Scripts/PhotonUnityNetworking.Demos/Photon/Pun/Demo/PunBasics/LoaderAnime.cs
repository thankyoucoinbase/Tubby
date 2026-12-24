using UnityEngine;

namespace Photon.Pun.Demo.PunBasics
{
	public class LoaderAnime : MonoBehaviour
	{
		[Tooltip("Angular Speed in degrees per seconds")]
		public float speed;

		[Tooltip("Radius os the loader")]
		public float radius;

		public GameObject particles;

		private Vector3 _offset;

		private Transform _transform;

		private Transform _particleTransform;

		private bool _isAnimating;

		private void Awake()
		{
			// Rebuilt from native code (token 0x060001F0, RVA 0x5777FA8)
			_particleTransform = particles.GetComponent<Transform>();
			_transform = GetComponent<Transform>();
		}

		private void Update()
		{
			// Rebuilt from native code (token 0x060001F1, RVA 0x5778038)
			if (!_isAnimating) return;
			_transform.Rotate(0, 0, speed * Time.deltaTime);
			var localPosition = _particleTransform.localPosition;
			var deltaTime = Time.deltaTime;
			var local = (_offset.z - localPosition.z) * (_offset.z - localPosition.z) + ((_offset.x - localPosition.x) * (_offset.x - localPosition.x) + (_offset.y - localPosition.y) * (_offset.y - localPosition.y));
			float x;
			float y;
			float z;
			if (local == 0) {
				x = _offset.x;
				y = _offset.y;
				z = _offset.z;
				_particleTransform.localPosition = new Vector3(x, y, z);
				return;
			}
			if (!(deltaTime * 0.5f >= 0)) {
			} else if (local <= deltaTime * 0.5f * (deltaTime * 0.5f)) {
				x = _offset.x;
				y = _offset.y;
				z = _offset.z;
				_particleTransform.localPosition = new Vector3(x, y, z);
				return;
			}
			x = localPosition.x + deltaTime * 0.5f * ((_offset.x - localPosition.x) / Mathf.Sqrt(local));
			y = localPosition.y + deltaTime * 0.5f * ((_offset.y - localPosition.y) / Mathf.Sqrt(local));
			z = localPosition.z + deltaTime * 0.5f * ((_offset.z - localPosition.z) / Mathf.Sqrt(local));
			_particleTransform.localPosition = new Vector3(x, y, z);
		}

		public void StartLoaderAnimation()
		{
			// Rebuilt from native code (token 0x060001F2, RVA 0x57778B8)
			_offset.y = 0f; _offset.z = 0f;
			_offset.x = radius;
			_isAnimating = true;
			if (particles == null) return;
			particles.SetActive(true);
		}

		public void StopLoaderAnimation()
		{
			// Rebuilt from native code (token 0x060001F3, RVA 0x5777D28)
			if (particles == null) return;
			particles.SetActive(false);
		}

		public LoaderAnime()
		{
			// Rebuilt from native code (token 0x060001F4, RVA 0x57781DC)
			speed = 180f; radius = 1f;
		}
	}
}
