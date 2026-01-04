using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    public PlayerState State { get; private set; } = PlayerState.Idle;

    public bool IsDead => State == PlayerState.Dead;

    public void SetState(PlayerState newState)
    {
        if (State == newState) return;

        State = newState;
        Debug.Log("State: " + State);
    }

    public void Die()
    {
        SetState(PlayerState.Dead);
    }
}
