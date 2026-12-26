using UnityEngine;

// Saves the career between matches using PlayerPrefs (local to the phone, no account, no network).
public static class SaveSystem
{
    const string Key = "kabaddi_career";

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
}
