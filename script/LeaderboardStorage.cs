using System;
using System.IO;
using UnityEngine;

public static class LeaderboardStorage
{
    private const int MaxEntries = 5;

    private static string FilePath
    {
        get { return Path.Combine(Application.persistentDataPath, "leaderboard.json"); }
    }

    public static LeaderboardData Load()
    {
        if (!File.Exists(FilePath))
        {
            return new LeaderboardData();
        }

        string json = File.ReadAllText(FilePath);
        return JsonUtility.FromJson<LeaderboardData>(json);
    }

    private static void Save(LeaderboardData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(FilePath, json);
    }

    public static bool TryAddScore(int score)
    {
        if (score <= 0) return false;

        LeaderboardData data = Load();

        if (data.entries.Count >= MaxEntries)
        {
            int lowest = data.entries[data.entries.Count - 1].score;
            if (score <= lowest) return false;

            data.entries.RemoveAt(data.entries.Count - 1);
        }

        ScoreEntry entry = new ScoreEntry();
        entry.score = score;
        entry.date = DateTime.Now.ToString("dd/MM/yyyy");
        data.entries.Add(entry);

        data.entries.Sort((a, b) => b.score.CompareTo(a.score));

        Save(data);
        return true;
    }
}