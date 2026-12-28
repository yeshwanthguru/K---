// Practice drills: one short match each, with one goal. Passing a drill is saved.
using UnityEngine;

public static class Drills
{
    public struct Drill
    {
        public string Id;
        public string Title;
        public string Goal;
    }

    public static readonly Drill[] All =
    {
        new Drill { Id = "tag3", Title = "Tag three", Goal = "Tag three defenders in one raid." },
        new Drill { Id = "chain", Title = "Chain tags", Goal = "Score a chain tag: a second tag within two seconds, on a raid that scores." },
        new Drill { Id = "tackle", Title = "Stop a raid", Goal = "Tackle their raider while you defend." },
        new Drill { Id = "allout", Title = "All out", Goal = "Tag every defender in one raid to score an all-out." },
    };

    // Each drill is one raid each side.
    public const int Raids = 2;

    public static bool Done(string id) => PlayerPrefs.GetInt("drill_" + id, 0) == 1;

    public static void MarkDone(string id)
    {
        PlayerPrefs.SetInt("drill_" + id, 1);
        PlayerPrefs.Save();
    }

    public static bool Met(Drill d, Match m)
    {
        switch (d.Id)
        {
            case "tag3": return m.MostTagsInRaid >= 3;
            case "chain": return m.ChainTags >= 1;
            case "tackle": return m.DefenceTackles >= 1;
            case "allout": return m.AllOuts >= 1;
        }
        return false;
    }
}