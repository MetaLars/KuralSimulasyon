using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrashCounter : MonoBehaviour
{
    public GameObject trashContainer; 
    public GameObject triggerObject;  

    private void Start()
    {
        
        triggerObject.SetActive(false);
    }

    private void Update()
    {
        
        CheckTrashStatus();
    }

    void CheckTrashStatus()
    {
        
        if (trashContainer.transform.childCount == 0)
        {
            ActivateTrigger();
        }
    }

    void ActivateTrigger()
    {
        
        triggerObject.SetActive(true);
    }
}
