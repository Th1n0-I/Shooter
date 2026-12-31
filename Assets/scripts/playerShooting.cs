using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class playerShooting : MonoBehaviour {
	[Header("Settings")]
	[SerializeField] private float bulletSpeed = 375f;
	[SerializeField] private float bulletMass = 0.008f;
	
	[Header("References")]
	[SerializeField] private GameObject bulletHolePrefab;
	[SerializeField] private GameObject bloodParticleSystem;
	
    private void OnAttack(InputValue input) {
	    var rayCast = Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out var hit);
	    
	    if (!rayCast) return;
	    
	    
	    
	    
	    

	    

	    var     surface = hit.collider.GetComponentInParent<SurfaceContainer>().Surface;

	    var     speed = bulletSpeed;
	    
	    while (speed > 0) {
		    surface.OnHit(hit, ref speed, Camera.main.transform.forward, out var exit);
		    rayCast = Physics.Raycast(exit, Camera.main.transform.forward, out hit);
		    if (!rayCast) break;

		    if (!hit.collider.gameObject.GetComponentInParent<enemyController>()) continue;
		    var ec = hit.collider.gameObject.GetComponentInParent<enemyController>();
		    ec.Die();
		    var eRb = hit.collider.gameObject.GetComponentInParent<Rigidbody>();
		    eRb.AddForceAtPosition(-hit.normal * bulletSpeed * bulletMass, hit.point, ForceMode.Impulse);
	    }
    }
}
