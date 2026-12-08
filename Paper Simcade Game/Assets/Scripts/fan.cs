using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fan : MonoBehaviour
{
    const float startFanForce = 0.1f;
    const float startSwaySpeed = 1f; 
    const float maxFanForce = 0.5f;
    const float maxSwaySpeed = 5f;

    public float fanForce = 0.1f;
    public float swaySpeed = 1f;
    public float maxSwayAngle = 45f;
    
    Vector3 initialRotation;

    float difficulty = 0.1f;
    
    // Start is called before the first frame update
    void Start()
    {
        fanForce = startFanForce;
        swaySpeed = startSwaySpeed;

        initialRotation = transform.localEulerAngles;
    }

    // Update is called once per frame
    void Update()
    {
        transform.localEulerAngles = new Vector3(0, Mathf.Cos(Time.time * swaySpeed) * maxSwayAngle, 0) + initialRotation;
    }

    public void IncreaseDifficulty()
    {
        difficulty = Mathf.Clamp(difficulty + (1f - difficulty) * 0.1f, 0f, 1f);

        fanForce = Mathf.Lerp(startFanForce, maxFanForce, difficulty);
        swaySpeed = Mathf.Lerp(startSwaySpeed, maxSwaySpeed, difficulty);

        Debug.Log(difficulty);
    }
    
    private void OnTriggerStay(Collider other)
    {
        if (!other.attachedRigidbody) return; // RigidBody check
        
        Debug.Log("Inside fan area");
        // Used to godot, thought negative was forward so have to negate the transform forward
        other.attachedRigidbody.AddForce(-transform.forward * fanForce); 
    }
}
