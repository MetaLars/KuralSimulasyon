using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CarController : MonoBehaviour
{
    public Transform[] waypoints;
    public int pointCount;
    public NavMeshAgent nav;
    public float normalSpeed, dist;

    void Start()
    {
        nav = GetComponent<NavMeshAgent>();
    }

    void FixedUpdate()
    {
        nav.SetDestination(waypoints[pointCount].position);
        dist = Vector3.Distance(transform.position, waypoints[pointCount].position);
        if (dist < 1)
        {
            pointCount++;
        }

        if (Physics.Raycast(transform.position, transform.forward, 8))
        {
            nav.speed = 0;
        }
        else
        {
            nav.speed = normalSpeed;
        }

        if (pointCount == waypoints.Length)
        {
            pointCount = 0;
        }
    }
}
