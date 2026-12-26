using System;
using UnityEngine;

// Weekly challenges and festival cups. The challenge comes from the device's local date, so phones on the same day get the same one.
// A festival replaces the weekly challenge while its dates are on.
public static class Challenges
{
    enum Goal { TagsInRaid, ChainTags, DefenceTackles, WinMargin, Points }

    struct Entry
    {
        public string Title;
        public Goal Goal;
        public int Target;
    }

    static readonly Entry[] Weekly =
    {
        new Entry { Title = "tag 3 defenders in one raid", Goal = Goal.TagsInRaid, Target = 3 },
        new Entry { Title = "get a chain tag", Goal = Goal.ChainTags, Target = 1 },
        new Entry { Title = "make 2 tackles as the defence", Goal = Goal.DefenceTackles, Target = 2 },
        new Entry { Title = "win by 5 points", Goal = Goal.WinMargin, Target = 5 },
        new Entry { Title = "score 10 points in one match", Goal = Goal.Points, Target = 10 },
    };

    // Works out the challenge for today: a festival if its dates are on, otherwise this week's.
    static void Current(out string label, out Entry entry, out string key)
    {
        DateTime now = DateTime.Now;
        if (now.Month == 1 && now.Day >= 10 && now.Day <= 17)
        {
            label = "Pongal Cup";
            entry = new Entry { Title = "tag 4 defenders in one raid", Goal = Goal.TagsInRaid, Target = 4 };
            key = "pongal-" + now.Year;
            return;
        }
        if (now.Month == 4 && now.Day >= 12 && now.Day <= 16)
        {
            label = "Tamil New Year Cup";
            entry = new Entry { Title = "win by 5 points", Goal = Goal.WinMargin, Target = 5 };
            key = "newyear-" + now.Year;
            return;
        }
        int week = now.DayOfYear / 7;
        label = "This week";
        entry = Weekly[week % Weekly.Length];
        key = "week-" + now.Year + "-" + week;
    }

    static bool Met(Entry e, Match m)
    {
        switch (e.Goal)
        {
            case Goal.TagsInRaid: return m.MostTagsInRaid >= e.Target;
            case Goal.ChainTags: return m.ChainTags >= e.Target;
            case Goal.DefenceTackles: return m.DefenceTackles >= e.Target;
            case Goal.WinMargin: return m.YourScore - m.TheirScore >= e.Target;
            default: return m.YourScore >= e.Target;
        }
    }

    // Marks today's challenge done if this match met it. Returns true only the first time.
    public static bool CompleteIfMet(Match m, out string title)
    {
        Current(out string label, out Entry e, out string key);
        title = label + ": " + e.Title;
        if (PlayerPrefs.GetInt(key, 0) == 1 || !Met(e, m)) return false;
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
        return true;
    }

    // Text for the title screen.
    public static string Describe()
    {
        Current(out string label, out Entry e, out string key);
        bool done = PlayerPrefs.GetInt(key, 0) == 1;
        return label + ": " + e.Title + (done ? "  [DONE]" : "");
    }
}
