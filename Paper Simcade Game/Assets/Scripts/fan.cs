using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fan : MonoBehaviour
{
    public float FanForce = 10f;
    
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.attachedRigidbody) return; // RigidBody check
        
        Debug.Log("Inside fan area");
        // Used to godot, thought negative was forward so have to negate the transform forward
        other.attachedRigidbody.AddForce(-transform.forward * FanForce); 
    }
}
