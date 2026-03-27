using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StatPerPoint", menuName = "GameData/StatPerPoint")]
public class StatPerPoint : ScriptableObject
{
    public float HP;
    public float MP;
    public float Speed;
    public float AP;
    public float MPGen;
    public float Def;
}