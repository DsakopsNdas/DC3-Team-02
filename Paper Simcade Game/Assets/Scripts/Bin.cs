using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Bin : MonoBehaviour
{
    public int score = 0;
    public Fan fan;

    public TMP_Text score_text;
    
    private void OnScore()
    {
        score++;
        if (fan) fan.IncreaseDifficulty();
        if (score_text) score_text.text = $"Score: {score}";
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
