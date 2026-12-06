using UnityEngine;

public class BossFaintState : IState
{
    private readonly BossController boss;
    private readonly StateMachine<IState> stateMachine;
    private BossAttackState attackState;
    private BossTransitionState transitionState;
    private BossDeadState deadState;
    public bool CanTakeDamage => false;

    public BossFaintState(BossController boss, StateMachine<IState> stateMachine)
    {
        this.boss = boss;
        this.stateMachine = stateMachine;
    }
    public void SetTransitions(BossAttackState attackState, BossTransitionState transitionState, BossDeadState deadState)
    {
        this.attackState = attackState;
        this.transitionState = transitionState;
        this.deadState = deadState;
    }
    public void Enter()
    {
       Debug.Log("BossFaintState: Enter");
    }

    public void Update()
    {
       
    }

    public void Exit()
    {
       
    }
}
