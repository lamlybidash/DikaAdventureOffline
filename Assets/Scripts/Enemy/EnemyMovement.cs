using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float patrolSpeedTemp = 2f;
    public float chaseSpeedTemp = 4f;

    public Transform[] patrolPoints;
    private int currentPoint = 0;

    private Rigidbody2D rb;
    private Animator animator;
    private Enemy e;
    private EnemyAttack attack;

    private bool isIdle;
    void Awake()
    {
        e = GetComponent<Enemy>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        attack = GetComponent<EnemyAttack>();
    }

    private void Start()
    {
        isIdle = false;
        patrolSpeed = e.data.patrolSpeed;
        chaseSpeed = e.data.chaseSpeed;
        patrolSpeedTemp = patrolSpeed;
        chaseSpeedTemp = chaseSpeed;
    }

    public void Patrol()
    {
        if (patrolPoints.Length == 0)
        {
            SetFalseBoolAnimator("Walk");
            return;
        }
        SetFalseBoolAnimator("Run");
        SetFalseBoolAnimator("Idle");
        animator.SetBool("Walk", true);
        Transform target = patrolPoints[currentPoint];
        MoveTowards(target.position, patrolSpeed);
        if (Mathf.Abs(transform.position.x - target.position.x) < 0.2f)
        {
            currentPoint = (currentPoint + 1) % patrolPoints.Length;
        }

    }

    public void Chase(Transform player)
    {
        SetFalseBoolAnimator("Walk");
        SetFalseBoolAnimator("Idle");
        animator.SetBool("Run", true);
        if(attack.currentState != EnemyAttack.AttackState.Attacking)
        {
            ContinueF();
        }
        MoveTowards(player.position, chaseSpeed);
    }

    public void Idle()
    {
        patrolSpeed = 0f;
        chaseSpeed = 0f;
        SetFalseBoolAnimator("Run");
        SetFalseBoolAnimator("Walk");
        animator.SetBool("Idle", true);
    }

   

    public void ContinueF()
    {
        patrolSpeed = patrolSpeedTemp;
        chaseSpeed = chaseSpeedTemp;
    }

    private void MoveTowards(Vector2 target, float speed)
    {
        Vector2 dir = (target - (Vector2)transform.position).normalized;
        rb.velocity = new Vector2(dir.x * speed, rb.velocity.y);
        // Flip
        if (dir.x != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Sign(dir.x) * Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
    }
    private void SetFalseBoolAnimator(string status)
    {
        if (animator.GetBool(status) == true)
        {
            animator.SetBool(status, false);
        }
    }

}