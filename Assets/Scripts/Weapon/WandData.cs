using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "GameData/Create Wand Data", fileName = "WandData")]
public class WandData : ScriptableObject
{
    public string idItem;   //Mẫu
    public float damage;
    public float manaN;
    public float manaA;
    public float manaB;
    public float cds;
    [TextArea] public string des;

    public Sprite image;
    public GameObject prefab;
}
