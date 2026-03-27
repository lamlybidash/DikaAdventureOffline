using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "CharacterData", menuName = "GameData/Character Data")]
public class CharacterData : ScriptableObject
{
    public float HP;
    public float MP;
    public float Speed;
    public float AP;
    public float MPGen;
    public float Def;
    
    // StatPerPoint
    public float HPpp;
    public float MPpp;
    public float Speedpp;
    public float APpp;
    public float MPGenpp;
    public float Defpp;
}