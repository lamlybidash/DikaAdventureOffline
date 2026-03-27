using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMovement : MonoBehaviour
{

    public float moveSpeed;
    public int direction;   // -1 = trái, 1 = phải
    public float force;

    private int leftPressed = 0;
    private int rightPressed = 0;
    private bool grounded = true;

    private Rigidbody2D rb;
    private Animator animator;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        Move();

    }

    private void Move()
    {
        if (direction != 0)
        {

            rb.velocity = new Vector2(direction * moveSpeed, rb.velocity.y);
            if(direction == -1)
            {
                transform.rotation = Quaternion.Euler(0, 180, 0);
            }
            else
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }

            AnimManager.instance.SetBool(animator, "IsRun", true);
        }

        if (rb.velocity.x <= 0.1f)
        {
            AnimManager.instance.SetBool(animator, "IsRun", false);
        }
    }

    public void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, force);
        grounded = false;
    }


    public void ChangeDirect(int dir)
    {
        if (dir == -1)
        {
            leftPressed = 1;
        }

        if (dir == 1)
        {
            rightPressed = 1;
        }

        UpdateDirection();
    }

    public void ReleaseDirection(int dir)
    {
        if (dir == -1)
        {
            leftPressed = 0;
        }
        if (dir == 1)
        {
            rightPressed = 0;
        }

        UpdateDirection();
    }

    void UpdateDirection()
    {
        direction = rightPressed - leftPressed;
    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            grounded = true;
            AnimManager.instance.SetTrigger(animator, "Grounding");
        }
    }

    public void SetupData(float speed)
    {
        moveSpeed = speed;
    }    
}