using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetBall : MonoBehaviour
{
    public GameObject ballPrefab;
    public Transform ballSpawnPoint;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Space)) {
            foreach(GameObject activeBall in GameObject.FindGameObjectsWithTag("Player"))
            {
                Destroy(activeBall);
            }

            Instantiate(ballPrefab, ballSpawnPoint);
        }
    }
}
