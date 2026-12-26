using System;
using UnityEngine;

// Fixed-date festivals, matching the festival cups in Challenges. Used for the fixtures countdown and the optional reminder.
public static class Festivals
{
    struct Festival { public string Name; public int Month; public int Day; }

    static readonly Festival[] All =
    {
        new Festival { Name = "Pongal Cup", Month = 1, Day = 14 },
        new Festival { Name = "Tamil New Year Cup", Month = 4, Day = 14 },
    };

    // The next festival and how many days away it is (0 means today).
    public static int NextIn(DateTime now, out string name)
    {
        int best = int.MaxValue;
        name = "";
        DateTime today = now.Date;
        foreach (Festival f in All)
        {
            DateTime date = new DateTime(today.Year, f.Month, f.Day);
            if (date < today) date = date.AddYears(1);
            int days = (date - today).Days;
            if (days < best)
            {
                best = days;
                name = f.Name;
            }
        }
        return best;
    }

    public static string Countdown(DateTime now)
    {
        int days = NextIn(now, out string name);
        return days == 0 ? $"{name} is on today." : $"Next festival: {name} in {days} days.";
    }

    // Shown on the title screen when the reminder is on and a festival is within a week.
    public static string ReminderLine(DateTime now)
    {
        if (!Settings.FestivalReminder) return "";
        int days = NextIn(now, out string name);
        if (days > 7) return "";
        return "\nReminder: " + name + (days == 0 ? " is on today." : $" in {days} days.");
    }
}
