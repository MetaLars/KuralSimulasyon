using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowSpawner : MonoBehaviour
{
    public GameObject quadObject;

    
    void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
            
            Renderer quadRenderer = quadObject.GetComponent<Renderer>();

            if (quadRenderer != null)
            {
               
                quadRenderer.enabled = true;
            }           
        }
    }
}