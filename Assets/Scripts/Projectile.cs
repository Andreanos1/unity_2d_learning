using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Projectile : MonoBehaviour
{
    public float lifeTime = 2.5f;

    [Tooltip("С какими слоями пуля взаимодействует как с препятствием/целью.")]
    public LayerMask hitMask;

    private Rigidbody2D rb;
    private int damage;
    private GameObject instigator;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 dir, float speed, int damage, GameObject instigator)
    {
        this.damage = damage;
        this.instigator = instigator;

        rb.linearVelocity = dir * speed;
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // игнорим стрелявшего
        if (instigator != null && other.transform.root.gameObject == instigator) return;

        // игнорим всё, что не в hitMask
        if (((1 << other.gameObject.layer) & hitMask.value) == 0)
            return;

        // дамаг по IDamageable
        var dmg = other.GetComponentInParent<IDamageable>();
        if (dmg != null)
        {
            dmg.TakeDamage(damage, instigator);
        }

        Destroy(gameObject);
    }
}
