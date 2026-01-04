using UnityEngine;

public class DeathVisual : MonoBehaviour
{
    [SerializeField] private GameObject aliveVisual;
    [SerializeField] private GameObject deadVisual;

    private IHealthEvents health;

    void Awake()
    {
        health = GetComponentInParent<IHealthEvents>();

        if (deadVisual != null)
            deadVisual.SetActive(false);
        Debug.Log($"[DeathVisual] on {name}, found health={(health==null ? "NULL" : health.GetType().Name)}", this);

    }

    void OnEnable()
    {
        if (health != null)
            health.Died += OnDeath;
        Debug.Log($"[DeathVisual] subscribed on {name}", this);

    }

    void OnDisable()
    {
        if (health != null)
            health.Died -= OnDeath;
    }

    void OnDeath()
    {
        if (aliveVisual != null) aliveVisual.SetActive(false);
        if (deadVisual != null) deadVisual.SetActive(true);
        if (health == null) Debug.LogWarning("DeathVisual: no IHealthEvents found", this);

    }
}
