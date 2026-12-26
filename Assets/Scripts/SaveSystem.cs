using UnityEngine;

// Saves the careers using PlayerPrefs (local to the phone, no account, no network). There are three slots.
public static class SaveSystem
{
    const string BaseKey = "kabaddi_career";
    public const int Slots = 3;

    // The slot in use, 0 to Slots - 1. Slot 0 keeps the key used by earlier versions.
    public static int Slot
    {
        get => Mathf.Clamp(PlayerPrefs.GetInt("save_slot", 0), 0, Slots - 1);
        set { PlayerPrefs.SetInt("save_slot", Mathf.Clamp(value, 0, Slots - 1)); PlayerPrefs.Save(); }
    }

    static string KeyFor(int slot) => slot == 0 ? BaseKey : BaseKey + "_" + slot;
    static string Key => KeyFor(Slot);

    public static bool HasSave => PlayerPrefs.HasKey(Key);

    public static void Save(Tournament career)
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(career));
        PlayerPrefs.Save();
    }

    public static Tournament Load()
    {
        if (!HasSave) return null;
        return JsonUtility.FromJson<Tournament>(PlayerPrefs.GetString(Key));
    }

    public static void Delete()
    {
        PlayerPrefs.DeleteKey(Key);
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
            Tournament c = JsonUtility.FromJson<Tournament>(json);
            return c != null && c.IsValid ? c : null;
        }
        catch (System.Exception)
        {
            return null;
        }
    }
}
