using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillController : MonoBehaviour
{

    public static SkillController instance;

    public Image img_skill_A;
    public Image img_skill_B;
    public Image img_nomal_attack;

    private Wand wand;
    private Character character;
    private Animator animator;

    private void Awake()
    {
        if (instance && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }


    private void Start()
    {
        WeaponController.instance.Register(ChangeWand);
        CharacterController.instance.Register(ChangeCharacter);
    }

    public void UseSkillA()
    {
        wand.SkillA();
        
    }

    public void UseSkillB()
    {
        wand.SkillB();
    }

    public void UseAttackNomal()
    {
        wand.AttackNomal();
        animator.SetTrigger("NormalAttack");
    }

    public void ExecuteAttackNomal()
    {
        wand.ExecuteAttackNomal();
    }
    public void ExecuteSkillA()
    {

    }
    public void ExecuteSkillB()
    {

    }

    public void ChangeWand(Wand wand)
    {
        this.wand = wand;
        //TODO thêm des + img
    }

    public void ChangeCharacter(Character character)
    {
        this.character = character;
        animator = character.GetComponent<Animator>();
    }

}