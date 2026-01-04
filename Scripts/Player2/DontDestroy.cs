using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DontDestroy : MonoBehaviour
{
    private static DontDestroy instance;
    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);  // Karakterin sahne geçiþlerinde yok olmasýný engeller
        }
    }

    public void ChangeScene(string sceneName)
    {
        // Sahneyi deðiþtir
        SceneManager.LoadScene(sceneName);
    }
}
