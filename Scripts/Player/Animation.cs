using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Animation : MonoBehaviour
{
    public float speed = 3f;
    public Animator animator; // Animator'ý atayacaðýz
    private CharacterController controller;

    void Start()
    {
        // Karakterin CharacterController'ýný alýyoruz
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Input alýyoruz (WASD ya da ok tuþlarýyla hareket)
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // Hareket yönünü ayarlýyoruz
        Vector3 move = transform.right * moveX + transform.forward * moveZ;

        // Karakteri hareket ettiriyoruz
        controller.Move(move * speed * Time.deltaTime);

        // Hareket ediyorsa animasyonu walking yap, etmiyorsa idle yap
        if (move != Vector3.zero)
        {
            animator.SetBool("isWalking", true);
        }
        else
        {
            animator.SetBool("isWalking", false);
        }
    }
}
