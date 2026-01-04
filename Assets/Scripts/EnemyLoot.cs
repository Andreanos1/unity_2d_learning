using System.Collections.Generic;
using UnityEngine;

public class EnemyLoot : MonoBehaviour
{
    [Header("Base Loot")]
    public LootTable lootTable;

    [Header("Overrides")]
    [Tooltip("Уникальные предметы, которые добавятся сверху базового лута.")]
    public List<ItemData> extraItems = new();

    [Tooltip("Если true — игнорируем lootTable и используем только extraItems.")]
    public bool replaceBaseLoot = false;

    private IHealthEvents health;
    private bool generated;

    // итоговый лут после смерти
    public readonly List<ItemData> Loot = new();

    void Awake()
    {
        health = GetComponent<IHealthEvents>();
    }

    void OnEnable()
    {
        if (health != null)
            health.Died += OnDied;
    }

    void OnDisable()
    {
        if (health != null)
            health.Died -= OnDied;
    }

    void OnDied()
    {
        if (generated) return;
        generated = true;

        Loot.Clear();

        if (!replaceBaseLoot && lootTable != null)
            Loot.AddRange(lootTable.Roll());

        foreach (var it in extraItems)
            if (it != null) Loot.Add(it);
    }

    public bool TryLootAll(PlayerInventory inv)
    {
        if (inv == null) return false;
        if (!generated) return false;        // нельзя лутать до смерти
        if (Loot.Count == 0) return false;

        for (int i = 0; i < Loot.Count; i++)
            inv.Add(Loot[i]);

        Loot.Clear();
        return true;
    }

    public bool IsEmpty => generated && Loot.Count == 0;
}
