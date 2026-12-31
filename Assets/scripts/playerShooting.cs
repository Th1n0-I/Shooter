using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class playerShooting : MonoBehaviour {
	[Header("Settings")]
	[SerializeField] private float impactForce;
	
	[Header("References")]
	[SerializeField] private GameObject bulletHolePrefab;
	[SerializeField] private GameObject bloodParticleSystem;

    private void OnAttack(InputValue input) {
	    var rayCast = Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out var hit);
	    
	    if (!rayCast) return;
	    
	    Instantiate(bulletHolePrefab, hit.point + hit.normal * 0.01f, Quaternion.LookRotation(-hit.normal), hit.collider.transform);	
	    
	    if (!hit.collider.gameObject.GetComponentInParent<enemyController>()) return;
	    var ec = hit.collider.gameObject.GetComponentInParent<enemyController>();
	    ec.Die();
	    var eRb = hit.collider.gameObject.GetComponentInParent<Rigidbody>();
	    eRb.AddForceAtPosition(-hit.normal * impactForce, hit.point, ForceMode.Impulse);
	    Instantiate(bloodParticleSystem, hit.point + 0.1f * hit.normal, Quaternion.LookRotation(hit.normal), hit.collider.transform);
    }
}
