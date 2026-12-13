using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class VictoryUI : MonoBehaviour
{
    public static VictoryUI Instance { get; private set; }

    [Header("Pannello")]
    [Tooltip("Il pannello intero (es. PanelCompletedLevel): parte spento e si accende a fine livello")]
    [SerializeField] private GameObject panel;

    [Header("Statistiche")]
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text killsText;
    [SerializeField] private TMP_Text deathsText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text totalText;
    [SerializeField] private TMP_Text highScoreText;
    [Tooltip("La scritta NEW RECORD: compare solo se hai battuto il record")]
    [SerializeField] private GameObject newRecordObject;

    [Header("Bonus (facoltativi)")]
    [SerializeField] private TMP_Text livesBonusText;
    [SerializeField] private TMP_Text killsBonusText;
    [SerializeField] private TMP_Text timeBonusText;
    [SerializeField] private TMP_Text bossBonusText;

    [Header("Voto (si accende solo quello ottenuto)")]
    [SerializeField] private GameObject rankD;
    [SerializeField] private GameObject rankC;
    [SerializeField] private GameObject rankB;
    [SerializeField] private GameObject rankA;
    [SerializeField] private GameObject rankS;
    [SerializeField] private GameObject rankSPlus;

    [Header("Pulsanti")]
    [SerializeField] private Button retryButton;
    [SerializeField] private Button continueButton;

    private GameObject lastSelected;

    private void Awake()
    {
        Instance = this;
        if (panel != null) panel.SetActive(false);

        if (retryButton != null)
        {
            retryButton.onClick.RemoveAllListeners();
            retryButton.onClick.AddListener(OnRetry);
        }
        if (continueButton != null)
        {
            continueButton.onClick.RemoveAllListeners();
            continueButton.onClick.AddListener(OnContinue);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    /// <summary>Mostra la schermata con il risultato del livello.</summary>
    public void Show(LevelResult result)
    {
        Time.timeScale = 0f;
        if (InputManager.Instance != null) InputManager.Instance.EnableUI();

        SetText(timeText, FormatTime(result.time));
        SetText(killsText, result.kills.ToString());
        SetText(deathsText, result.deaths.ToString("D2"));
        SetText(scoreText, result.levelScore.ToString());
        SetText(totalText, result.total.ToString());
        SetText(highScoreText, result.highScore.ToString());

        SetText(livesBonusText, "+" + result.livesBonus);
        SetText(killsBonusText, "+" + result.killsBonus);
        SetText(timeBonusText, "+" + result.timeBonus);
        SetText(bossBonusText, "+" + result.bossBonus);

        if (newRecordObject != null) newRecordObject.SetActive(result.isNewRecord);
        ShowRank(result.rank);

        if (panel != null) panel.SetActive(true);
        lastSelected = null;
        StartCoroutine(SelectFirstButton());
    }

    private void ShowRank(ScoreRank rank)
    {
        SetActive(rankD, rank == ScoreRank.D);
        SetActive(rankC, rank == ScoreRank.C);
        SetActive(rankB, rank == ScoreRank.B);
        SetActive(rankA, rank == ScoreRank.A);
        SetActive(rankS, rank == ScoreRank.S);
        SetActive(rankSPlus, rank == ScoreRank.SPlus);
    }

    private void OnRetry()
    {
        if (GameManager.Instance != null) GameManager.Instance.RestartLevel();
    }

    // Per ora c'è un solo livello: si torna al menu principale (il record è già salvato)
    private void OnContinue()
    {
        if (GameManager.Instance != null) GameManager.Instance.ReturnMainMenu();
    }

    // ---------- Navigazione con tastiera e gamepad ----------

    private IEnumerator SelectFirstButton()
    {
        yield return null;
        if (EventSystem.current == null) yield break;

        Button first = continueButton != null ? continueButton : retryButton;
        if (first == null) yield break;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(first.gameObject);
        lastSelected = first.gameObject;
    }

    // Con il pannello aperto la selezione non deve restare vuota, altrimenti il gamepad non naviga più
    private void Update()
    {
        if (panel == null || !panel.activeInHierarchy) return;

        EventSystem es = EventSystem.current;
        if (es == null) return;

        GameObject current = es.currentSelectedGameObject;
        if (current != null && current.activeInHierarchy)
        {
            lastSelected = current;
            return;
        }

        if (lastSelected != null && lastSelected.activeInHierarchy)
            es.SetSelectedGameObject(lastSelected);
    }

    // ---------- Utilità ----------

    private static string FormatTime(float seconds)
    {
        int minutes = (int)(seconds / 60f) % 60;
        int secs = (int)(seconds % 60f);
        int centi = (int)(seconds * 100f) % 100;
        return minutes.ToString("D2") + ":" + secs.ToString("D2") + ":" + centi.ToString("D2");
    }

    private static void SetText(TMP_Text text, string value)
    {
        if (text != null) text.text = value;
    }

    private static void SetActive(GameObject go, bool value)
    {
        if (go != null) go.SetActive(value);
    }
}
