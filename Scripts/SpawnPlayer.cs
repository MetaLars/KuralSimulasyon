using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPlayer : MonoBehaviour
{
    void Start()
    {
        if (PlayerPrefs.HasKey("Koridor_PlayerX") && PlayerPrefs.HasKey("Koridor_PlayerY") && PlayerPrefs.HasKey("Koridor_PlayerZ"))
        {
            float x = PlayerPrefs.GetFloat("Koridor_PlayerX");
            float y = PlayerPrefs.GetFloat("Koridor_PlayerY");
            float z = PlayerPrefs.GetFloat("Koridor_PlayerZ");

            // Oyuncunun pozisyonunu eski haline getir
            transform.position = new Vector3(x, y, z);

            Debug.Log("Oyuncu geri yüklendi: " + new Vector3(x, y, z));
        }
        else
        {
            Debug.Log("Kaydedilmiþ pozisyon bulunamadý.");
        }
    }
}
