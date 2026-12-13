public class LevelResult
{
    public string levelName;

    // Statistiche
    public float time;
    public int kills;
    public int totalEnemies;
    public float killPercent;
    public int livesLeft;
    public int deaths;

    // Punteggio
    public int levelScore;
    public int livesBonus;
    public int killsBonus;
    public int timeBonus;
    public int bossBonus;
    public int total;
    public ScoreRank rank;

    // Record (li riempie il GameManager dopo il confronto con il profilo)
    public int highScore;
    public bool isNewRecord;
}