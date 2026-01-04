using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventorySystem : MonoBehaviour
{
    public static InventorySystem instance;     
    public Image[] inventorySlots;             
    public Image detailViewImage;              
    public GameObject detailViewPanel;          
    private bool isDetailViewActive = false;    

    public Animator slot2Animator;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        
        detailViewPanel.SetActive(false);
    }

    
    private void ShowDetailView()
    {
        if (inventorySlots.Length > 0 && inventorySlots[0].sprite != null)
        {
            detailViewImage.sprite = inventorySlots[0].sprite; 
            detailViewPanel.SetActive(true);                   
            isDetailViewActive = true;
        }
    }

    
    private void HideDetailView()
    {
        detailViewPanel.SetActive(false);   
        isDetailViewActive = false;
    }

    private void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            if (!isDetailViewActive)
            {
                ShowDetailView();   
            }
            else
            {
                HideDetailView();   
            }
        }
    }

    // Collider'dan geçince item eklemek için fonksiyon
    public void AddItemToSlot(int slotIndex, Sprite itemImage)
    {
        if (slotIndex >= 0 && slotIndex < inventorySlots.Length)
        {
            inventorySlots[slotIndex].sprite = itemImage;    // Slot'a görsel ekle
            inventorySlots[slotIndex].enabled = true;        // Slotu görünür yap
            
            if (slotIndex == 1 && slot2Animator != null)
            {
                slot2Animator.SetBool("Added", true);
            }
        }
    }
}
