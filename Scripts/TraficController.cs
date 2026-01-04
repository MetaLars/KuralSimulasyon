using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TraficController : MonoBehaviour
{
    public GameObject red, yellow, green;
    public GameObject trigger, bekle;
    public float redTime, yellowTime, greenTime, time;

    void Start()
    {
            
    }

    void Update()
    {
        if (time < greenTime)
        {
            time += Time.deltaTime;
        }
        else
        {
            time = 0;
        }

        if (time < redTime)
        {
            red.GetComponent<Renderer>().material.EnableKeyword("_EMISSION");
            yellow.GetComponent<Renderer>().material.DisableKeyword("_EMISSION");
            green.GetComponent<Renderer>().material.DisableKeyword("_EMISSION");
            trigger.SetActive(true);
            bekle.SetActive(false);

        }
        if (time > redTime && time < yellowTime)
        {
            red.GetComponent<Renderer>().material.DisableKeyword("_EMISSION");
            yellow.GetComponent<Renderer>().material.EnableKeyword("_EMISSION");
            green.GetComponent<Renderer>().material.DisableKeyword("_EMISSION");
            trigger.SetActive(true);
            bekle.SetActive(false);
        }
        if (time > yellowTime)
        {
            red.GetComponent<Renderer>().material.DisableKeyword("_EMISSION");
            yellow.GetComponent<Renderer>().material.DisableKeyword("_EMISSION");
            green.GetComponent<Renderer>().material.EnableKeyword("_EMISSION");
            trigger.SetActive(false);
            bekle.SetActive(true);
        }
    }
}
