using UnityEngine;

public class ReflectParticles : MonoBehaviour
{
	public void Reflect(Vector3 incomingDirection, Vector3 normalDirection) {
		transform.rotation = Quaternion.LookRotation(Vector3.Reflect(incomingDirection, normalDirection));
	}
}
