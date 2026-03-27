using UnityEngine;

public enum EnemyState
{
    Idle,
    Patrol,
    Chase,
    Attack
}

public class EnemyAI : MonoBehaviour
{
    public EnemyState currentState;

    public Transform player;
    public float detectionRange;
    public float loseTargetRange;
    public float attackRange;

    private EnemyMovement movement;
    private EnemyAttack attack;

    private Enemy e;

    void Start()
    {
        e = GetComponent<Enemy>();
        movement = GetComponent<EnemyMovement>();
        attack = GetComponent<EnemyAttack>();

        currentState = EnemyState.Patrol;
    }

    void Update()
    {
        float dist = Vector2.Distance(transform.position, player.position);
        Debug.Log("currentState = " + currentState);
        switch (currentState)
        {
            case EnemyState.Patrol:
                {
                    movement.Patrol();

                    if (dist <= detectionRange)
                        currentState = EnemyState.Chase;
                    break;
                }


            case EnemyState.Chase:
                {
                    movement.Chase(player);
                    if (dist <= attackRange)
                    {
                        currentState = EnemyState.Attack;
                    }
                    else
                    {
                        if (dist > loseTargetRange)
                        {
                            currentState = EnemyState.Patrol;
                        }
                    }

                    break;
                }

            case EnemyState.Attack:
                {
                    //attack.TryAttack();
                    movement.Idle();
                    if (dist > attackRange && attack.currentState != EnemyAttack.AttackState.Attacking)
                    {
                        currentState = EnemyState.Chase;
                    }
                    break;
                }
        }
    }
}