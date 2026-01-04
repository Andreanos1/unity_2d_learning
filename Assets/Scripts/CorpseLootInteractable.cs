using UnityEngine;

public class CorpseLootInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private EnemyLoot enemyLoot;
    [SerializeField] private string promptLoot = "Press E to loot";
    [SerializeField] private string promptEmpty = "Empty";

    private Collider2D col;

    public string Prompt => (enemyLoot != null && !enemyLoot.IsEmpty) ? promptLoot : promptEmpty;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        if (enemyLoot == null)
            enemyLoot = GetComponentInParent<EnemyLoot>();
    }

    public void Interact(GameObject interactor)
    {
        if (enemyLoot == null) return;

        var inv = interactor.GetComponent<PlayerInventory>();
        if (inv == null) return;

        bool looted = enemyLoot.TryLootAll(inv);

        if (looted)
        {
            // делаем гробик не интерактивным
            if (col != null) col.enabled = false;
            // можно ещё визуально подсказать: сменить спрайт/текст — позже
        }
    }
}
