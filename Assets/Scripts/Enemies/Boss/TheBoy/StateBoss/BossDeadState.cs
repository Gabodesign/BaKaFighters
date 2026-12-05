using UnityEngine;

public class BossDeadState : IState
{
    private readonly BossController boss;
    private readonly StateMachine<IState> stateMachine;
    public bool CanTakeDamage => false;

    public BossDeadState(BossController boss)
    {
        this.boss = boss;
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
