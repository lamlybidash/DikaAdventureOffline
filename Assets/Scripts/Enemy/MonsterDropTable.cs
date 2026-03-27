using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MonsterDrop", menuName = "Game/Monster Drop")]
public class MonsterDropTable : ScriptableObject
{
    public List<DropItemData> drops;
}