using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Game/Item Database")]
public class ItemDatabase : ScriptableObject
{
    public List<ItemDefinitionData> items;

    private Dictionary<int, ItemDefinitionData> itemDict;

    public void Init()
    {
        itemDict = new Dictionary<int, ItemDefinitionData>();

        foreach (var item in items)
        {
            itemDict[item.id] = item;
        }
    }

    public ItemDefinitionData GetItemById(int id)
    {
        if (itemDict == null)
            Init();

        return itemDict.ContainsKey(id) ? itemDict[id] : null;
    }
}