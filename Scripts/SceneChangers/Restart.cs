using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Restart : MonoBehaviour
{
    public Vector3 respawnPosition = new Vector3(2, 2, -39); 
    public Quaternion respawnRotation = Quaternion.identity; 

    private GameObject player;

    private void Start()
    {
        player = GameObject.FindWithTag("Player");  
    }

    public void RestartScene()
    {
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Eðer player objesi varsa konumu ayarla
        if (player != null)
        {
            player.transform.position = respawnPosition;
            player.transform.rotation = respawnRotation;
        }

        // Event'i temizle, böylece sahne her yüklendiðinde tetiklenmesin
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }   
}
