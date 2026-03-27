using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    private Rigidbody2D rb;
    private Transform groundCheck;
    private LayerMask groundLayer;
    private Animator animator;
    private Character character;

    [SerializeField] private float jumpingPower;
    private bool isFacingRight;
    private bool isUnlockedDoubleJump;
    private bool isJumping;

    private float limitMove;
    private int countJump;
    private bool canDoubleJump = false;

    public float moveSpeed = 5f;
    public int direction;   // -1 = trái, 1 = phải

    private int leftPressed = 0;
    private int rightPressed = 0;
    private bool grounded = true;

    private Coroutine checkMaxHC;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        groundCheck = transform.Find("GroundCheck");
        groundLayer = LayerMask.GetMask("Ground");
        animator = GetComponent<Animator>();
        character = GetComponent<Character>();
    }

    void Start()
    {
        moveSpeed = character.data.Speed;
        isFacingRight = true;
        limitMove = 25f;
        countJump = 0;
        isUnlockedDoubleJump = false;
    }

    private void FixedUpdate()
    {
        MoveF();
    }
    private void MoveF()
    {
        if (direction != 0)
        {

            rb.velocity = new Vector2(direction * moveSpeed, rb.velocity.y);
            
            //Flip
            if (direction == -1)
            {
                transform.rotation = Quaternion.Euler(0, 180, 0);
            }
            else
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }

            AnimManager.instance.SetBool(animator, "IsRun", true);
        }

        if (Mathf.Abs(rb.velocity.x) <= 0.1f)
        {
            AnimManager.instance.SetBool(animator, "IsRun", false);
        }
    }

    public void JumpF()
    {
        if(grounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpingPower);
            countJump--;
            AnimManager.instance.SetTrigger(animator,"Jump");
            isJumping = true;
            checkMaxHC = StartCoroutine(CheckMaxH());
            SoundManager.Instance.PlaySFX("jump");
            StartCoroutine(CheckEndJump());
        }

        if(isJumping)
        {
            DoubleJumpF();
        }
    }

    private void DoubleJumpF()
    {
        if (isUnlockedDoubleJump)
        {
            if (countJump > 0)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpingPower);
                countJump--;
            }
        }
    }

    private IEnumerator CheckMaxH()
    {
        // Tìm đỉnh tầm nhảy
        float oldV, newV;
        oldV = rb.velocity.y;
        newV = rb.velocity.y;
        while (Mathf.Sign(oldV) == Mathf.Sign(newV))
        {
            oldV = newV;
            yield return null;
            newV = rb.velocity.y;
        }
    }

    private IEnumerator CheckEndJump()
    {
        bool isGround;
        isGround = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
        yield return new WaitForSeconds(0.05f);
        while (true)
        {
            isGround = Physics2D.OverlapCircle(groundCheck.position, 0.3f, groundLayer);
            if (isGround == true)
            {
                if (isJumping == true)
                {
                    isJumping = false;
                    AnimManager.instance.SetTrigger(animator, "Grounding");
                    break;
                }
            }
            yield return null;
        }
    }
  
    private void Move()
    {
        if (direction != 0)
        {

            rb.velocity = new Vector2(direction * moveSpeed, rb.velocity.y);
            if (direction == -1)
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
        rb.velocity = new Vector2(rb.velocity.x, jumpingPower);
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


    public void Idle()
    {
        rb.velocity = new Vector2(0, 0);
    }
}