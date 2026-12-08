using System.Collections;
using UnityEngine;

public class BossAttackState : IState
{
    private readonly BossController boss;
    private readonly StateMachine<IState> stateMachine;
    private BossFaintState faintState;
    private Coroutine attackCoroutine;
    private Coroutine debrisRoutine;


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
        boss.SetHitbox(bodyActive: true, coreActive: true);
        boss.PlayAnimation(boss.Data.idleAnimation, true);
        StopRoutines();
        attackCoroutine = boss.StartCoroutine(AttackLoop());
        // Avvia anche la routine per il lancio dei detriti, se configurata (questo caso solo fase 2)
        BossPhase stats = boss.CurrentPhaseStats;
        if (stats.debrisPrefabs != null && stats.debrisPrefabs.Length > 0 && stats.debrisForWave > 0)
            debrisRoutine = boss.StartCoroutine(DebrisLoop());

    }

    public void Update()
    {
        boss.UpdateMovementAndStunDecay();

        if (boss.IsStunFull && faintState != null)
            stateMachine.ChangeState(faintState);
    }

    public void Exit()
    {
        StopRoutines();
    }

    private void StopRoutines()
    {
        if (attackCoroutine != null)
        {
            boss.StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        if (debrisRoutine != null)
        {
            boss.StopCoroutine(debrisRoutine);
            debrisRoutine = null;
        }
    }

    private IEnumerator AttackLoop()
    {
        while (true)
        {
            BossPhase stats = boss.CurrentPhaseStats;
            yield return new WaitForSeconds(stats.attackInterval);
            
            // preparazione dell'attacco del boss qui
            float prepTime = boss.PlayAnimationTimed(boss.Data.shootPrepAnim);
            if (prepTime > 0f)
                yield return new WaitForSeconds(prepTime);
            //Sparo: esegui l'attacco del boss qui
            boss.StartShootAnimation();

            int volleyCount = Mathf.Max(1, stats.volleysPerAttack);
            for(int i = 0; i < volleyCount; i++)
            {
                boss.FireVolley(stats); // Esegui l'attacco qui
                if(i < volleyCount - 1)
                    yield return new WaitForSeconds(stats.volleyInterval);
            }

            boss.PlayAnimation(boss.Data.idleAnimation, true);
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
