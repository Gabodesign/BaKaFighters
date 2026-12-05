using UnityEngine;

public class BossWaitingState : IState
{
    private readonly BossController boss;
    private readonly StateMachine<IState> stateMachine;
    private BossIntroState introState;
    public bool CanTakeDamage => false;

    public BossWaitingState(BossController boss, StateMachine<IState> stateMachine)
    {
        this.boss = boss;
        this.stateMachine = stateMachine;
    }

    public void SetTransitions(BossIntroState introState)
    {
        this.introState = introState;
    }

    public void Enter()
    {
        Debug.Log("BossWaitingState: Enter");
        boss.SetHitbox(bodyActive: false, coreActive: false);
        boss.PlayAnimation(boss.Data.idleAnimation, true);
    }


    public void Update()
    {
        
    }

    public void Exit()
    {
        
    }
    public void StartFight()
    {
        if (introState != null)
            stateMachine.ChangeState(introState);
    }
}
