using System.Collections.Generic;

// Menu text keyed by name. A few screens use it so far; the rest of the text is still written inline.
public static class Strings
{
    static readonly Dictionary<string, string> English = new Dictionary<string, string>
    {
        { "play", "PLAY" },
        { "gauntlet", "GAUNTLET" },
        { "back", "BACK" },
        { "credits", "CREDITS" },
    };

    public static string T(string key) => English.TryGetValue(key, out string s) ? s : key;
}
