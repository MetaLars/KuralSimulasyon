using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BasketPoint : MonoBehaviour
{
    public Text scoreText;
    private int score = 0;
    public AudioSource fiftySound;
    public AudioSource hundredSound;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            if (other.CompareTag("Cloth"))
            {
                UpdateScore(10);
            }

            Destroy(other.gameObject);
        }
    }


    void UpdateScore(int point)
    {
        score += point;
        scoreText.text = "Puan : " + score;

        if (score == 50)
        {
            fiftySound.Play();
        }

        if (score == 100)
        {
            hundredSound.Play();
        }
    }
}
