using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerData
{
    public string id;
    public string displayName;
    public string avatarName;
    public int sex;
    public int level;
    public int gold;
}

[System.Serializable]
public class ChatMessage
{
    public string SenderId;
    public string ReceiverId;
    public string Content;
    public DateTime CreatedAt;
}

public class Conversation
{
    public string UserId; // người đang chat cùng
    public List<ChatMessage> Messages = new();
}


[System.Serializable]
public class ItemInstance
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public int ItemDefinitionId { get; set; }
    public int Level { get; set; }
    public int Quality { get; set; }
    public string BonusStats { get; set; } // JSON
    public bool IsLocked { get; set; }
}


[System.Serializable]
public class DropItemData
{
    public int itemDefId;   // ItemDefinitionData id
    public float dropRate;  // 0 → 1 (ví dụ 0.3 = 30%)
    public int minQuantity;
    public int maxQuantity;
}

[System.Serializable]
public class StatCharacterPoint
{
    public int HP = 0;
    public int MP = 0;
    public int Speed = 0;
    public int AP = 0;
    public int MPGen = 0;
    public int Def = 0;
    public int Free = 0;
}

[System.Serializable]
public class ChestItem
{
    public int itemID;
    public int amount;
}

[System.Serializable]
public class SoundData
{
    public string id;
    public AudioClip clip;
    public float volume = 1f;
}

[System.Serializable]
public class ItemStack
{
    public int itemDefId;
    public int quantity;

    public ItemStack(int id, int amount)
    {
        itemDefId = id;
        quantity = amount;
    }
}


[System.Serializable]
public class SaveData
{
    public List<ItemStack> inventory;

    public float playerPosX;
    public float playerPosY;

    public float checkpointX;
    public float checkpointY;

    public List<string> openedChests; // ID của chest đã mở

    public StatCharacterPoint stats;
    public int level;
    public float exp_c;
    public float exp_n;
}