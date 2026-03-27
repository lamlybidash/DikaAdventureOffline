using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterAnimEvent : MonoBehaviour
{
    public void NomalAttackEvent()
    {
        SkillController.instance.ExecuteAttackNomal();
    }
}