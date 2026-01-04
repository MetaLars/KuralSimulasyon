using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts
{
    public class GameManager : MonoBehaviour
    {
        public Card[] Cards;

        Card openCard1, openCard2;

        public float CardShowTime = 2;
        float cardCloseTime;
        bool card2Opened;
              
        void Start()
        {
           RandomizeCards();
        }      
        void Update()
        {
            if (card2Opened)
            {
                cardCloseTime += Time.deltaTime;
                if (cardCloseTime >= CardShowTime)
                {
                    checkForMatch();
                    card2Opened = false;
                    cardCloseTime = 0;
                }
            }          
        }
        public void RandomizeCards()
        {
            for (int i = Cards.Length - 1; i > 0; i--)
            {
                Card card = Cards[i];
                int otherCardIndex = UnityEngine.Random.Range(0, i);
                Card otherCard = Cards[otherCardIndex];
                Vector3 temPos = card.transform.position; 
                card.transform.position = otherCard.transform.position;
                otherCard.transform.position = temPos; 

            }
        }
        public void CardOpened(Card card)
        {                                 
            if(openCard1 == null) 
            {
                openCard1 = card;
            }
            else 
            {
                openCard2 = card;
                card2Opened = true;
                

            }
        }

        void checkForMatch() 
        {
            if (openCard1.Icon == openCard2.Icon)
            {
                
                Destroy(openCard1.gameObject);  
                Destroy(openCard2.gameObject);  
            }
            else
            {
                
                openCard1.CloseCard();
                openCard2.CloseCard();
            }

            openCard1 = null;
            openCard2 = null;
        }
    }
}
