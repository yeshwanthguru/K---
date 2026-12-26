using UnityEngine;

// Local achievements, saved on this phone. New unlocks are added to the next report or result screen.
public static class Achievements
{
    struct Item
    {
        public string Id;
        public string Title;
    }

    static readonly Item[] All =
    {
        new Item { Id = "first_tag", Title = "First tag" },
        new Item { Id = "first_win", Title = "First win" },
        new Item { Id = "super_raid", Title = "Super raid (three tags or more)" },
        new Item { Id = "all_out", Title = "All out" },
        new Item { Id = "chain", Title = "Chain tag" },
        new Item { Id = "matches10", Title = "Ten matches played" },
        new Item { Id = "tags50", Title = "50 lifetime tags" },
        new Item { Id = "tags100", Title = "100 lifetime tags" },
        new Item { Id = "title", Title = "Cup champions" },
        new Item { Id = "perfect", Title = "Perfect season" },
        new Item { Id = "gauntlet5", Title = "Gauntlet: five rounds" },
    };

    static string pending = "";

    static bool Has(string id) => PlayerPrefs.GetInt("ach_" + id, 0) == 1;

    public static void Grant(string id)
    {
        if (Has(id)) return;
        PlayerPrefs.SetInt("ach_" + id, 1);
        PlayerPrefs.Save();
        foreach (Item i in All)
            if (i.Id == id) pending += "\nACHIEVEMENT: " + i.Title;
    }

    // Checks the match that has just ended against the list.
    public static void Unlock(Match m, bool won)
    {
        if (m.Tags >= 1) Grant("first_tag");
        if (won) Grant("first_win");
        if (m.MostTagsInRaid >= 3) Grant("super_raid");
        if (m.AllOuts >= 1) Grant("all_out");
        if (m.ChainTags >= 1) Grant("chain");
        if (Records.Book.matchesPlayed >= 10) Grant("matches10");
        if (Records.Book.lifetimeTags >= 50) Grant("tags50");
        if (Records.Book.lifetimeTags >= 100) Grant("tags100");
    }

    // Returns the unlocks waiting to be shown, then clears them.
    public static string TakeNote()
    {
        string n = pending;
        pending = "";
        return n;
    }

    public static string Text()
    {
        var sb = new System.Text.StringBuilder("Achievements\n");
        foreach (Item i in All) sb.AppendLine((Has(i.Id) ? "[x] " : "[ ] ") + i.Title);
        return sb.ToString();
    }
}