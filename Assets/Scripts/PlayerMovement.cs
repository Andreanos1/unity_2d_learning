using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private PlayerStateMachine sm;

    private Vector2 currentVelocity;

    public PlayerStats stats;

    public InputActionReference moveAction;

    private Rigidbody2D rb;
    private Vector2 movement;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sm = GetComponent<PlayerStateMachine>();

    }

    void OnEnable()
    {
        moveAction.action.Enable();
    }

    void OnDisable()
    {
        moveAction.action.Disable();
    }


    void Update()
    {
        if (sm != null && sm.IsDead)
        {
            currentVelocity = Vector2.zero;
            return;
        }
        else 
        {
            //movement = moveAction.action.ReadValue<Vector2>();
            //movement = movement.normalized;

            Vector2 input = moveAction.action.ReadValue<Vector2>().normalized;

            Vector2 targetVelocity = input * stats.moveSpeed;

            currentVelocity = Vector2.Lerp(
                currentVelocity,
                targetVelocity,
                stats.acceleration * Time.deltaTime);
            if (currentVelocity.sqrMagnitude > 0.01f)
            {
                sm.SetState(PlayerState.Move);
            }
            else
            {
                sm.SetState(PlayerState.Idle);
            }
        }
    

    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + currentVelocity * Time.fixedDeltaTime);
    }
}
