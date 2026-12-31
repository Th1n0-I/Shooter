using System.Collections.Generic;
using UnityEngine;

public class enemyController : MonoBehaviour {
	private List<Rigidbody> rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var temp = GetComponentsInChildren<Rigidbody>();
        rb = new List<Rigidbody>();
        foreach (var r in temp) {
	        rb.Add(r);
	        r.isKinematic = true;
        }
        
    }

    public void Die() {
	    foreach (var r in rb) r.isKinematic = false;
    }
}
