using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public MonsterDropTable dropTable;
    public Enemy e;
    public Animator animator;

    public Transform hpBar;

    
    private float _totalHp;
    private float _currentHP;
    private float _multiHP;
    private float _bonusHP;

    private void Awake()
    {
        e = GetComponent<Enemy>();
        animator = GetComponent<Animator>();
        hpBar = transform.Find("HPBar/HPCurrent");
    }

    private void Start()
    {
        _totalHp = e.data.maxHealth;
        _currentHP = _totalHp;
        hpBar.localScale = new Vector3(1, 1, 1);
    }

    public void TakeDamage(float damage)
    {
        _currentHP = Mathf.Clamp(_currentHP - damage, 0, _totalHp);
        animator.SetTrigger("Hurt");
        hpBar.localScale = new Vector3(_currentHP / _totalHp, 1, 1);


        if (_currentHP <= 0) //Die
        {
            Die();
        }
    }

    public void Revive()
    {
        _currentHP = _totalHp;
        hpBar.localScale = new Vector3(1, 1, 1);
    }

    public void AddMultiHP(float multi)
    {
        _multiHP += multi;
    }
    public void AddBonusHP(float bonus)
    {
        _bonusHP += bonus;
    }

    public void Die()
    {
        CharacterController.instance.CurrentCharacter.GetComponent<CharacterExp>().GainExp(e.data.exp);
        var drops = DropManager.Instance.RollDrop(dropTable);

        foreach (var drop in drops)
        {
            DropManager.Instance.SpawnDrop(drop);
        }

        Destroy(gameObject);
    }

}