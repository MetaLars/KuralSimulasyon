using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MazeToCorridor : MonoBehaviour
{
    public Transform tpTransform;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.position = tpTransform.position;
            other.transform.rotation = tpTransform.rotation;

            SceneManager.LoadScene("Koridor");
        }
    }
}
