using System.Collections;
using TMPro;
using UnityEngine;

public class LevelCountdown : MonoBehaviour
{
    public static LevelCountdown Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private TMP_Text countdownText;

    [Header("Tempi (in secondi reali)")]
    [SerializeField] private float startDelay = 0.6f;     // attesa prima del "3", per far finire il fade-in
    [SerializeField] private int countFrom = 3;
    [SerializeField] private float stepDuration = 1f;      // durata di ogni numero
    [SerializeField] private float goDuration = 0.7f;      // durata della scritta finale
    [SerializeField] private string goText = "GO!";

    [Header("Effetto")]
    [SerializeField] private float popScale = 1.6f;        // il numero parte grande e si rimpicciolisce

    [Header("UI da nascondere durante il countdown")]
    [Tooltip("Oggetti UI (HUD, barre, punteggio, timer...) da nascondere finché dura il conteggio. " +
             "NON metterci il testo del countdown né il canvas del fade.")]
    [SerializeField] private GameObject[] hideDuringCountdown;
    [SerializeField] private float revealDuration = 0.4f;  // dissolvenza con cui la UI ricompare dopo il GO

    private readonly System.Collections.Generic.List<CanvasGroup> hiddenGroups = new System.Collections.Generic.List<CanvasGroup>();

    /// <summary>True finché il conteggio è in corso.</summary>
    public bool IsRunning { get; private set; }

    private void Awake()
    {
        Instance = this;

        // Si ferma tutto subito, prima che qualunque Start() faccia partire il livello
        IsRunning = true;
        Time.timeScale = 0f;
        if (countdownText != null) countdownText.gameObject.SetActive(false);

        HideUI();
    }

    // Nasconde la UI con un CanvasGroup (alpha 0): gli oggetti restano attivi, quindi i loro script continuano a funzionare
    private void HideUI()
    {
        if (hideDuringCountdown == null) return;

        foreach (GameObject target in hideDuringCountdown)
        {
            if (target == null) continue;

            CanvasGroup group = target.GetComponent<CanvasGroup>();
            if (group == null) group = target.AddComponent<CanvasGroup>();

            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
            hiddenGroups.Add(group);
        }
    }

    // Fa ricomparire la UI in dissolvenza (tempo reale)
    private IEnumerator RevealUI()
    {
        float time = 0f;
        while (time < revealDuration)
        {
            time += Time.unscaledDeltaTime;
            float alpha = Mathf.Clamp01(time / revealDuration);
            foreach (CanvasGroup group in hiddenGroups)
                if (group != null) group.alpha = alpha;
            yield return null;
        }

        foreach (CanvasGroup group in hiddenGroups)
        {
            if (group == null) continue;
            group.alpha = 1f;
            group.interactable = true;
            group.blocksRaycasts = true;
        }
        hiddenGroups.Clear();
    }

    private void Start()
    {
        // I comandi di gioco restano spenti durante il conteggio (così non si spara né si mette in pausa)
        if (InputManager.Instance != null)
            InputManager.Instance.EnableUI();

        StartCoroutine(CountdownRoutine());
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;

        // Se la scena cambia durante il conteggio non lasciamo il gioco bloccato
        if (IsRunning) Time.timeScale = 1f;
    }

    private IEnumerator CountdownRoutine()
    {
        // Si usa il tempo reale: con timeScale a 0 WaitForSeconds non andrebbe mai avanti
        yield return new WaitForSecondsRealtime(startDelay);

        if (countdownText != null) countdownText.gameObject.SetActive(true);

        for (int n = countFrom; n >= 1; n--)
        {
            PlaySound(AudioManager.instance != null ? AudioManager.instance.tickClip : null);
            yield return ShowStep(n.ToString(), stepDuration);
        }

        // Al "GO!" parte la musica del livello e ricompare la UI
        PlaySound(AudioManager.instance != null ? AudioManager.instance.goClip : null);
        if (AudioManager.instance != null) AudioManager.instance.PlayLevelMusic();
        StartCoroutine(RevealUI());
        yield return ShowStep(goText, goDuration);

        if (countdownText != null) countdownText.gameObject.SetActive(false);

        // Si parte: il tempo scorre e tornano i comandi di gioco
        IsRunning = false;
        Time.timeScale = 1f;
        if (InputManager.Instance != null)
            InputManager.Instance.EnableGameplay();
    }

    // Mostra un testo: all'inizio è ingrandito e trasparente, poi si rimpicciolisce fino alla misura normale
    private IEnumerator ShowStep(string text, float duration)
    {
        if (countdownText == null)
        {
            yield return new WaitForSecondsRealtime(duration);
            yield break;
        }

        countdownText.text = text;
        RectTransform rect = countdownText.rectTransform;
        float popTime = Mathf.Min(0.25f, duration);

        float time = 0f;
        while (time < duration)
        {
            time += Time.unscaledDeltaTime;

            float pop = Mathf.Clamp01(time / popTime);                       // 0 -> 1 nella fase di "pop"
            rect.localScale = Vector3.one * Mathf.Lerp(popScale, 1f, pop);
            countdownText.alpha = pop;                                     // compare in dissolvenza
            yield return null;
        }

        rect.localScale = Vector3.one;
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && AudioManager.instance != null)
            AudioManager.instance.PlaySFX(clip);
    }
}
