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
                AudioManager.instance.PlaySFX(AudioManager.instance.warning);
            if(bossUI != null) bossUI.StartWarning();
            //funzionamento dello Start bossfight, fino a quando con trigger con StopLevel.
        }

        if(other.CompareTag("StopLevel"))
        {
            triggered = true;
            if(LevelScroller.Instance != null) LevelScroller.Instance.SetScrolling(false);
            if(bossUI != null) bossUI.StopWarning();
            if(boss != null) boss.StartFight();

        }
    }
}
