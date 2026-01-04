using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Header("Pulse")]
    [Tooltip("Base scale of the object")]
    public Vector3 baseScale = Vector3.one;

    [Tooltip("How much the object grows/shrinks")]
    public float scaleAmplitude = 0.1f;

    [Tooltip("Speed of pulsing")]
    public float pulseSpeed = 2f;

    [Header("Optional rotation")]
    public float rotationSpeed = 0f;

    void Start()
    {
        // запоминаем начальный scale, если забыли задать вручную
        baseScale = transform.localScale;
    }

    void Update()
    {
        // Пульсация масштаба
        float pulse = Mathf.Sin(Time.time * pulseSpeed);
        float scaleFactor = 1f + pulse * scaleAmplitude;

        transform.localScale = baseScale * scaleFactor;

        // Доп. вращение (по желанию)
        if (rotationSpeed != 0f)
        {
            transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
        }
    }
}
