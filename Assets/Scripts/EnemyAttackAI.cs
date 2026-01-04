using UnityEngine;

public class EnemyAttackAI : MonoBehaviour
{
    [Header("Attack")]
    public float attackRange = 1.1f;
    public int damage = 5;
    public float cooldown = 0.8f;

    [Header("Target")]
    public Transform target;

    private float nextTime;
    private IHealthEvents selfHealth;

    void Awake()
    {
        selfHealth = GetComponent<IHealthEvents>();

        if (target == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) target = p.transform;
        }
    }

    void Update()
    {
        if (selfHealth != null && selfHealth.CurrentHealth <= 0) return;
        if (target == null) return;

        if (Time.time < nextTime) return;

        float dist = Vector2.Distance(transform.position, target.position);
        if (dist > attackRange) return;

        // Наносим урон игроку
        var playerHealth = target.GetComponent<PlayerHealth>();
        if (playerHealth != null && !playerHealth.IsDead)
        {
            playerHealth.TakeDamage(damage, gameObject);
            nextTime = Time.time + cooldown;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
