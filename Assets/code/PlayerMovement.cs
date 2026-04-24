using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed;
    private float moveInput;
    public float jumpForce;
    private bool facingRight = true;
    public float jumpBoost;
    public float newSpeed;

    public Animator animator;

    private bool boosted = false;
    private bool canBoost = true;

    public Transform groundCheck;
    public float checkX;
    public float checkY;
    public LayerMask whatIsGround;
    public bool isGrounded = false;

    public bool knockbacked = false;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        newSpeed = speed;
    }

    private void Update()
    {
        isGrounded = Physics2D.OverlapBox(groundCheck.position, new Vector2(checkX, checkY), 0f, whatIsGround);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.velocity = Vector2.up * jumpForce;
        }

        if (isGrounded)
        {
            canBoost = true;
            StartCoroutine(downPeriod());

            animator.SetBool("onground", true);
            rb.velocity = new Vector2(moveInput * newSpeed, rb.velocity.y);
        }

        if (!isGrounded)
        {
            StartCoroutine(boostPeriod());

            animator.SetBool("onground", false);

            if(rb.velocity.y > 0f)
            {
                animator.SetBool("jumping", true);
            }

            else if(rb.velocity.y < 0f)
            {
                animator.SetBool("jumping", false);
            }
        }
    }




    private void FixedUpdate()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        if (!knockbacked)
        {
            rb.velocity = new Vector2(moveInput * newSpeed, rb.velocity.y);
        }

        if (Input.GetButton("Horizontal"))
        {
            animator.SetBool("running", true);
        }
        
        else if (!Input.GetButton("Horizontal"))
        {
            animator.SetBool("running", false);
        }

        if (facingRight == false && moveInput > 0)
        {
            Flip();
        }

        else if (facingRight == true && moveInput < 0)
        {
            Flip();
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 Scaler = transform.localScale;
        Scaler.x *= -1;
        transform.localScale = Scaler;
    }

    void Boost()
    {
        if (!canBoost) return;
        if(Input.GetButton("Horizontal") && boosted == false)
        {
            newSpeed += jumpBoost;
            boosted = true;
            canBoost = false;
        }
        else if (Input.GetButton("Horizontal") && boosted == true)
        {
            newSpeed += 1;
            canBoost = false;
        }
    }

    IEnumerator boostPeriod()
    {
        if (!canBoost) yield break;
        if (Input.GetButton("Horizontal")) Boost();
        yield return new WaitForSeconds(0.1f);
        canBoost = false;
    }

    IEnumerator downPeriod()
    {
        yield return new WaitForSeconds(0.1f);
        if(isGrounded == true)
        {
            newSpeed = speed;
            boosted = false;
        }
    }
}
