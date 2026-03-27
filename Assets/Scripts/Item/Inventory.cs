using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }


    public List<ItemStack> items = new List<ItemStack>();

    public void AddItem(int itemId, int amount)
    {
        var itemData = GameDatabase.Instance.itemDatabase.GetItemById(itemId);

        // Nếu item không stack, luôn tạo slot mới
        if (!itemData.isStackable)
        {
            items.Add(new ItemStack(itemId, amount));
            return;
        }

        // Tìm stack có sẵn
        foreach (var stack in items)
        {
            if (stack.itemDefId == itemId)
            {
                int space = itemData.maxStack - stack.quantity;

                if (space > 0)
                {
                    int addAmount = Mathf.Min(space, amount);
                    stack.quantity += addAmount;
                    amount -= addAmount;

                    if (amount <= 0)
                        return;
                }
            }
        }

        // Nếu còn dư, tạo stack mới
        while (amount > 0)
        {
            int addAmount = Mathf.Min(itemData.maxStack, amount);
            items.Add(new ItemStack(itemId, addAmount));
            amount -= addAmount;
        }
    }
}