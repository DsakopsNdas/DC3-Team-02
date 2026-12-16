using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] GameObject activeBall;

    [SerializeField] GameObject ballPrefab;
    [SerializeField] Transform ballSpawnPoint;

    [SerializeField] Vector2 currentMousePos;
    [SerializeField] Vector2 pressMousePos;
    [SerializeField] Vector2 releaseMousePos;

    [SerializeField] public float throwForce = 0.005f;
    [SerializeField] public float upwardForce = 0.005f;

    [SerializeField] GameObject powerBar;

    // Start is called before the first frame update
    void Start()
    {
        pressMousePos = Vector2.zero;
        releaseMousePos = Vector2.zero;

        activeBall = Instantiate(ballPrefab, ballSpawnPoint);
    }

    // Update is called once per frame
    void Update()
    {
        if (activeBall != null)
        {
            if (Input.GetMouseButtonDown(0))
            {
                pressMousePos = Input.mousePosition;
            }

            if (Input.GetMouseButton(0))
            {
                currentMousePos = Input.mousePosition;
            }

            if (Input.GetMouseButtonUp(0))
            {
                releaseMousePos = Input.mousePosition;
                Throw();
            }

            powerBar.GetComponent<RectTransform>().sizeDelta = new Vector2(100, Vector2.Distance(pressMousePos, currentMousePos));
            powerBar.GetComponent<RectTransform>().localEulerAngles = new Vector3(0, 0, (currentMousePos.x - pressMousePos.x) * -0.25f);
        }

        if (Input.GetKeyUp(KeyCode.Space) && Input.GetMouseButton(0) == false)
        {
            foreach (GameObject activeBall in GameObject.FindGameObjectsWithTag("Player"))
            {
                Destroy(activeBall);
            }

            activeBall = Instantiate(ballPrefab, ballSpawnPoint);
        }
    }

    void Throw()
    {
        activeBall.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
        activeBall.GetComponent<Rigidbody>().AddForce((pressMousePos.x - releaseMousePos.x) * throwForce, (releaseMousePos.y - pressMousePos.y) * upwardForce, (pressMousePos.y - releaseMousePos.y) * throwForce);

        activeBall = null;
        pressMousePos = Vector2.zero;
        currentMousePos = Vector2.zero;
        releaseMousePos = Vector2.zero;
    }
}
