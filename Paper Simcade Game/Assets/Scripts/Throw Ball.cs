using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ThrowBall : MonoBehaviour
{

    public Rigidbody ball;
    public bool ballThrown = false;

    [SerializeField] Vector2 pressMousePos;
    [SerializeField] Vector2 releaseMousePos;

    [SerializeField] public float throwForce;
    [SerializeField] public float upwardForce;

    // Start is called before the first frame update
    void Start()
    {
        pressMousePos = Vector2.zero;
        releaseMousePos = Vector2.zero;
    }

    // Update is called once per frame
    void Update()
    {
        if (ball == null)
        {
            ballThrown = false;
        }

        if (!ballThrown)
        {
            if (Input.GetMouseButtonDown(0))
            {
                pressMousePos = Input.mousePosition;
            }

            if (Input.GetMouseButtonUp(0))
            {
                releaseMousePos = Input.mousePosition;
                Throw();
            }
        }
    }

    void Throw()
    {
        if (ball == null)
        {
            ball = GameObject.FindWithTag("Player").GetComponent<Rigidbody>();
        }

        ball.constraints = RigidbodyConstraints.None;
        ball.AddForce((pressMousePos.x - releaseMousePos.x) * throwForce, (releaseMousePos.y - pressMousePos.y) * upwardForce, (pressMousePos.y - releaseMousePos.y) * throwForce);

        ballThrown = true;
    }
}
