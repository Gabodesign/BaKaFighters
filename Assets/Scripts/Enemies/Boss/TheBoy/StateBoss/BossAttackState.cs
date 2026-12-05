using UnityEngine;

public class BossAttackState : IState
{
    private readonly BossController boss;
    private readonly StateMachine<IState> stateMachine;
    private BossFaintState faintState;
    public bool CanTakeDamage => true;

    public BossAttackState(BossController boss, StateMachine<IState> stateMachine)
    {
        this.boss = boss;
        this.stateMachine = stateMachine;
    }

    public void SetTransitions(BossFaintState faintState)
    {
        this.faintState = faintState;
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
