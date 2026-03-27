using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Wand : MonoBehaviour
{
    public string idItem;//Bản sao
    public WandData data;

    private void Awake()
    {
        InitData();
    }

    private void InitData()
    {

    }


    public abstract void AttackNomal();
    public abstract void ExecuteAttackNomal();
    public abstract void SkillA();
    public abstract void ExecuteSkillA();
    public abstract void SkillB();
    public abstract void ExecuteSkillB();
}