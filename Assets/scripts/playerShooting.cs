using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class playerShooting : MonoBehaviour {
	[Header("References")]
	[SerializeField] private MeshRenderer bulletFlashRenderer;
	[SerializeField] private Gun currentGun;

	private void OnAttack(InputValue input) {
		currentGun.TriggerPressed(Mathf.Approximately(input.Get<float>(), 1));
	}
}