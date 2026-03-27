using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Game/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Base Stats")]
    public int maxHealth;
    public float moveSpeed;
    public float mass;

    [Header("Attack")]
    public int damage;
    public float attackRange;
    public float attackCooldown;
    public float windUpTime;
    public float recoverTime;

    [Header("Detection")]
    public float detectionRange;
    public float loseTargetRange;
    public float fieldOfView;
    public LayerMask targetLayer;

    [Header("Behavior")]
    public float patrolSpeed;
    public float chaseSpeed;
    public float idleTime;
    public bool canChase;
    public bool canPatrol;

    public enum AttackType { Melee, Ranged }

    [Header("Attack Type")]
    public AttackType attackType;

    [Header("Melee")]
    public float attackRadius;

    [Header("Ranged")]
    public GameObject projectilePrefab;
    public float projectileSpeed;

    [Header("Combat Feel")]
    public float knockbackForce;
    public float stunDuration;
    public bool canBeStunned;

    [Header("Special")]
    public bool canFly;
    public bool immuneToKnockback;
    public bool isBoss;

    public float exp;
}