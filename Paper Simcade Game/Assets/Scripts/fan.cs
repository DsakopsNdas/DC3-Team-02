using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fan : MonoBehaviour
{
    public float fanForce = 10f;
    public float swaySpeed = 1f;
    public float maxSwayAngle = 45f;
    Vector3 initialRotation;
    
    // Start is called before the first frame update
    void Start()
    {
        initialRotation = transform.localEulerAngles;
    }

    // Update is called once per frame
    void Update()
    {
        transform.localEulerAngles = new Vector3(0, Mathf.Cos(Time.time * swaySpeed) * maxSwayAngle, 0) + initialRotation;
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.attachedRigidbody) return; // RigidBody check
        
        Debug.Log("Inside fan area");
        // Used to godot, thought negative was forward so have to negate the transform forward
        other.attachedRigidbody.AddForce(-transform.forward * fanForce); 
    }
}
