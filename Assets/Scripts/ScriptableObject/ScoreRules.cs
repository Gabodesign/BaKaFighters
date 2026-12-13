using System;
using UnityEngine;

public enum ScoreRank { D, C, B, A, S, SPlus}
//Sogli di uccisioni nemici
[Serializable]
public class KillBonusTier
{
    [Tooltip("Percentuale minima di nemici uccisi (0-100)")]
    public float minPercent = 90f;
    public int bonus = 1000;
}

[CreateAssetMenu(fileName = "ScoreRules", menuName = "BaKa/ScoreRules")]
public class ScoreRules : ScriptableObject
{
    [Header("Vite rimaste")]
    public int[] livesBonus = { 0, 0, 250, 500 };
    [Header("Tempo")]
    public int maxTimeBonus = 1000;
    public float parTimeSeconds = 480f;
    public float zeroBonusTimeSeconds = 720f;

    [Header("Nemici uccisi")]
    public KillBonusTier[] killTiers =
    {
        new KillBonusTier {minPercent = 90f, bonus=1000},
        new KillBonusTier {minPercent = 70f, bonus=500},
        new KillBonusTier {minPercent = 50f, bonus=250}
    };

    [Header("Boss")]
    public int bossDefeatedBonus = 1000;

    [Header("Voto: Totale minimo")]
    public int minTotalC = 4000;
    public int minTotalB = 6000;
    public int minTotalA = 8000;
    public int minTotalS = 10000;
    public int minTotalSPlus = 15000;

    public int GetLivesBonus(int lives)
    {
        if (lives < 0 || lives >= livesBonus.Length)
            return 0;
        return livesBonus[Mathf.Clamp(lives, 0, livesBonus.Length - 1)];
    }

    public int GetKillBonus(float killPercent)
    {
        int best = 0;
        float bestMin = -1f;
        if (killTiers == null) return 0;
        foreach(KillBonusTier tier in killTiers)
        {
            if(killPercent >= tier.minPercent && tier.minPercent > bestMin)
            {
                best = tier.bonus;
                bestMin = tier.minPercent;
            }
        }
        return best;
    }

    public int GetTimeBonus(float time)
    {
        if(time <= parTimeSeconds)
            return maxTimeBonus;
        else if(time >= zeroBonusTimeSeconds)
            return 0;
        float tempo = (time - parTimeSeconds) / (zeroBonusTimeSeconds - parTimeSeconds);
        return Mathf.RoundToInt(maxTimeBonus * (1f - tempo));
    }

    public ScoreRank GetScoreRank(int totalScore)
    {
        if (totalScore >= minTotalSPlus)
            return ScoreRank.SPlus;
        else if (totalScore >= minTotalS)
            return ScoreRank.S;
        else if (totalScore >= minTotalA)
            return ScoreRank.A;
        else if (totalScore >= minTotalB)
            return ScoreRank.B;
        else if (totalScore >= minTotalC)
            return ScoreRank.C;
        else
            return ScoreRank.D;
    }

    public LevelResult Calculate(string levelName, int levelScore, float timeSeconds, int kills, int totalEnemies,
                                 int livesLeft, int deaths, bool bossDefeated)
    {
        float killPercent = totalEnemies > 0 ? 100f * kills / totalEnemies : 100f;

        LevelResult result = new LevelResult
        {
            levelName = levelName,
            levelScore = levelScore,
            time = timeSeconds,
            kills = kills,
            totalEnemies = totalEnemies,
            killPercent = killPercent,
            livesLeft = livesLeft,
            deaths = deaths,
            livesBonus = GetLivesBonus(livesLeft),
            killsBonus = GetKillBonus(killPercent),
            timeBonus = GetTimeBonus(timeSeconds),
            bossBonus = bossDefeated ? bossDefeatedBonus : 0
        };

        result.total = result.levelScore + result.livesBonus + result.killsBonus + result.timeBonus + result.bossBonus;
        result.rank = GetScoreRank(result.total);
        return result;
    }
}

