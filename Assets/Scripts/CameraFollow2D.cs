using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Smoothing")]
    [Tooltip("Время, за которое камера 'догоняет' цель. Меньше = быстрее.")]
    public float smoothTime = 0.15f;

    [Tooltip("Доп. смещение камеры (например, чуть выше игрока).")]
    public Vector2 offset = Vector2.zero;

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (target == null) return;

        // Желаемая позиция камеры (сохраняем Z камеры)
        Vector3 desired = new Vector3(
            target.position.x + offset.x,
            target.position.y + offset.y,
            transform.position.z
        );

        // Плавно двигаем камеру к desired
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desired,
            ref velocity,
            smoothTime
        );
    }
}
