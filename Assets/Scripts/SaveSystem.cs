using UnityEngine;

// Saves the careers using PlayerPrefs (local to the phone, no account, no network). There are three slots.
// Each save keeps a backup of the previous good copy, so a damaged save can be restored on load.
public static class SaveSystem
{
    const string BaseKey = "kabaddi_career";
    public const int Slots = 3;

    // Save format version. 2 adds contracts and mood; older saves are migrated when loaded.
    public const int CurrentVersion = 2;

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
        if (c.SaveVersion < CurrentVersion)
        {
            c.Migrate();
        }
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

    // A text code for the current slot's career: Base64 of the save, safe to copy and paste.
    public static string Export()
    {
        if (!HasSave) return "";
        return System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(PlayerPrefs.GetString(Key)));
    }

    // Reads a code made by Export. Returns null if the text is not a valid career.
    public static Tournament Import(string code)
    {
        try
        {
            string json = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(code.Trim()));
            Tournament c = Parse(json);
            if (c != null && c.SaveVersion < CurrentVersion) c.Migrate();
            return c;
        }
        catch (System.Exception)
        {
            return null;
        }
    }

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
