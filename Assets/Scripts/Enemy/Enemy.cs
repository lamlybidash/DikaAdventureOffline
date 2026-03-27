using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemyData data;

    private void Awake()
    {
        InitData();
    }

    public void InitData()
    {
        //GetComponent<EnemyAttack>().SetupData(data.damage,);
            
    }
}