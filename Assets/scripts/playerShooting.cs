using UnityEngine;
using UnityEngine.InputSystem;

public class playerShooting : MonoBehaviour {
	[Header("References")]
	[SerializeField] private GameObject debugCube;

    private void OnAttack(InputValue input) {
	    var rayCast = Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out var hit);
	    if (rayCast) Instantiate(debugCube, hit.point, Quaternion.identity);
    }
}
