using System;
using UnityEngine;
using Random = UnityEngine.Random;

[CreateAssetMenu(fileName = "SurfaceType", menuName = "Scriptable Objects/SurfaceType"), Serializable]
public class SurfaceType : ScriptableObject {
	[SerializeField] private GameObject bulletHoleDecal;
	[SerializeField] private GameObject bulletHitParticle;
	[SerializeField] private float      hardness;

	private void PlaceBulletEffects(Vector3 position, Vector3 normal, Transform parent) {
		Instantiate(bulletHoleDecal, position + normal * 0.01f, Quaternion.LookRotation(-normal) * Quaternion.AngleAxis(Random.Range(0f, 360f), Vector3.forward), parent);	
		Instantiate(bulletHitParticle, position + 0.1f * normal, Quaternion.LookRotation(normal), parent);
	}
	
	public void OnHit(RaycastHit hit, ref float speed, Vector3 bulletDir, out Vector3 exit) {
		var rayCast = hit.collider.Raycast(new Ray(hit.point + bulletDir.normalized * (speed / hardness), -bulletDir.normalized), out RaycastHit newHit, speed / hardness);
		
		PlaceBulletEffects(hit.point, hit.normal, hit.collider.transform);

		exit = Vector3.zero;
		if (!rayCast) return;
		exit = newHit.point;
		
		PlaceBulletEffects(newHit.point, newHit.normal, newHit.collider.transform);
		
		
		speed -= hardness * Vector3.Distance(hit.point, newHit.point);
	}
}
