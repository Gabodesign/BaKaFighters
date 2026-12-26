using UnityEngine;

public class BossTrigger : MonoBehaviour
{
    [Header("riferimenti al boss e alla UI")]
    [SerializeField] private BossController boss;
    [SerializeField] private BossUI bossUI;

    private bool warned;
    private bool triggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;

        if (!warned && other.CompareTag("Player"))
        {
            warned = true;
            if (AudioManager.instance != null)
                AudioManager.instance.PlayLoop(AudioManager.instance.attention);
            if(bossUI != null) bossUI.StartWarning();
            if (boss != null) boss.StartWaitingBoss();
        }

        if(other.CompareTag("StopLevel"))
        {
            triggered = true;
            if(LevelScroller.Instance != null) LevelScroller.Instance.SetScrolling(false);
            if(bossUI != null) bossUI.StopWarning();
            if (AudioManager.instance != null) AudioManager.instance.StopLoop();
            if (boss != null) boss.StartBossFight();
        }
    }
}
