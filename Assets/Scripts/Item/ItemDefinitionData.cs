using UnityEngine;

[CreateAssetMenu(fileName = "Item_", menuName = "Game/Item Definition")]
public class ItemDefinitionData : ScriptableObject
{
    public int id;
    public string itemName;
    public Sprite icon;
    public string description;
    public bool isStackable = true;
    public int maxStack = 99;
    public ItemType itemType;
}
public enum ItemType
{
    Consumable,
    Equipment,
    Material
}