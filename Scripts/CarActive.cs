using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CarActive : MonoBehaviour
{

    public GameObject imageObject;

    private void Start()
    {
       
        imageObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
            
            imageObject.SetActive(true);
        }
    }
}
