using Assets.Scripts;
using UnityEngine;

public class Card : MonoBehaviour
{
    public Sprite Icon;
    private bool isOpen;

    public GameObject CardBack;
    public GameObject CardFront;
    public GameObject CardIcon;

    GameManager GameManagerObj;

    public bool IsOpen
    {
        get { return isOpen; }
    }
    
    void Start()
    {
        SpriteRenderer spriteRendererObj = CardIcon.GetComponent<SpriteRenderer>();
        spriteRendererObj.sprite = Icon;

        GameManagerObj = FindAnyObjectByType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnMouseDown()
    {
        OpenCard();
    }
    public void OpenCard()
    {   
        isOpen = true;
        CardBack.SetActive(false);
        CardFront.SetActive(true);
        GameManagerObj.CardOpened(this);
    }

    public void CloseCard()
    {
        isOpen = false;
        CardBack.SetActive(true);
        CardFront.SetActive(false);
    }
}
