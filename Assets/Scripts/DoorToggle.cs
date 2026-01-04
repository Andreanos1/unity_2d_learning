using UnityEngine;

public class DoorToggle : MonoBehaviour, IInteractable
{
    [Header("Visuals")]
    [SerializeField] private GameObject closedVisual;
    [SerializeField] private GameObject openVisual;

    [Header("Collision")]
    [SerializeField] private Collider2D blockerCollider;

    [Header("State")]
    [SerializeField] private bool isOpen = false;

    [Header("Lock")]
    [SerializeField] private bool isLocked = false;
    [SerializeField] private string requiredKeyId;


    [Header("Prompts")]
    [SerializeField] private string closedPrompt = "Press E to open";
    [SerializeField] private string openPrompt = "Press E to close";
    [SerializeField] private string lockedPrompt = "Locked";

    public string Prompt
    {
        get
        {
            if (!isOpen && isLocked) return lockedPrompt;
            return isOpen ? openPrompt : closedPrompt;
        }
    }

    void Awake() => ApplyState();

    public void Interact(GameObject interactor)
    {
        // если дверь закрыта и заперта — проверяем ключ
        if (!isOpen && isLocked)
        {
            var inv = interactor.GetComponent<PlayerInventory>();
            if (inv == null)
            {
                Debug.LogWarning("[DoorToggle] Interactor has no inventory.");
                return;
            }

            bool hasKey = inv.HasKey(requiredKeyId);
            if (!hasKey)
            {
                Debug.Log("[DoorToggle] Door is locked. Key required: " + requiredKeyId);
                return;
            }

            isLocked = false;
        }

        // обычное открытие/закрытие
        isOpen = !isOpen;
        ApplyState();
    }

    private void ApplyState()
    {
        if (closedVisual != null) closedVisual.SetActive(!isOpen);
        if (openVisual != null) openVisual.SetActive(isOpen);
        if (blockerCollider != null) blockerCollider.enabled = !isOpen;
    }
}
