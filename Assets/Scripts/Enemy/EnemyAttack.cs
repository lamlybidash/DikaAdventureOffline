using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class EnemyAttack : MonoBehaviour
{
    public enum AttackType { Melee, Ranged }
    public enum AttackState { Idle, WindUp, Attacking, Recover }

    [Header("General")]
    public AttackType attackType;
    public Transform target;

    [Header("Range & Cooldown")]
    public float attackRange = 2f;
    public float cooldown = 2f;
    private float cooldownTimer = 0f;

    [Header("Timing")]
    public float windUpTime = 0.5f;
    public float recoverTime = 0.5f;

    [Header("Damage")]
    public int damage = 10;

    [Header("Melee Settings")]
    public Transform attackPoint;
    public float attackRadius = 1f;
    public LayerMask playerLayer;

    [Header("Ranged Settings")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float projectileSpeed = 5f;

    public AttackState currentState = AttackState.Idle;
    private float stateTimer = 0f;

    private Animator animator;
    private EnemyMovement movement;
    private Enemy e;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        movement = GetComponent<EnemyMovement>();
        e = GetComponent<Enemy>();
    }

    void Start()
    {

    }

    void Update()
    {
        HandleCooldown();
        UpdateState();
    }

    // ================= CORE =================

    void HandleCooldown()
    {
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
        }
    }

    void UpdateState()
    {
        switch (currentState)
        {
            case AttackState.Idle:
                TryAttack();
                break;

            case AttackState.WindUp:
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0)
                {
                    PerformAttack();
                }
                break;

            case AttackState.Attacking:
                // Chờ animation event hoặc xử lý ngay
                movement.chaseSpeed = 0f;
                movement.patrolSpeed = 0f;
                break;

            case AttackState.Recover:
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0)
                {
                    SetState(AttackState.Idle);
                }
                break;
        }
    }

    public void TryAttack()
    {
        if (CanAttack())
        {
            FaceTarget();
            SetState(AttackState.WindUp);

        }
    }

    bool CanAttack()
    {
        if (target == null) return false;
        if (cooldownTimer > 0) return false;

        float dist = Vector2.Distance(transform.position, target.position);
        return dist <= attackRange;
    }

    void PerformAttack()
    {
        SetState(AttackState.Attacking);


        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }
        else
        {
            ExecuteAttackLogic();
        }
    }

    // ================= ATTACK LOGIC =================

    // GỌI TỪ ANIMATION EVENT (frame trúng đòn)
    public void ExecuteAttackLogic()
    {
        if (attackType == AttackType.Melee)
        {
            MeleeAttack();
        }
        if (attackType == AttackType.Ranged)
        {
            RangedAttack();
        }
    }

    void MeleeAttack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, playerLayer);
        SoundManager.Instance.PlaySFX("skeleton_attack");
        foreach (Collider2D hit in hits)
        {
            hit.GetComponent<CharacterHealth>()?.TakeDamage(damage);
        }
    }

    void RangedAttack()
    {
        if (projectilePrefab == null || firePoint == null) return;

        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        Bullet bl = proj.GetComponent<Bullet>();
        if (bl != null)
        {
            proj.SetActive(true);
            bl.OnCollisionEnter += LogicCollision;
            bl.typeBullet = TypeBullet.Enemy;
            Vector2 dir = (target.position - firePoint.position).normalized;
            bl.MoveF(projectileSpeed, dir.x >= 0 ? 1 : -1);
        }
    }

    // ================= STATE =================

    void SetState(AttackState newState)
    {
        currentState = newState;

        switch (newState)
        {
            case AttackState.WindUp:
                stateTimer = windUpTime;
                break;

            case AttackState.Attacking:
                // Sau khi animation xong → gọi EndAttack()
                break;

            case AttackState.Recover:
                stateTimer = recoverTime;
                cooldownTimer = cooldown;
                break;

            case AttackState.Idle:
                break;
        }
    }

    // GỌI TỪ ANIMATION EVENT (cuối animation)
    public void EndAttack()
    {
        movement.ContinueF();
        SetState(AttackState.Recover);
    }

    // ================= HELPERS =================

    void FaceTarget()
    {
        if (target == null) return;

        Vector3 scale = transform.localScale;

        if (target.position.x < transform.position.x)
            scale.x = -Mathf.Abs(scale.x);
        else
            scale.x = Mathf.Abs(scale.x);

        transform.localScale = scale;
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }

    public void LogicCollision(GameObject player)
    {
        CharacterHealth ch = player.GetComponent<CharacterHealth>();
        if (ch != null)
        {
            ch.TakeDamage(damage);
        }
    }
}