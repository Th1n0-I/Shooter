using System;
using UnityEngine;
using Random = UnityEngine.Random;

[CreateAssetMenu(fileName = "SurfaceType", menuName = "Scriptable Objects/SurfaceType"), Serializable]
public class SurfaceType : ScriptableObject {
	[SerializeField] private GameObject bulletEffectPrefab;
	[SerializeField] private float      hardness;

	private void PlaceBulletEffects(Vector3 position, Vector3 normal, Vector3 bulletDir, Transform parent) {
		var didi = Instantiate(bulletEffectPrefab, position, Quaternion.LookRotation(-normal) * Quaternion.AngleAxis(Random.Range(0f, 360f), Vector3.forward), parent);
		var didiReflect = didi.GetComponentsInChildren<ReflectParticles>();
		foreach (var r in didiReflect) {
			r.Reflect(bulletDir, normal);
		}
	}
	
	public void OnHit(RaycastHit hit, ref float speed, Vector3 bulletDir, float bulletMass, out RaycastHit exit) {
		var rayCast = hit.collider.Raycast(new Ray(hit.point + bulletDir.normalized * ((0.5f * bulletMass * speed * speed) / hardness), -bulletDir.normalized), out RaycastHit newHit, ((0.5f * bulletMass * speed * speed) / hardness));
		
		PlaceBulletEffects(hit.point, hit.normal, bulletDir, hit.collider.transform);
		
		exit = newHit;
		if (!rayCast) {
			speed = 0;
			return;
		}
		
		PlaceBulletEffects(newHit.point, newHit.normal, bulletDir, newHit.collider.transform);
		
		var energy     = 0.5f * bulletMass * speed * speed;
		var energyLeft = Mathf.Max(0, energy - hardness * Vector3.Distance(hit.point, newHit.point)) ;
		speed = Mathf.Sqrt(2f * energyLeft / bulletMass);
	}
}
