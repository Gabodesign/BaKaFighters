using System.Collections;
using UnityEngine;

public class BossFaintState : IState
{
    private readonly BossController boss;
    private readonly StateMachine<IState> stateMachine;
    private BossAttackState attackState;
    private BossTransitionState transitionState;
    private BossDeadState deadState;
    private Coroutine debrisRoutine;
    private float startStun;
    private float elapsedTime;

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
        elapsedTime = 0f;
        startStun = boss.CurrentStunMax;
        boss.SetHitbox(bodyActive: false, coreActive: true);
        boss.BossUI.SetStunned(true);
        boss.StartFaintAnimation();

        BossPhase stats = boss.CurrentPhaseStats;
        if (stats.debrisPrefabs != null && stats.debrisPrefabs.Length > 0 && stats.debrisForWave > 0)
            debrisRoutine = boss.StartCoroutine(DebrisLoop());
    }

    public void Update()
    {
        if(boss.IsDead && deadState != null)
        {
            stateMachine.ChangeState(deadState);
            return;
        }

        if(boss.EnterPhaseTwo && transitionState != null)
        {
            stateMachine.ChangeState(transitionState);
            return;
        }

        elapsedTime += Time.deltaTime;
        float stunDuration = Mathf.Max(0.01f, boss.Data.faintDuration);

        

        boss.SetStunValue(Mathf.Lerp(startStun, 0f, elapsedTime / stunDuration), instant: true);
        if (elapsedTime >= stunDuration && attackState != null)
        {
            boss.IncreaseStunMaxForNextFaint();
            stateMachine.ChangeState(attackState);
        }
    }

    public void Exit()
    {
       boss.BossUI.SetStunned(false);
        StopRoutines();
    }

    private void StopRoutines()
    {
        if (debrisRoutine != null)
        {
            boss.StopCoroutine(debrisRoutine);
            debrisRoutine = null;
        }
    }

    private IEnumerator DebrisLoop()
    {
        while (true)
        {
            BossPhase stats = boss.CurrentPhaseStats;
            yield return new WaitForSeconds(stats.debrisInterval);
            boss.DropDebris(stats);
        }
    }
}
