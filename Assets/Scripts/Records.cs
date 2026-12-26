using System.Collections.Generic;
using UnityEngine;

// Personal bests and lifetime totals kept on this device. Quick matches count too.
[System.Serializable]
public class RecordBook
{
    public int biggestRaid;
    public int mostTagsInRaid;
    public int matchesPlayed;
    public int matchesWon;
    public int seasonsCompleted;
    public int championships;
    public int bestGauntlet;
    public int lifetimeTags;
    public int prestige;
    public int bestTimeAttack;
    public int bestSurvival;
    public List<string> seasonLog = new List<string>(); // one line per finished season, newest last
    public List<string> trophies = new List<string>();
    public List<int> seasonWins = new List<int>(); // wins in each finished season, newest last
}

public static class Records
{
    const string Key = "kabaddi_records";
    static RecordBook book;

    public static RecordBook Book
    {
        get
        {
            if (book == null)
            {
                if (PlayerPrefs.HasKey(Key)) book = JsonUtility.FromJson<RecordBook>(PlayerPrefs.GetString(Key));
                if (book == null) book = new RecordBook();
                if (book.trophies == null) book.trophies = new List<string>();
                if (book.seasonWins == null) book.seasonWins = new List<int>();
            }
            return book;
        }
    }

    public static void AddMatch(Match m, bool won)
    {
        RecordBook b = Book;
        b.matchesPlayed++;
        if (won) b.matchesWon++;
        b.lifetimeTags += m.Tags;
        b.biggestRaid = Mathf.Max(b.biggestRaid, m.BiggestRaid);
        b.mostTagsInRaid = Mathf.Max(b.mostTagsInRaid, m.MostTagsInRaid);
        Save();
    }

    public static void AddSeason(bool champion)
    {
        Book.seasonsCompleted++;
        if (champion) Book.championships++;
        Save();
    }

    public static void AddTrophy(string label)
    {
        Book.trophies.Add(label);
        Save();
    }

    public static void AddTimeAttack(int points)
    {
        Book.bestTimeAttack = Mathf.Max(Book.bestTimeAttack, points);
        Save();
    }

    public static void AddSeasonLog(string line)
    {
        Book.seasonLog.Add(line);
        while (Book.seasonLog.Count > 10) Book.seasonLog.RemoveAt(0);
        Save();
    }

    public static void AddSeasonWins(int wins)
    {
        Book.seasonWins.Add(wins);
        while (Book.seasonWins.Count > 10) Book.seasonWins.RemoveAt(0);
        Save();
    }

    // Forgets the cached book so the next read starts from a clean record (used by ERASE ALL DATA).
    public static void Reset() => book = null;

    public static void AddSurvival(int raidsStopped)
    {
        Book.bestSurvival = Mathf.Max(Book.bestSurvival, raidsStopped);
        Save();
    }

    // A state cup win lets the player start a new career with a head start.
    public static void AddPrestige()
    {
        Book.prestige++;
        Save();
    }

    public static void AddGauntlet(int cleared)
    {
        Book.bestGauntlet = Mathf.Max(Book.bestGauntlet, cleared);
        Save();
    }

    public static string LifetimeText()
    {
        RecordBook b = Book;
        return $"Lifetime: {b.matchesPlayed} matches, {b.lifetimeTags} tags";
    }

    static void Save()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(book));
        PlayerPrefs.Save();
    }

    public static string Text()
    {
        RecordBook b = Book;
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"Biggest raid: {b.biggestRaid} points");
        sb.AppendLine($"Most tags in one raid: {b.mostTagsInRaid}");
        sb.AppendLine($"Matches won: {b.matchesWon} of {b.matchesPlayed}");
        sb.AppendLine($"Seasons completed: {b.seasonsCompleted}    Championships: {b.championships}");
        sb.AppendLine($"Best gauntlet: {b.bestGauntlet} rounds cleared    Prestige: {b.prestige}");
        sb.AppendLine($"Time attack best: {b.bestTimeAttack} points    Survival best: {b.bestSurvival} raids stopped");
        if (b.seasonLog.Count > 0)
        {
            sb.AppendLine("Season archive:");
            for (int i = Mathf.Max(0, b.seasonLog.Count - 5); i < b.seasonLog.Count; i++) sb.AppendLine("  " + b.seasonLog[i]);
        }
        if (b.seasonWins.Count > 0)
        {
            sb.AppendLine("Wins per season (last ten):");
            foreach (int w in b.seasonWins) sb.AppendLine($"  {new string('#', Mathf.Max(0, w))} {w}");
        }
        if (b.trophies.Count > 0)
        {
            sb.AppendLine("Trophy case:");
            int from = Mathf.Max(0, b.trophies.Count - 8);
            for (int i = from; i < b.trophies.Count; i++) sb.AppendLine("  " + b.trophies[i]);
        }
        return sb.ToString();
    }
}