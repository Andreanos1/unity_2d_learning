using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;


public class PlayerInteraction : MonoBehaviour
{
    public GameObject hintRoot;         // объект, который включаем/выключаем
    public TMP_Text hintText;           // куда пишем текст


    public InputActionReference interactAction;

    private IInteractable current;

    void OnEnable()
    {
        if (interactAction == null)
        {
            Debug.LogError("[PlayerInteraction] Interact Action is not assigned in Inspector!");
            return;
        }

        interactAction.action.Enable();
        interactAction.action.performed += OnInteractPerformed;
    }

    void OnDisable()
    {
        if (interactAction != null)
        {
            interactAction.action.performed -= OnInteractPerformed;
            interactAction.action.Disable();
        }
    }

    void OnInteractPerformed(InputAction.CallbackContext ctx)
    {
        Debug.Log("[PlayerInteraction] Interact pressed. Current = " +
                  (current == null ? "null" : current.ToString()));

        current?.Interact(transform.root.gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var found = other.GetComponentInParent<IInteractable>();
        Debug.Log("[PlayerInteraction] Trigger ENTER with: " + other.name +
                  " | found interactable: " + (found != null));

        if (found != null)
            current = found;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        var found = other.GetComponentInParent<IInteractable>();
        Debug.Log("[PlayerInteraction] Trigger EXIT with: " + other.name +
                  " | found interactable: " + (found != null));

        if (found != null && found == current)
            current = null;
    }

    void Update()
    {
        bool hasTarget = current != null;

        if (hintRoot != null)
            hintRoot.SetActive(hasTarget);

        if (hintText != null)
            hintText.text = hasTarget ? current.Prompt : "";
    }


}
