using System.Collections;
using UnityEngine;

public class BossDeadState : IState
{
    private readonly BossController boss;
    private readonly StateMachine<IState> stateMachine;
    private Coroutine victoryRoutine;
    public BossDeadState(BossController boss)
    {
        this.boss = boss;
    }

    public void Enter()
    {
        boss.SetHitbox(bodyActive: false, coreActive: false);
        boss.DestroySpawnedEnemies();
        boss.BossUI.Hide();
        // L'animazione di morte, gli effetti e i suoni arriveranno nei prossimi passi
        victoryRoutine = boss.StartCoroutine(VictorySequence());
    }

    public void Update(){}

    public void Exit()
    {
        if (victoryRoutine != null)
        {
            boss.StopCoroutine(victoryRoutine);
            victoryRoutine = null;
        }
    }
    private IEnumerator VictorySequence()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.AddPoint(boss.Data.scoreValue);

        yield return new WaitForSeconds(boss.Data.victoryDelay);
        if (GameManager.Instance != null)
            GameManager.Instance.CompleteLevel(true);
    }
}
