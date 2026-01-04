using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PointManager : MonoBehaviour
{
    public static PointManager instance;
    public Text ScoreText;
    public GameObject star1;
    public GameObject star2;
    public GameObject star3;
    public int starPoint1 = 60;
    public int starPoint2 = 115;
    public int starPoint3 = 190;

    private int score = 0;

    public AudioSource star1Sound;
    public AudioSource star2Sound;
    public AudioSource star3Sound;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        star1.SetActive(false);
        star2.SetActive(false);
        star3.SetActive(false);
    }

    public void UpdateScore(int points)
    {
        score += points;
        ScoreText.text = "Puan : " + score;

        if (score >= starPoint1 && !star1.activeSelf)
        {
            star1.SetActive(true);
            star1Sound.Play();
        }

        if (score >= starPoint2 && !star2.activeSelf)
        {
            star2.SetActive(true);
            star2Sound.Play();
        }

        if (score >= starPoint3 && !star3.activeSelf)
        {
            star3.SetActive(true);
            star3Sound.Play();
        }
    }
}