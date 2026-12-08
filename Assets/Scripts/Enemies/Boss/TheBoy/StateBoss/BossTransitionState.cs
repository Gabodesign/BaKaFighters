using UnityEngine;

public class BossTransitionState : IState
{
    private readonly BossController boss;
    private readonly StateMachine<IState> stateMachine;
    private BossAttackState attackState;
    private float elapsedTime;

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
        elapsedTime = 0f;
        boss.SetHitbox(bodyActive: false, coreActive: false);
        //metodo che passa dalla prima fase alla seconda, resettando la vita e lo stordimento del boss
        boss.EnterPhaseTwoReset();
        boss.PlayAnimation(boss.Data.idleAnimation, true);
    }

    public void Update()
    {
        elapsedTime += Time.deltaTime;
        if (elapsedTime >= boss.Data.transitionDuration && attackState != null)
            stateMachine.ChangeState(attackState);

    }

    public void Exit()
    {
        
    }
}
