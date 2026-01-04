using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public Transform targetPosition;
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) // Oyuncu trigger alanýna girdiðinde
        {
            other.transform.position = targetPosition.position;
            other.transform.rotation = targetPosition.rotation;

            SceneManager.LoadScene("Maze");
        }
    }
}