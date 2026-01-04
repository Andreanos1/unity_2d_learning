using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimatorTopDown : MonoBehaviour
{
    private PlayerStateMachine sm;
    public InputActionReference moveAction;

    [SerializeField] private Animator animator;

    // чтобы idle “смотрел” в последнюю сторону движения
    private Vector2 lastDir = Vector2.down;

    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    private static readonly int DirectionHash = Animator.StringToHash("Direction");

    void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
        sm = GetComponentInParent<PlayerStateMachine>();
    }

    void OnEnable() => moveAction.action.Enable();
    void OnDisable() => moveAction.action.Disable();

    void Update()
    {
        if (sm != null && sm.IsDead)
        {
            animator.SetBool("IsMoving", false);
            return;
        }
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        bool isMoving = input.sqrMagnitude > 0.01f;

        if (isMoving)
            lastDir = input.normalized;

        animator.SetBool(IsMovingHash, isMoving);
        animator.SetInteger(DirectionHash, DirectionFromVector(lastDir));
    }

    // 0=S, 1=W(Up/N), 2=E, 3=A(West/Left) — как в ассет-скрипте
    private int DirectionFromVector(Vector2 dir)
    {
        // выбираем доминирующую ось, чтобы не прыгало по диагонали
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
            return dir.x > 0 ? 2 : 3;  // E : W
        else
            return dir.y > 0 ? 1 : 0;  // N : S
    }
}
