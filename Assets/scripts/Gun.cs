using System;
using UnityEngine;

[Serializable]
public class Gun : MonoBehaviour{
	[SerializeField] protected float bulletSpeed;
	[SerializeField] protected float bulletMass;
	[SerializeField] protected float fireRate;
	
	protected bool triggerPressed;

	public void TriggerPressed(bool pressed) => triggerPressed = pressed;

	protected void FireBullet(Vector3 direction) {
		var rayCast = Physics.Raycast(Camera.main.transform.position, direction, out var hit);
		if (!rayCast) return;
		
		var surface = hit.collider.GetComponentInParent<SurfaceContainer>().Surface;
		if (hit.collider.gameObject.GetComponentInParent<enemyController>()) {
			var ec = hit.collider.gameObject.GetComponentInParent<enemyController>();
			ec.Die();
			var eRb = hit.collider.gameObject.GetComponentInParent<Rigidbody>();
			eRb.AddForceAtPosition(-hit.normal * (bulletSpeed * bulletMass), hit.point, ForceMode.Impulse);
		}

		var hits  = 0;
		var speed = bulletSpeed;
		while (speed > 0 && hits < 8) {
			hits++;
			surface.OnHit(hit, ref speed, direction, bulletMass, out var exit);
			rayCast = Physics.Raycast(exit.point, direction, out hit);
			if (!rayCast) break;

			surface = hit.collider.GetComponentInParent<SurfaceContainer>().Surface;

			if (!hit.collider.gameObject.GetComponentInParent<enemyController>()) continue;
			var ec = hit.collider.gameObject.GetComponentInParent<enemyController>();
			ec.Die();
			var eRb = hit.collider.gameObject.GetComponentInParent<Rigidbody>();
			eRb.AddForceAtPosition(-hit.normal * (bulletSpeed * bulletMass), hit.point, ForceMode.Impulse);
		}
	}
}
