using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable, IHealthEvents
{
    public int maxHealth = 30;
    public int currentHealth;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    public event Action<int, GameObject> Damaged;
    public event Action<int> Healed;
    public event Action Died;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount, GameObject instigator)
    {
        if (currentHealth <= 0) return;

        currentHealth -= amount;
        Damaged?.Invoke(amount, instigator);

        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        Died?.Invoke();
        // твоя логика смерти/гробика остаётся
    }
}
