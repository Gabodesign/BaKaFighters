using UnityEngine;

public class BossTransitionState : IState
{
    private readonly BossController boss;
    private readonly StateMachine<IState> stateMachine;
    private BossAttackState attackState;
    public bool CanTakeDamage => false;

    public BossTransitionState(BossController boss, StateMachine<IState> stateMachine)
    {
        this.boss = boss;
        this.stateMachine = stateMachine;
    }
    public void SetTransitions(BossAttackState attackState)
    {
        this.attackState = attackState;
    }
    public void Enter()
    {
        
    }

    public void Update()
    {
        
    }

    public void Exit()
    {
        
    }
}
