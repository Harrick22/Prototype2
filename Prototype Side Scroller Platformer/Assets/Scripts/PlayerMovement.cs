using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    public CharacterController2D controller;
    public Animator animator;

    public float runSpeed = 40f;

    private PlayerStats stats;          

    float horizontalMove = 0f;
    bool jump = false;
    bool crouch = false;

    void Awake()                       
    {
        stats = GetComponent<PlayerStats>();
    }

    
    void Update()
    {

        
        horizontalMove = Input.GetAxisRaw("Horizontal") * runSpeed * stats.SpeedMultiplier;

        controller.jumpMultiplier = stats.JumpMultiplier;

        animator.SetFloat("Speed", Mathf.Abs(horizontalMove));

        if (Input.GetButtonDown("Jump"))
        {
            jump = true;
            animator.SetBool("IsJumping", true);
        }

        if (Input.GetButtonDown("Crouch"))
        {
            crouch = true;
        }
        else if (Input.GetButtonUp("Crouch"))
        {
            crouch = false;
        }

    }

    public void OnLanding()
    {
        animator.SetBool("IsJumping", false);
    }

    void FixedUpdate()
    {
        
        controller.Move(horizontalMove * Time.fixedDeltaTime, crouch, jump);
        jump = false;
    }
}