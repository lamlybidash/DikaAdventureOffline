public enum StatType
{
    Attack,
    Defense,
    HP,
    CritRate,
    CritDamage,
    AttackSpeed
}

[System.Serializable]
public class EquipmentStat
{
    public StatType Type;
    public float Value;
}