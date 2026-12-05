using UnityEngine;

public class StateMachine<TState> where TState : IState
{
    private TState currentState;

    public void ChangeState(TState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState?.Enter();
    }

    public void Update()
    {
        currentState?.Update();
    }

    public TState GetCurrentState()
    {
        return currentState;
    }
}
