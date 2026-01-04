using System.Collections;
using UnityEngine;

public class DamageFlash : MonoBehaviour
{
    [SerializeField] private MonoBehaviour healthSource; // PlayerHealth или EnemyHealth
    [SerializeField] private SpriteRenderer[] renderers;

    [Header("Flash")]
    [SerializeField] private int flashes = 3;
    [SerializeField] private float interval = 0.07f;

    private IHealthEvents health;
    private Coroutine routine;

    void Awake()
    {
        if (healthSource == null)
            healthSource = GetComponentInParent<MonoBehaviour>();

        health = healthSource as IHealthEvents;

        if (renderers == null || renderers.Length == 0)
            renderers = GetComponentsInChildren<SpriteRenderer>(true);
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
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        for (int i = 0; i < flashes; i++)
        {
            SetRenderersEnabled(false);
            yield return new WaitForSeconds(interval);
            SetRenderersEnabled(true);
            yield return new WaitForSeconds(interval);
        }
    }

    void SetRenderersEnabled(bool value)
    {
        foreach (var r in renderers)
            if (r != null) r.enabled = value;
    }
}
