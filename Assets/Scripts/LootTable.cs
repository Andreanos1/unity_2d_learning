using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Loot/Loot Table")]
public class LootTable : ScriptableObject
{
    [Serializable]
    public class Entry
    {
        public ItemData item;
        [Min(0f)] public float weight = 1f;
        [Range(0f, 1f)] public float chance = 1f;
        [Min(1)] public int minAmount = 1;
        [Min(1)] public int maxAmount = 1;
    }

    public int rolls = 1;
    public List<Entry> entries = new();

    public List<ItemData> Roll()
    {
        var result = new List<ItemData>();

        for (int r = 0; r < rolls; r++)
        {
            var pick = PickWeighted();
            if (pick == null || pick.item == null) continue;
            if (UnityEngine.Random.value > pick.chance) continue;

            int amount = UnityEngine.Random.Range(pick.minAmount, pick.maxAmount + 1);
            for (int i = 0; i < amount; i++)
                result.Add(pick.item);
        }

        return result;
    }

    private Entry PickWeighted()
    {
        float total = 0f;
        foreach (var e in entries)
            if (e != null && e.item != null && e.weight > 0f) total += e.weight;

        if (total <= 0f) return null;

        float roll = UnityEngine.Random.value * total;
        float acc = 0f;

        foreach (var e in entries)
        {
            if (e == null || e.item == null || e.weight <= 0f) continue;
            acc += e.weight;
            if (roll <= acc) return e;
        }
        return null;
    }
}
