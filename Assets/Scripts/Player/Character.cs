using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    public CharacterData data;
    public StatCharacterPoint points = new StatCharacterPoint();


    public float HP
    {
        get
        {
            return data.HP + points.HP * data.HPpp;
        }
    }

    public float MP
    {
        get
        {
            return data.MP + points.MP * data.MPpp;
        }
    }
    public float Speed
    {
        get
        {
            return data.Speed + points.Speed * data.Speedpp;
        }
    }
    public float AP
    {
        get
        {
            return data.AP + points.AP * data.APpp;
        }
    }
    public float MPGen
    {
        get
        {
            return data.MPGen + points.MPGen * data.MPGenpp;
        }
    }
    public float Def
    {
        get
        {
            return data.Def + points.Def * data.Defpp;
        }
    }

    private void Awake()
    {
        InitData();
    }

    private void InitData()
    {
    }

}