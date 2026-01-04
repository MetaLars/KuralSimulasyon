using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RCY_Point : MonoBehaviour
{
    public int count = 19;
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            if (CompareTag("GlassBin"))
            {
                if (other.CompareTag("Glass"))
                {
                    PointManager.instance.UpdateScore(10);
                }
                else
                {
                    PointManager.instance.UpdateScore(-5);
                }
            }
            else if (CompareTag("PlasticBin"))
            {
                if (other.CompareTag("Plastic"))
                {
                    PointManager.instance.UpdateScore(10);
                }
                else
                {
                    PointManager.instance.UpdateScore(-5);
                }
            }
            else if (CompareTag("PaperBin"))
            {
                if (other.CompareTag("Paper"))
                {
                    PointManager.instance.UpdateScore(10);
                }
                else
                {
                    PointManager.instance.UpdateScore(-5);
                }
            }

            Destroy(other.gameObject);
            count--;
        }
        if (count == 0)
        {
            
        }
    }
}
