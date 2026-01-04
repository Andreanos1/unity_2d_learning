using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public List<ItemData> items = new();

    public void Add(ItemData item)
    {
        if (item == null) return;
        items.Add(item);
        Debug.Log($"[Inventory] Added: {item.itemName} (now {items.Count})");
    }

    public bool UseFirstConsumable(PlayerHealth health)
    {
        if (health == null) return false;

        for (int i = 0; i < items.Count; i++)
        {
            ItemData it = items[i];
            if (it != null && it.type == ItemType.Consumable && it.healAmount > 0)
            {
                health.Heal(it.healAmount);
                items.RemoveAt(i);
                Debug.Log($"[Inventory] Used: {it.itemName} (heal {it.healAmount})");
                return true;
            }
        }
        return false;
    }

    public bool HasKey(string id)
    {
        if (string.IsNullOrEmpty(id)) return false;

        for (int i = 0; i < items.Count; i++)
        {
            var it = items[i];
            if (it != null && it.type == ItemType.Key && it.keyId == id)
                return true;
        }
        return false;
    }

}
