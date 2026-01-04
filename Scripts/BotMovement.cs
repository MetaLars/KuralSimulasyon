using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotMovement : MonoBehaviour
{
    public UnityEngine.AI.NavMeshAgent agent;
    public Animator animator;           
    public Transform target;            

    void Start()
    {
        
        agent.SetDestination(target.position);
    }

    void Update()
    {
        
        float speed = agent.velocity.magnitude;

        
        animator.SetFloat("Speed", speed);

        if (speed < 0.1f)
        {
            
            animator.SetBool("isIdle", true);
        }
        else
        {
            
            animator.SetBool("isIdle", false);
        }
    }
}
