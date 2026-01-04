using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderInventory : MonoBehaviour
{
    public Sprite slot2ItemImage;   
    public Sprite slot3ItemImage;   

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Slot2"))
        {
            InventorySystem.instance.AddItemToSlot(1, slot2ItemImage);  // 1 = Slot2
            Destroy(other.gameObject); 
        }

        
        if (other.CompareTag("Slot3"))
        {
            InventorySystem.instance.AddItemToSlot(2, slot3ItemImage);  // 2 = Slot3
            Destroy(other.gameObject);  
        }
    }
}
