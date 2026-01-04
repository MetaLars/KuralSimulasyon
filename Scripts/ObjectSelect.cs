using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ObjectSelect : MonoBehaviour
{
    public float pickupRange = 3f;  
    public Transform holdPosition;  
    public Text text;
    private GameObject heldObject;  

    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldObject == null)
            {
                
                TryPickupObject();
            }
            else
            {
                
                DropObject();
            }
        }

        
        if (heldObject != null)
        {
            MoveObject();
        }
        else
        {
            GrabMessage();
        }
    }

    
    void TryPickupObject()
    {
        RaycastHit hit;
        // Kamera ortasýndan bir ray gönderir
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, pickupRange))
        {
            if (hit.collider != null && hit.collider.GetComponent<Rigidbody>())
            {
                
                PickupObject(hit.collider.gameObject);
            }
        }
    }

    
    void PickupObject(GameObject obj)
    {
        heldObject = obj;
        Rigidbody objRigidbody = obj.GetComponent<Rigidbody>();
        objRigidbody.useGravity = false;  
        objRigidbody.isKinematic = true;  
        obj.transform.position = holdPosition.position;  
        obj.transform.parent = holdPosition;  

        text.gameObject.SetActive(false);
    }

    
    void DropObject()
    {
        Rigidbody objRigidbody = heldObject.GetComponent<Rigidbody>();
        objRigidbody.useGravity = true; 
        objRigidbody.isKinematic = false;  
        heldObject.transform.parent = null;  
        heldObject = null;  
    }

    
    void MoveObject()
    {
        heldObject.transform.position = holdPosition.position;
    }

    void GrabMessage()
    {
        RaycastHit hit;
        
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, pickupRange))
        {
            // Eðer objede Rigidbody varsa ve alýnabilir bir obje ise
            if (hit.collider != null && hit.collider.GetComponent<Rigidbody>())
            {
                
                text.gameObject.SetActive(true);
           
                return;
            }
        }
        
        text.gameObject.SetActive(false);
    }
}
