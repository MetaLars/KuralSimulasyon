using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CorridorToClass : MonoBehaviour
{
    public Transform tpLocation;
    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            other.transform.position = tpLocation.transform.position;

            SceneManager.LoadScene("Classroom");
            Destroy(other.gameObject);
        }

        
    }
}
