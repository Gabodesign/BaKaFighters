using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossUI : MonoBehaviour
{
    [Header("Dati UI")]
    [SerializeField] private TMP_Text bossName;
    [SerializeField] private Slider healthBar;
    [SerializeField] private Slider stunBar;
    [SerializeField] private GameObject barsPanel;
    [SerializeField] private GameObject panel;

    [Header("Stunned")]
    [SerializeField] private GameObject stunnedPanel;
    [SerializeField] private float stunnedDuration = 1.5f;

    [Header("Avviso")]
    [SerializeField] private GameObject attentionPanel;
    [SerializeField] private float blinkInterval = 0.25f;

    private Coroutine warningRoutine;
    private Coroutine stunnedRoutine;

    private GameObject Bars => barsPanel != null ? barsPanel : panel;
    private void Awake()
    {
        SetActive(barsPanel, false);
        SetActive(stunnedPanel, false);
        SetActive(attentionPanel, false);
    }
    //Inizio Scritta di Attenzione, lampeggia finché non viene fermata da StopWarning
    public void StartWarning()
    {
        StopWarning();
        warningRoutine = StartCoroutine(BlinkUntilStopped());
    }
    //Stoppiamo la scritta di Attenzione, se era attiva, e la nascondiamo
    public void StopWarning()
    {
        if (warningRoutine != null)
        {
            StopCoroutine(warningRoutine);
            warningRoutine = null;
        }
        SetActive(attentionPanel, false);
    }
    //ciclo di lampeggio della scritta di Attenzione, finché non viene fermato da StopWarning
    private IEnumerator BlinkUntilStopped()
    {
        bool visible = true;
        while (true)
        {
            SetActive(attentionPanel, visible);
            visible = !visible;
            yield return new WaitForSeconds(blinkInterval);
        }
    }
    public void SetStunned(bool value)
    {
        if (stunnedRoutine != null)
        {
            StopCoroutine(stunnedRoutine);
            stunnedRoutine = null;
        }

        SetActive(stunnedPanel, value);
        if (value && stunnedPanel != null) stunnedRoutine = StartCoroutine(HideStunnedAfterDelay());
    }

    private IEnumerator HideStunnedAfterDelay()
    {
        yield return new WaitForSeconds(stunnedDuration);
        SetActive(stunnedPanel, false);
        stunnedRoutine = null;
    }

    public void Show()
    {
        SetActive(Bars, true);
    }

    public void Hide()
    {
        SetActive(Bars, false);
        SetStunned(false);
    }

    // ---------- Barre ----------

    // instant = true: il valore si imposta subito, senza animazione (all'inizio e mentre la barra si svuota)
    public void SetHealth(float current, float max, bool instant = false)
    {
        SetSlider(healthBar, current, max, instant);
    }

    public void SetStun(float current, float max, bool instant = false)
    {
        SetSlider(stunBar, current, max, instant);
    }

    private void SetSlider(Slider slider, float current, float max, bool instant)
    {
        if (slider == null) return;

        slider.DOKill();
        slider.maxValue = max;

        if (instant)
        {
            slider.value = current;
            return;
        }
        slider.DOValue(current, 0.2f).SetEase(Ease.OutQuad).SetUpdate(true);
    }


    /// <summary>
    /// il nome lo prendiamo dal BossData tramite BossController
    /// </summary>
    public void SetName(string name)
    {
        if (bossName != null) bossName.text = name;
    }

    private static void SetActive(GameObject go, bool value)
    {
        if (go != null) go.SetActive(value);
    }
}
