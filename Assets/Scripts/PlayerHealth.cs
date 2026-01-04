using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IHealthEvents, IDamageable
{
    public PlayerStats stats;

    [Header("I-frames")]
    [SerializeField] private float invulnerableTime = 0.5f;

    private int currentHealth;
    private float invulnUntil;

    private PlayerStateMachine sm;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => stats != null ? stats.maxHealth : 0;

    public bool IsDead => currentHealth <= 0;

    public event Action<int, GameObject> Damaged; // amount, instigator
    public event Action<int> Healed;              // amount
    public event Action Died;

    void Awake()
    {
        sm = GetComponent<PlayerStateMachine>();
        currentHealth = MaxHealth;
    }

    // ✅ Унифицированный вход для всего урона (пули, мили, hazard)
    public void TakeDamage(int amount, GameObject instigator = null)
    {
        ApplyDamage(amount, instigator);
    }

    // ✅ Реализация IDamageable (проекты/враги зовут именно это)
    void IDamageable.TakeDamage(int amount, GameObject instigator)
    {
        ApplyDamage(amount, instigator);
    }

    private void ApplyDamage(int amount, GameObject instigator)
    {
        if (IsDead) return;
        if (amount <= 0) return;

        // i-frames
        if (Time.time < invulnUntil) return;
        invulnUntil = Time.time + invulnerableTime;

        currentHealth -= amount;
        Debug.Log($"[PlayerHealth] Took {amount}. HP: {currentHealth}/{MaxHealth}");

        Damaged?.Invoke(amount, instigator);

        if (currentHealth <= 0)
            Die();
    }

    public void Heal(int amount)
    {
        if (IsDead) return;
        if (amount <= 0) return;

        int before = currentHealth;
        currentHealth = Mathf.Min(currentHealth + amount, MaxHealth);
        int healed = currentHealth - before;

        if (healed > 0)
        {
            Debug.Log($"[PlayerHealth] Healed {healed}. HP: {currentHealth}/{MaxHealth}");
            Healed?.Invoke(healed);
        }
    }

    private void Die()
    {
        Debug.Log("[PlayerHealth] Player died");
        Died?.Invoke();

        if (sm != null)
            sm.SetState(PlayerState.Dead);
    }
}
