using System.Collections.Generic;

[System.Serializable]
public class EquipmentInstance
{
    public string InstanceId;     // GUID duy nhất
    public int ItemId;            // Link tới ItemDefinition

    public int EnhanceLevel;      // +1 +2 +3...
    public int ItemLevel;         // Level roll ngẫu nhiên

    public List<EquipmentStat> BaseStats;
    public List<EquipmentStat> BonusStats;

    public string OwnerPlayerId;
}