using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

public class CharacterHealth : MonoBehaviour
{
    public Slider HealthBar;
    private Animator _animator;

    private float _totalHp;
    private float _currentHP;
    private float _multiHP;
    private float _bonusHP;

    private float _def;

    private Character character;

    private void Awake()
    {
        character = GetComponent<Character>();
        _animator = GetComponent<Animator>();
    }

    private void Start()
    {
        Revive();
    }

    public void TakeDamage(float damage)
    {
        _currentHP = Mathf.Clamp(_currentHP - Mathf.Max((damage - _def), 0), 0, _totalHp);
        HealthBar.value = (_currentHP / _totalHp);
        _animator.SetTrigger("Hurt");
        SoundManager.Instance.PlaySFX("hurt");
        if (_currentHP <= 0) //Die
        {
            Die();
        }
    }

    public void Revive()
    {
        _totalHp = character.HP;
        _def = character.Def;
        _currentHP = _totalHp;
        HealthBar.value = (_currentHP / _totalHp);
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
        GameController.instance.DieF();
    }

    public void SetupData(float hp, float def)
    {
        _totalHp = hp;
        _def = def;
    }
    public void OneShotKill()
    {
        _currentHP = 0;
        HealthBar.value = (_currentHP / _totalHp);
        if (_currentHP <= 0)
        {
            Die();
        }
    }
}
