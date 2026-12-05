using UnityEngine;

public class BossIntroState : IState
{
    private readonly BossController boss;
    private readonly StateMachine<IState> stateMachine;
    private BossAttackState attackState;
    public bool CanTakeDamage => false;

    public BossIntroState(BossController boss, StateMachine<IState> stateMachine)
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
        Debug.Log("BossIntroState: Inizio boss fight");
    }

    public void Update()
    {
        
    }

    public void Exit()
    {
        
    }
}
