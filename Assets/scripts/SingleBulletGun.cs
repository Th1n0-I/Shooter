using UnityEngine;

public class SingleBulletGun : Gun {
	[SerializeField] private Animator animator;
	
	[SerializeField] private bool automatic;

	private float timer;
	private bool  triggerHeld;

	private void Update() {
		
		
		timer += Time.deltaTime;
		if (!triggerPressed || timer < fireRate) {
			if (triggerPressed && !triggerHeld) triggerHeld = true;
			if (!triggerPressed) triggerHeld                = false;
			return;
		}
		
		if (animator) animator.SetTrigger("Fire");

		if (!automatic && triggerHeld) return;
		
		FireBullet(Camera.main.transform.forward);
		
		if (triggerPressed) triggerHeld = true;
	}
}
