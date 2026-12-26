using UnityEngine;

// A short recap shown after the season ends, one line per slide.
public static class Recap
{
    public static string[] Lines(Tournament t)
    {
        string headline = t.Headlines.Count > 0 ? t.Headlines[t.Headlines.Count - 1] : "No headlines this season.";
        return new[]
        {
            $"Season over: {t.TierName}.",
            $"You won {t.Wins} of {Tournament.TotalMatches} matches.",
            $"Captain of the season: {t.Raider.Name}, level {t.Raider.Level}.",
            $"Latest headline: {headline}",
            $"The crowd is {t.FanMood}. Money: Rs {t.Money}.",
        };
    }
}
