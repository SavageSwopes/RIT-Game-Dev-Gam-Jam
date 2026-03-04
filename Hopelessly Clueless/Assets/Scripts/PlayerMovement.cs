using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Variables")]
    [SerializeField] private float sprintMultiplier = 1.5f;
    [SerializeField] private float speed = 1.0f;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] float jumpForce;
    [SerializeField] float sprintingJumpForce;
    private bool isFacingRight = true;
    private bool isSprinting;
    private float horizontal;


    [Header("Grounding")]
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask platformLayer;
    [SerializeField] private Transform groundCheck;
    private BoxCollider2D groundCheckCollider;

    [Header("Animation Variables")]
    [SerializeField] private Animator animator;

    [Header("Wall Check")]
    [SerializeField] private float wallCheckRadius = 0.2f;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private Transform wallCheck;

    [Header("Wall Movement")]
    [SerializeField] private float wallSlideSpeed = 2;
    //Wall Jumping
    [SerializeField] private Vector2 wallJumpPower = new Vector2(5f, 10f);
    [SerializeField] private float wallJumpTime = 0.2f;
    private BoxCollider2D wallBoxCollider;
    private bool isWallSliding;
    private bool isWallJumping;
    private float wallJumpDirection;
    private float wallJumpTimer;
    private bool grounded;
    private AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        rb = GetComponent<Rigidbody2D>();
    }



    private void Update()
    {
        ProcessWallSlide();
        ProccessWallJump();
        if (!isWallJumping)
        {
            Flip();
        }
        bool actuallySprinting = isSprinting && horizontal != 0;
        grounded = isGrounded();
        animator.SetFloat("yVelocity", rb.linearVelocity.y);
        animator.SetFloat("magnitude", Mathf.Abs(rb.linearVelocity.x));
        animator.SetBool("isWallSliding", isWallSliding);
        animator.SetBool("isGrounded", grounded);
        animator.SetBool("isRunning", actuallySprinting);
        animator.SetBool("isWallJumping", isWallJumping);

    }
     
    public void Move(InputAction.CallbackContext context)
    {
           horizontal = context.ReadValue<Vector2>().x;
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isSprinting = true;
        }
        else
        {
            isSprinting = false;
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (isGrounded())
        {
            if (context.performed)
            {
                if (isSprinting)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, sprintingJumpForce);
                    animator.SetTrigger("jump");
                    audioManager.PlaySFX(audioManager.jump);
                }
                else
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                    animator.SetTrigger("jump");
                    audioManager.PlaySFX(audioManager.jump);
                }


            }   
            else if (context.canceled && rb.linearVelocity.y > 0f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y*0.5f);
                animator.SetTrigger("jump");
                audioManager.PlaySFX(audioManager.jump);
            }
        }


        if(context.performed && wallJumpTimer > 0f)
        {
            isWallJumping = true;
            rb.linearVelocity = new Vector2(wallJumpDirection * wallJumpPower.x, wallJumpPower.y);
            wallJumpTimer = 0;

            audioManager.PlaySFX(audioManager.jump);

            //Force spite flip
            if (transform.localScale.x != wallJumpDirection)
            {
                isFacingRight = !isFacingRight;
                Vector3 ls = transform.localScale;
                ls.x *= -1f;
                transform.localScale = ls;
            }

            Invoke(nameof(CancelWallJump), wallJumpTime + 0.1f); //Wall Jump = 0.5f -- Jump again = 0.6f
        }

    }

    private bool WallCheck()
    {
        if (Physics2D.OverlapCircle(wallCheck.position, wallCheckRadius, wallLayer))
        {
            return true;
        }
        return false;
    }

    private bool isGrounded()
    {
        
        if (Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer) || Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer))
        {
            isWallJumping = false;
            return true;
        }
        return false;
    }

    /// <summary>
    /// Checks to see if not grounded and on a wall, then slows down fall.
    /// </summary>
    private void ProcessWallSlide()
    {
        if(!isGrounded() && WallCheck() && horizontal != 0)
        {
            isWallSliding = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, -wallSlideSpeed)); //caps fall rate
        }
        else
        {
            isWallSliding = false;
        }
    }

    private void ProccessWallJump()
    {
        if (isWallSliding)
        {
            wallJumpDirection = -transform.localScale.x;
            wallJumpTimer = wallJumpTime;

            CancelInvoke(nameof(CancelWallJump));
        }   
        else if (wallJumpTimer > 0f)
        {
            wallJumpTimer -= Time.deltaTime;
        }
    }

    private void CancelWallJump()
    {
        isWallJumping =  false;
    }

    /// <summary>
    /// Method for flipping spire direction.
    /// </summary>
    private void Flip()
    {
        
        if(isFacingRight && horizontal < 0 || !isFacingRight && horizontal > 0)
        {
            isFacingRight = !isFacingRight; 
            Vector3 ls = transform.localScale;
            ls.x *= -1f; //reverses character
            transform.localScale = ls;
        }
    }


    public void PlayFootstep()
    {
        if (grounded && horizontal != 0)
        {
            audioManager.PlaySFX(audioManager.walking);
        }
    }
    private void FixedUpdate()
    {
        float currentSpeed = isSprinting ? speed * sprintMultiplier : speed;
        if (!isWallJumping) //Checks to see if wall jumping, so that the wall jump doesn't get overriden
        {
            rb.linearVelocity = new Vector2(horizontal * currentSpeed, rb.linearVelocity.y);
        }
    }



}
