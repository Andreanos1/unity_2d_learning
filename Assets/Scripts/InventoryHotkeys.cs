using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryHotkeys : MonoBehaviour
{
    private PlayerInventory inv;
    private PlayerHealth health;

    void Awake()
    {
        inv = GetComponent<PlayerInventory>();
        health = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            inv.UseFirstConsumable(health);
        }
    }
}
