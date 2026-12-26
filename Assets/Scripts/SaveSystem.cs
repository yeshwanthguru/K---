using UnityEngine;

// Saves the careers using PlayerPrefs (local to the phone, no account, no network). There are three slots.
// Each save keeps a backup of the previous good copy, so a damaged save can be restored on load.
public static class SaveSystem
{
    const string BaseKey = "kabaddi_career";
    public const int Slots = 3;

    // Save format version. 2 adds contracts and mood; 3 adds age and sponsor deals. Older saves are migrated on load.
    public const int CurrentVersion = 3;

    // Export codes start with this prefix when they carry the settings too. Older codes have no prefix and still import.
    const string ExportPrefix = "KB2:";

    // The settings that travel with an export code.
    static readonly string[] SettingKeys =
    {
        "set_music", "set_sound", "set_vibe", "set_lowend", "set_difficulty", "set_lefthanded", "set_kit", "set_textsize",
        "set_colorblind", "set_haptic", "set_subs", "set_shake", "set_camfollow", "set_pace", "set_captain",
        "vol_music", "vol_fx", "set_reducemotion", "set_contrast", "set_tackleslow", "set_notips", "set_battery",
        "set_spacing", "set_reminder",
    };

    // The slot in use, 0 to Slots - 1. Slot 0 keeps the key used by earlier versions.
    public static int Slot
    {
        get => Mathf.Clamp(PlayerPrefs.GetInt("save_slot", 0), 0, Slots - 1);
        set { PlayerPrefs.SetInt("save_slot", Mathf.Clamp(value, 0, Slots - 1)); PlayerPrefs.Save(); }
    }

    static string KeyFor(int slot) => slot == 0 ? BaseKey : BaseKey + "_" + slot;
    static string Key => KeyFor(Slot);
    static string BackupKey => Key + "_bak";

    public static bool HasSave => PlayerPrefs.HasKey(Key);

    public static void Save(Tournament career)
    {
        career.SetSaveVersion(CurrentVersion);
        // Keep the previous copy as a backup, but only if it still reads as a valid career.
        if (PlayerPrefs.HasKey(Key) && Parse(PlayerPrefs.GetString(Key)) != null)
            PlayerPrefs.SetString(BackupKey, PlayerPrefs.GetString(Key));
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(career));
        PlayerPrefs.Save();
    }

    public static Tournament Load()
    {
        if (!HasSave) return null;
        Tournament c = Parse(PlayerPrefs.GetString(Key));
        if (c == null)
        {
            // The main save is damaged: restore the backup, if there is one.
            c = Parse(PlayerPrefs.GetString(BackupKey, ""));
            if (c == null) return null;
        }
        if (c.SaveVersion < CurrentVersion) c.Migrate();
        // Write back the good copy, so a restored backup or a migrated save is kept.
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(c));
        PlayerPrefs.Save();
        return c;
    }

    public static void Delete()
    {
        PlayerPrefs.DeleteKey(Key);
        PlayerPrefs.DeleteKey(BackupKey);
        PlayerPrefs.Save();
    }

    // A text code for the current slot's career, with the settings: safe to copy and paste.
    public static string Export()
    {
        if (!HasSave) return "";
        var prefs = new System.Text.StringBuilder();
        foreach (string key in SettingKeys)
            if (PlayerPrefs.HasKey(key)) prefs.Append(key).Append('=').Append(PlayerPrefs.GetInt(key)).Append(';');
        return ExportPrefix + Encode(PlayerPrefs.GetString(Key)) + "." + Encode(prefs.ToString());
    }

    // Reads a code made by Export. Returns null if the text is not a valid career. Settings in the code are applied too.
    public static Tournament Import(string code)
    {
        try
        {
            code = code.Trim();
            string careerPart = code;
            string prefsPart = "";
            if (code.StartsWith(ExportPrefix))
            {
                string body = code.Substring(ExportPrefix.Length);
                int dot = body.IndexOf('.');
                careerPart = dot >= 0 ? body.Substring(0, dot) : body;
                if (dot >= 0) prefsPart = Decode(body.Substring(dot + 1));
            }
            Tournament c = Parse(Decode(careerPart));
            if (c == null) return null;
            if (c.SaveVersion < CurrentVersion) c.Migrate();
            ApplySettings(prefsPart);
            return c;
        }
        catch (System.Exception)
        {
            return null;
        }
    }

    // Applies "key=value;" pairs from an export code. Unknown keys are ignored.
    static void ApplySettings(string prefs)
    {
        if (string.IsNullOrEmpty(prefs)) return;
        foreach (string pair in prefs.Split(';'))
        {
            int eq = pair.IndexOf('=');
            if (eq <= 0) continue;
            string key = pair.Substring(0, eq);
            if (System.Array.IndexOf(SettingKeys, key) < 0) continue;
            if (int.TryParse(pair.Substring(eq + 1), out int value)) PlayerPrefs.SetInt(key, value);
        }
        PlayerPrefs.Save();
    }

    static string Encode(string text) => System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(text));
    static string Decode(string text) => System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(text));

    // Reads a career from JSON. Returns null for damaged or empty text.
    static Tournament Parse(string json)
    {
        if (string.IsNullOrEmpty(json)) return null;
        try
        {
            Tournament c = JsonUtility.FromJson<Tournament>(json);
            return c != null && c.IsValid ? c : null;
        }
        catch (System.Exception)
        {
            return null;
        }
    }
}
