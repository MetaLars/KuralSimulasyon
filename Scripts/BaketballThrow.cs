using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BaketballThrow : MonoBehaviour
{
    public float pickupRange = 3f;      
    public Transform holdPosition;      
    public Text text;
    public float throwForce = 10f;      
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

            
            if (Input.GetMouseButtonDown(0))
            {
                ThrowObject();  
            }
        }
        else
        {
            GrabMessage();
        }
    }

    // Obje almayý dener
    void TryPickupObject()
    {
        RaycastHit hit;
        // Kamera ortasýndan bir ray gönderir
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, pickupRange))
        {
            if (hit.collider != null && hit.collider.GetComponent<Rigidbody>())
            {
                // Obje taþýnabilir (Rigidbody içeriyor) ise onu tut
                PickupObject(hit.collider.gameObject);
            }
        }
    }

    // Objeyi tutma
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

    // Obje býrakma
    void DropObject()
    {
        Rigidbody objRigidbody = heldObject.GetComponent<Rigidbody>();
        objRigidbody.useGravity = true;  
        objRigidbody.isKinematic = false;  
        heldObject.transform.parent = null;  
        heldObject = null;  
    }

    // Objeyi hareket ettirme
    void MoveObject()
    {
        heldObject.transform.position = holdPosition.position;
    }

    // Objeyi fýrlatma
    void ThrowObject()
    {
        Rigidbody objRigidbody = heldObject.GetComponent<Rigidbody>();
        objRigidbody.isKinematic = false;  
        objRigidbody.useGravity = true;    
        heldObject.transform.parent = null; 
        // Kameranýn baktýðý yönde bir kuvvet uygula
        objRigidbody.AddForce(Camera.main.transform.forward * throwForce, ForceMode.Impulse);
        heldObject = null;  
    }

    
    void GrabMessage()
    {
        RaycastHit hit;
        // Kamera ortasýndan ray gönder
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, pickupRange))
        {
            
            if (hit.collider != null && hit.collider.GetComponent<Rigidbody>())
            {
                
                text.gameObject.SetActive(true);
                return;
            }
        }
        
        text.gameObject.SetActive(false);
    }
}
