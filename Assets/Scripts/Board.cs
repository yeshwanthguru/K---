using System.Collections.Generic;
using UnityEngine;

// Local-only leaderboard for this phone. Names are typed in by the people who play here. Nothing is sent anywhere.
[System.Serializable]
public class BoardEntry
{
    public string Name;
    public int BestGauntlet;
    public int BestSeasonWins;
}

[System.Serializable]
public class BoardData
{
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

    static BoardData Data
    {
        get
        {
            if (data == null)
            {
                if (PlayerPrefs.HasKey(Key)) data = JsonUtility.FromJson<BoardData>(PlayerPrefs.GetString(Key));
                if (data == null) data = new BoardData();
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
        Save();
    }

    public static void RecordSeason(int wins)
    {
        BoardEntry e = Entry(PlayerName);
        e.BestSeasonWins = Mathf.Max(e.BestSeasonWins, wins);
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
        sb.AppendLine("Gauntlet: rounds cleared");
        Append(sb, e => e.BestGauntlet);
        sb.AppendLine();
        sb.AppendLine("Season: best wins");
        Append(sb, e => e.BestSeasonWins);
        return sb.ToString();
    }

    static void Append(System.Text.StringBuilder sb, System.Func<BoardEntry, int> score)
    {
        var sorted = new List<BoardEntry>(Data.Entries);
        sorted.Sort((a, b) => score(b).CompareTo(score(a)));
        if (sorted.Count == 0) { sb.AppendLine("  no entries yet"); return; }
        for (int i = 0; i < sorted.Count && i < 5; i++)
            sb.AppendLine($"{i + 1}. {sorted[i].Name}   {score(sorted[i])}");
    }
}