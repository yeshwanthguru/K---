using UnityEngine;

// Personal bests kept on this device. Quick matches count too.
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
            }
            return book;
        }
    }

    public static void AddMatch(Match m, bool won)
    {
        RecordBook b = Book;
        b.matchesPlayed++;
        if (won) b.matchesWon++;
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

    public static void AddGauntlet(int cleared)
    {
        Book.bestGauntlet = Mathf.Max(Book.bestGauntlet, cleared);
        Save();
    }

    static void Save()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(book));
        PlayerPrefs.Save();
    }

    public static string Text()
    {
        RecordBook b = Book;
        return
            $"Biggest raid: {b.biggestRaid} points\n" +
            $"Most tags in one raid: {b.mostTagsInRaid}\n" +
            $"Matches won: {b.matchesWon} of {b.matchesPlayed}\n" +
            $"Seasons completed: {b.seasonsCompleted}    Championships: {b.championships}\n" +
            $"Best gauntlet: {b.bestGauntlet} rounds cleared";
    }
}
