using UnityEngine;

public class PickupItem : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData item;

    public string Prompt => item != null ? $"Press E to pick up: {item.itemName}" : "Press E to pick up";

    public void Interact(GameObject interactor)
    {
        if (item == null)
        {
            Debug.LogWarning("[PickupItem] ItemData is not assigned.");
            return;
        }

        var inv = interactor.GetComponent<PlayerInventory>();
        if (inv == null)
        {
            Debug.LogWarning("[PickupItem] Interactor has no PlayerInventory.");
            return;
        }

        inv.Add(item);
        Destroy(gameObject);
    }
}
