using TMPro;
using UnityEngine;

public class ResultsPanelUI : MonoBehaviour
{
    [Header("Nome livello da mostrare")]
    [SerializeField] private string levelName = "";

    [Header("Riga livello completato")]
    [SerializeField] private TMP_Text bestScoreText;
    [SerializeField] private TMP_Text bestTimeText;
    [SerializeField] private TMP_Text bestRankText;
    [SerializeField] private GameObject[] rankGameObjects = new GameObject[6];
    [SerializeField] private GameObject noRankObject;

    [Header("Riga HighScore")]
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private TMP_Text highScoreTimeText;
    [SerializeField] private TMP_Text highScoreRankText;
    [SerializeField] private GameObject[] highScoreRankGameObjects = new GameObject[6];
    [SerializeField] private GameObject highScoreNoRankObject;

    [Header("Quando non c'è ancora un record")]
    [SerializeField] private string emptyText = "--";

    private void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        PlayerProfile profile = PlayerProfile.Load();// carico i dati 
        string level = string.IsNullOrEmpty(levelName) ? GameManager.FirstLevelScene : levelName;
        LevelRecord record = profile.GetRecord(level);

        if (record == null && level != GameManager.FirstLevelScene)
        {
            record = profile.GetRecord(GameManager.FirstLevelScene);
            if (record != null)
                Debug.LogWarning($"ResultsPanelUI: nel profilo non c'è il livello \"{level}\", uso \"{GameManager.FirstLevelScene}\". " +
                                 "Svuota il campo Level Name.");
        }

        //Riga livello appena completato
        FillRow(record, bestScoreText, bestTimeText, bestRankText, rankGameObjects, noRankObject, record != null ? record.bestScore : 0);

        //Riga per punteggio massimo registrato
        LevelRecord top = null;
        foreach (LevelRecord r in profile.levels)
            if (top == null || r.bestScore > top.bestScore) top = r;
        FillRow(top, highScoreText, highScoreTimeText, highScoreRankText, highScoreRankGameObjects, highScoreNoRankObject, profile.highScore);
    }
    //impostiamo la riga: punteggio, tempo, rank. se record è null mettiamo "--" e il voto a vuoto
    private void FillRow(LevelRecord record, TMP_Text scoreText, TMP_Text timeText, TMP_Text rankText, GameObject[] ranks, GameObject noRank, int score)
    {
        SetText(scoreText, score > 0 ? score.ToString("N0") : emptyText);

        if(record == null)
        {
            SetText(timeText, emptyText);
            SetText(rankText, emptyText);
            ShowRank(ranks, noRank, -1);
        }

        SetText(timeText, record.bestTime > 0f ? FormatTime(record.bestTime) : emptyText);
        SetText(rankText, RankLabel(record.bestRank));
        ShowRank(ranks, noRank, (int)record.bestRank);
    }

    //mostro l'oggetto del voto, se è -1  mostro la riga senza rank, Altrimenti in base al punteggio realizzato mostro il rank corretto
    private void ShowRank(GameObject[] rankObjs, GameObject noRankObj, int index)
    {
        if (noRankObj != null) noRankObj.SetActive(index < 0);

        if (rankObjs == null) return;
        for (int i = 0; i < rankObjs.Length; i++)
        {
            if (rankObjs[i] != null) rankObjs[i].SetActive(i == index);
        }
    }
    //mostro il rank corretto in base al punteggio
    private string RankLabel(ScoreRank rank)
    {
        return rank == ScoreRank.SPlus ? "S+" : rank.ToString();
    }
    //formatto il tempo di gioco in 00:00:00
    private string FormatTime(float seconds)
    {
        int minutes = (int)(seconds / 60f) % 60;
        int secs = (int)(seconds % 60f);
        int centi = (int)(seconds *100f) % 100;

        return minutes.ToString("D2") + ":" + secs.ToString("D2") + ":" + centi.ToString("D2");
    }
    //Imposto il testo di ogni segmento
    private void SetText(TMP_Text text, string value)
    {
        if (text != null) text.text = value;
    }
}
