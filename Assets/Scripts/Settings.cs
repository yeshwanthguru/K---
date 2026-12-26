using UnityEngine;

// Player preferences for sound and vibration. Saved on this device.
public static class Settings
{
    public static bool Music
    {
        get => PlayerPrefs.GetInt("set_music", 1) == 1;
        set { PlayerPrefs.SetInt("set_music", value ? 1 : 0); PlayerPrefs.Save(); }
    }

    public static bool Sound
    {
        get => PlayerPrefs.GetInt("set_sound", 1) == 1;
        set { PlayerPrefs.SetInt("set_sound", value ? 1 : 0); PlayerPrefs.Save(); }
    }

    public static bool Vibration
    {
        get => PlayerPrefs.GetInt("set_vibe", 1) == 1;
        set { PlayerPrefs.SetInt("set_vibe", value ? 1 : 0); PlayerPrefs.Save(); }
    }

    // Low-end mode caps the frame rate at 30, which saves battery and heat on older phones.
    public static bool LowEnd
    {
        get => PlayerPrefs.GetInt("set_lowend", 0) == 1;
        set { PlayerPrefs.SetInt("set_lowend", value ? 1 : 0); PlayerPrefs.Save(); }
    }

    public static string Summary =>
        $"Music: {(Music ? "ON" : "OFF")}     Sound: {(Sound ? "ON" : "OFF")}     Vibration: {(Vibration ? "ON" : "OFF")}\n" +
        $"Low-end mode (30 fps): {(LowEnd ? "ON" : "OFF")}";
}
