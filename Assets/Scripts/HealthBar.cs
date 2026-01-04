using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Если пусто — попробует найти IHealthEvents на родителях (идеально для врага).")]
    [SerializeField] private Component healthSource;

    [SerializeField] private Slider slider;

    private IHealthEvents health;

    void Awake()
    {
        if (slider == null)
            slider = GetComponentInChildren<Slider>(true);

        // 1) Если явно указали источник — используем его
        if (healthSource != null)
            health = healthSource as IHealthEvents;

        // 2) Если не указали — ищем на родителях (world-space бар как child врага)
        if (health == null)
            health = GetComponentInParent<IHealthEvents>();

        if (health == null)
            Debug.LogWarning($"[HealthBar] IHealthEvents not found for {name}. " +
                             "Assign healthSource or place this under an object with PlayerHealth/EnemyHealth.");
        Debug.Log($"[HealthBar] {name} health={(health==null ? "null" : health.GetType().Name)}");

    }

    void OnEnable()
    {
        if (health == null) return;

        health.Damaged += OnDamaged;
        health.Healed += OnHealed;
        health.Died += OnDied;

        Refresh();
    }

    void OnDisable()
    {
        if (health == null) return;

        health.Damaged -= OnDamaged;
        health.Healed -= OnHealed;
        health.Died -= OnDied;
    }

    void OnDamaged(int amount, GameObject instigator) => Refresh();
    void OnHealed(int amount) => Refresh();
    void OnDied()
    {
        gameObject.SetActive(false);
    }


    void Refresh()
    {
        if (slider == null || health == null) return;

        slider.maxValue = health.MaxHealth;
        slider.value = Mathf.Clamp(health.CurrentHealth, 0, health.MaxHealth);
    }
}
