using Photon.Realtime;
using UnityEngine;

namespace Photon.Pun.Demo.Asteroids
{
	public class Bullet : MonoBehaviour
	{
		public Player Owner { get; private set; }

		public void Start()
		{
			// Rebuilt from native code (token 0x060002B3, RVA 0x5781D68)
			Destroy(this.gameObject, 3f);
		}

		public void OnCollisionEnter(Collision collision)
		{
			// Rebuilt from native code (token 0x060002B4, RVA 0x5781DD8)
			Destroy(this.gameObject);
		}

		public void InitializeBullet(Player owner, Vector3 originalDirection, float lag)
		{
			// Rebuilt from native code (token 0x060002B5, RVA 0x5781E44)
			Owner = owner;
			this.transform.forward = originalDirection;
			var rigidbody = GetComponent<Rigidbody>();
			rigidbody.linearVelocity = new Vector3(originalDirection.x * 200f, originalDirection.y * 200f, originalDirection.z * 200f);
			var position = rigidbody.position;
			var linearVelocity = rigidbody.linearVelocity;
			rigidbody.position = new Vector3(position.x + linearVelocity.x * lag, position.y + linearVelocity.y * lag, position.z + linearVelocity.z * lag);
		}
	}
}
