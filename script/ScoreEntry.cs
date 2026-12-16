using System;
using System.Collections.Generic;

[Serializable]
public class ScoreEntry
{
    public int score;
    public string date;
}

[Serializable]
public class LeaderboardData
{
    public List<ScoreEntry> entries = new List<ScoreEntry>();
}