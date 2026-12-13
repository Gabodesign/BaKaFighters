using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>Il miglior risultato ottenuto in un livello.</summary>
[Serializable]
public class LevelRecord
{
    public string levelName;
    public int bestScore;
    public ScoreRank bestRank;
    public float bestTime; // 0 = ancora nessun tempo
}

/// <summary>
/// Profilo del giocatore, salvato in un file a parte (profile.json), separato dagli slot di salvataggio:
/// i record e il "gioco completato" restano anche se si cancella uno slot o si inizia una nuova partita.
/// </summary>
[Serializable]
public class PlayerProfile
{
    public int highScore;
    public bool gameCompleted;
    public List<LevelRecord> levels = new List<LevelRecord>();

    private static string FilePath => Application.persistentDataPath + "/profile.json";

    public static PlayerProfile Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                PlayerProfile loaded = JsonUtility.FromJson<PlayerProfile>(File.ReadAllText(FilePath));
                if (loaded != null)
                {
                    if (loaded.levels == null) loaded.levels = new List<LevelRecord>();
                    return loaded;
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Profilo non leggibile, ne creo uno nuovo: {e.Message}");
        }
        return new PlayerProfile();
    }

    public void Save()
    {
        try
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(this, true));
        }
        catch (Exception e)
        {
            Debug.LogError($"Impossibile salvare il profilo: {e.Message}");
        }
    }

    /// <summary>Record del livello (null se non è mai stato completato).</summary>
    public LevelRecord GetRecord(string levelName)
    {
        foreach (LevelRecord record in levels)
            if (record.levelName == levelName) return record;
        return null;
    }

    /// <summary>
    /// Aggiorna i record con un risultato. Restituisce true se è un nuovo record di punteggio del livello.
    /// </summary>
    public bool RegisterResult(LevelResult result)
    {
        LevelRecord record = GetRecord(result.levelName);
        bool newRecord = record == null || result.total > record.bestScore;

        if (record == null)
        {
            record = new LevelRecord
            {
                levelName = result.levelName,
                bestScore = result.total,
                bestRank = result.rank,
                bestTime = result.time
            };
            levels.Add(record);
        }
        else
        {
            if (result.total > record.bestScore) record.bestScore = result.total;
            if (result.rank > record.bestRank) record.bestRank = result.rank;
            if (record.bestTime <= 0f || result.time < record.bestTime) record.bestTime = result.time;
        }

        if (result.total > highScore) highScore = result.total;
        return newRecord;
    }
}
