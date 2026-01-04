using UnityEngine;

public class EnemyRangedAttack : MonoBehaviour
{
    [Header("Target")]
    public Transform target;                 // найдёт игрока по тегу, если пусто

    [Header("Ranges")]
    public float aggroRange = 7f;
    public float shootRange = 6f;
    public float stopDistance = 3f;          // если враг-стрелок, пусть не подходит вплотную

    [Header("Shooting")]
    public Transform muzzle;
    public Projectile projectilePrefab;
    public float projectileSpeed = 6f;
    public int damage = 5;
    public float cooldown = 1.2f;

    [Header("Line of sight (optional)")]
    public bool requireLineOfSight = false;
    public LayerMask losMask;                // какие слои считаем "стенами" для видимости

    private float nextShotTime;
    private Rigidbody2D rb;
    private IHealthEvents health;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<IHealthEvents>();

        if (target == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) target = p.transform;
        }
    }

    void Update()
    {
        if (health != null && health.CurrentHealth <= 0) return;
        if (target == null || projectilePrefab == null || muzzle == null) return;

        float dist = Vector2.Distance(transform.position, target.position);
        if (dist > aggroRange) return;
        if (dist > shootRange) return;

        if (requireLineOfSight && !HasLineOfSight())
            return;

        if (Time.time < nextShotTime) return;

        Shoot();
        nextShotTime = Time.time + cooldown;
    }

    bool HasLineOfSight()
    {
        Vector2 origin = muzzle.position;
        Vector2 dir = ((Vector2)target.position - origin).normalized;
        float dist = Vector2.Distance(origin, target.position);

        RaycastHit2D hit = Physics2D.Raycast(origin, dir, dist, losMask);
        return hit.collider == null; // если луч не упёрся в стену — видим цель
    }

    void Shoot()
    {
        Vector2 origin = muzzle.position;
        Vector2 dir = ((Vector2)target.position - origin).normalized;
        if (dir.sqrMagnitude < 0.0001f) dir = Vector2.right;

        var proj = Instantiate(projectilePrefab, origin, Quaternion.identity);
        proj.Launch(dir, projectileSpeed, damage, gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, aggroRange);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, shootRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}
