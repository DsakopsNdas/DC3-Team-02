using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Bin : MonoBehaviour
{
    public int score = 0;
    public Fan fan;
    
    private void OnScore()
    {
        score++;
        if (!fan) return;

        fan.IncreaseDifficulty();
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            OnScore();
            Debug.Log("wahoo");
        }
    }
}
