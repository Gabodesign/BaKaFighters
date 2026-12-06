using UnityEngine;

public class BossIntroState : IState
{
    private readonly BossController boss;
    private readonly StateMachine<IState> stateMachine;
    private BossAttackState attackState;
    private float elapsedTime;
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
        elapsedTime = 0f;
        boss.SetHitbox(bodyActive: false, coreActive: false);
        if(boss.BossUI != null)
        {
            boss.BossUI.Show();
            boss.BossUI.SetHealth(boss.Health, boss.Data.maxHealth, instant: true);
            boss.BossUI.SetStun(boss.Stun, boss.CurrentStunMax, true);
        }
    }

    public void Update()
    {
        elapsedTime += Time.deltaTime;
        if (elapsedTime >= boss.Data.introDuration && attackState != null)
            stateMachine.ChangeState(attackState);
    }

    public void Exit()
    {
        
    }
}
