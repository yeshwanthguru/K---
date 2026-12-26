using System.Collections.Generic;
using UnityEngine;

// Local-only leaderboard for this phone. Names are typed in by the people who play here. Nothing is sent anywhere.
// The weekly columns reset each week; the all-time column keeps the best.
[System.Serializable]
public class BoardEntry
{
    public string Name;
    public int BestGauntlet;
    public int BestSeasonWins;
    public int WeekGauntlet;
    public int WeekWins;
}

[System.Serializable]
public class BoardData
{
    public string Week = "";
    public List<BoardEntry> Entries = new List<BoardEntry>();
}

public static class Board
{
    const string Key = "kabaddi_board";
    const string NameKey = "player_name";
    static BoardData data;

    public static string PlayerName => PlayerPrefs.GetString(NameKey, "Player");

    public static void SetPlayerName(string name)
    {
        PlayerPrefs.SetString(NameKey, string.IsNullOrWhiteSpace(name) ? "Player" : name.Trim());
        PlayerPrefs.Save();
    }

    static string ThisWeek => System.DateTime.Now.Year + "-" + (System.DateTime.Now.DayOfYear / 7);

    static BoardData Data
    {
        get
        {
            if (data == null)
            {
                if (PlayerPrefs.HasKey(Key)) data = JsonUtility.FromJson<BoardData>(PlayerPrefs.GetString(Key));
                if (data == null) data = new BoardData();
                if (data.Entries == null) data.Entries = new List<BoardEntry>();
            }
            if (data.Week != ThisWeek)
            {
                foreach (BoardEntry e in data.Entries) { e.WeekGauntlet = 0; e.WeekWins = 0; }
                data.Week = ThisWeek;
            }
            return data;
        }
    }

    static BoardEntry Entry(string name)
    {
        foreach (BoardEntry e in Data.Entries)
            if (e.Name == name) return e;
        var created = new BoardEntry { Name = name };
        Data.Entries.Add(created);
        return created;
    }

    public static void RecordGauntlet(int cleared)
    {
        BoardEntry e = Entry(PlayerName);
        e.BestGauntlet = Mathf.Max(e.BestGauntlet, cleared);
        e.WeekGauntlet = Mathf.Max(e.WeekGauntlet, cleared);
        Save();
    }

    public static void RecordSeason(int wins)
    {
        BoardEntry e = Entry(PlayerName);
        e.BestSeasonWins = Mathf.Max(e.BestSeasonWins, wins);
        e.WeekWins = Mathf.Max(e.WeekWins, wins);
        Save();
    }

    static void Save()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(Data));
        PlayerPrefs.Save();
    }

    public static string Text()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("This week: gauntlet rounds");
        Append(sb, e => e.WeekGauntlet);
        sb.AppendLine();
        sb.AppendLine("This week: season wins");
        Append(sb, e => e.WeekWins);
        sb.AppendLine();
        sb.AppendLine("All time: best gauntlet");
        Append(sb, e => e.BestGauntlet);
        return sb.ToString();
    }

    static void Append(System.Text.StringBuilder sb, System.Func<BoardEntry, int> score)
    {
        var sorted = new List<BoardEntry>(Data.Entries);
        sorted.Sort((a, b) => score(b).CompareTo(score(a)));
        if (sorted.Count == 0) { sb.AppendLine("  no entries yet"); return; }
        for (int i = 0; i < sorted.Count && i < 3; i++)
            sb.AppendLine($"{i + 1}. {sorted[i].Name}   {score(sorted[i])}");
    }
}