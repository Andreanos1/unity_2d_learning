using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    [Header("Input")]
    public InputActionReference attackAction;

    [Header("Shooting")]
    public Transform muzzle;
    public Projectile projectilePrefab;
    public float projectileSpeed = 8f;
    public int damage = 10;
    public float cooldown = 0.2f;

    private float nextShotTime;

    private Camera cam;
    private PlayerStateMachine sm;

    void Awake()
    {
        cam = Camera.main;
        sm = GetComponent<PlayerStateMachine>();
    }

    void OnEnable() => attackAction.action.Enable();
    void OnDisable() => attackAction.action.Disable();

    void Update()
    {
        if (sm != null && sm.IsDead) return;

        if (Time.time < nextShotTime) return;

        if (attackAction.action.WasPerformedThisFrame())
        {
            ShootToMouse();
            nextShotTime = Time.time + cooldown;
        }
    }

    void ShootToMouse()
    {
        if (cam == null) cam = Camera.main;
        if (projectilePrefab == null || muzzle == null) return;

        Vector2 mouseWorld = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        Vector2 origin = muzzle.position;
        Vector2 dir = (mouseWorld - origin).normalized;
        if (dir.sqrMagnitude < 0.0001f) dir = Vector2.right;

        var proj = Instantiate(projectilePrefab, origin, Quaternion.identity);
        proj.Launch(dir, projectileSpeed, damage, gameObject);
    }
}
