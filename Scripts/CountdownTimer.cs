using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CountdownTimer : MonoBehaviour
{
    public float timeRemaining = 60f; 
    public Text countdownText;        
    public GameObject timeUpMessage;
    public GameObject buttonGroup;

    void Start()
    {
        
        UpdateTimerText(timeRemaining);

        
        if (timeUpMessage != null)
        {
            timeUpMessage.SetActive(false);
        }

        if (buttonGroup != null)
        {
            buttonGroup.SetActive(false);
        }
    }

    void Update()
    {
        if (timeRemaining > 0)
        {
            
            timeRemaining -= Time.deltaTime;
            UpdateTimerText(timeRemaining);

            
            if (timeRemaining <= 0)
            {
                EndTimer();
            }
        }
    }

    void EndTimer()
    {
        
        if (timeUpMessage != null)
        {
            timeUpMessage.SetActive(true);  

        }

        if (buttonGroup != null)
        {
            buttonGroup.SetActive(true);
        }
    }

    
    void UpdateTimerText(float time)
    {
        
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);

        
        countdownText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
