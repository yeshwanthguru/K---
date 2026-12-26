using System.Globalization;
using UnityEngine;

// Daily streak: play on consecutive days, using the device date. Saved on this phone.
public static class Streak
{
    const string LastKey = "streak_last";
    const string CountKey = "streak_count";
    const string Format = "yyyy-MM-dd";

    public static void Touch()
    {
        string today = System.DateTime.Now.ToString(Format, CultureInfo.InvariantCulture);
        string last = PlayerPrefs.GetString(LastKey, "");
        if (last == today) return;
        int count = PlayerPrefs.GetInt(CountKey, 0);
        bool consecutive = last != "" && Parse(last) == System.DateTime.Now.Date.AddDays(-1);
        count = consecutive ? count + 1 : 1;
        PlayerPrefs.SetString(LastKey, today);
        PlayerPrefs.SetInt(CountKey, count);
        PlayerPrefs.Save();
    }

    // Shows 0 once a day has been missed.
    public static string Text()
    {
        string last = PlayerPrefs.GetString(LastKey, "");
        bool live = last != "" && (Parse(last) == System.DateTime.Now.Date || Parse(last) == System.DateTime.Now.Date.AddDays(-1));
        return $"Streak: {(live ? PlayerPrefs.GetInt(CountKey, 0) : 0)} day(s)";
    }

    static System.DateTime Parse(string s) =>
        System.DateTime.ParseExact(s, Format, CultureInfo.InvariantCulture);
}