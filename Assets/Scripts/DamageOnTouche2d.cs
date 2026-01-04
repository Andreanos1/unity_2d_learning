using UnityEngine;

public class DamageOnTouch2D : MonoBehaviour
{
    public int damage = 10;

    [Tooltip("Если включено — будет наносить урон, пока игрок стоит внутри триггера (по кулдауну игрока).")]
    public bool damageWhileStay = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (damageWhileStay)
            TryDamage(other);
    }

    private void TryDamage(Collider2D other)
    {
        // можно по тегу
        if (!other.transform.root.CompareTag("Player")) return;
        var hp = other.GetComponentInParent<PlayerHealth>();
        if (hp == null) return;

        hp.TakeDamage(damage);
    }
}
