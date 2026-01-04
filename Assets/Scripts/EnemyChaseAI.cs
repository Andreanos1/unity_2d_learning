using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyChaseAI : MonoBehaviour
{
    [Header("Target")]
    public Transform target;                 // можно оставить пустым, найдёт Player по тегу

    [Header("Ranges")]
    public float aggroRange = 6f;
    public float stopDistance = 1.1f;

    [Header("Movement")]
    public float moveSpeed = 2.5f;

    private Rigidbody2D rb;
    private IHealthEvents health;            // чтобы выключаться при смерти
    private Vector2 moveDir;
    private bool hasTarget;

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
        if (health != null && health.CurrentHealth <= 0)
        {
            hasTarget = false;
            moveDir = Vector2.zero;
            return;
        }

        if (target == null)
        {
            hasTarget = false;
            moveDir = Vector2.zero;
            return;
        }

        Vector2 toTarget = (Vector2)target.position - rb.position;
        float dist = toTarget.magnitude;

        hasTarget = dist <= aggroRange;

        if (!hasTarget || dist <= stopDistance)
        {
            moveDir = Vector2.zero;
            return;
        }

        moveDir = toTarget.normalized;
    }

    void FixedUpdate()
    {
        if (moveDir == Vector2.zero) return;

        // движение через MovePosition — предсказуемо и дружит со стенами
        Vector2 newPos = rb.position + moveDir * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(newPos);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, aggroRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}
