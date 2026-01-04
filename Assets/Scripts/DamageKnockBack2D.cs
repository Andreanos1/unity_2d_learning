using UnityEngine;

public class DamageKnockback2D : MonoBehaviour
{
    [SerializeField] private MonoBehaviour healthSource;
    [SerializeField] private Rigidbody2D rb;

    [Header("Knockback")]
    [SerializeField] private float force = 4f;
    [SerializeField] private float upwardBias = 0f; // обычно 0 для top-down

    private IHealthEvents health;

    void Awake()
    {
        if (rb == null) rb = GetComponentInParent<Rigidbody2D>();
        if (healthSource == null) healthSource = GetComponentInParent<MonoBehaviour>();

        health = healthSource as IHealthEvents;
    }

    void OnEnable()
    {
        if (health != null)
            health.Damaged += OnDamaged;
    }

    void OnDisable()
    {
        if (health != null)
            health.Damaged -= OnDamaged;
    }

    void OnDamaged(int amount, GameObject instigator)
    {
        if (rb == null) return;
        if (instigator == null) return;

        Vector2 dir = (rb.position - (Vector2)instigator.transform.position).normalized;
        dir.y += upwardBias;

        rb.AddForce(dir.normalized * force, ForceMode2D.Impulse);
    }
}
