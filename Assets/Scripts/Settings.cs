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

    // Career and gauntlet difficulty: 0 Easy, 1 Normal, 2 Hard. Applies to the next match.
    public static int Difficulty
    {
        get => PlayerPrefs.GetInt("set_difficulty", 1);
        set { PlayerPrefs.SetInt("set_difficulty", value); PlayerPrefs.Save(); }
    }

    public static float DifficultyFactor => Difficulty == 0 ? 0.8f : Difficulty == 2 ? 1.25f : 1f;
    public static string DifficultyName => Difficulty == 0 ? "EASY" : Difficulty == 2 ? "HARD" : "NORMAL";

    // Moves the TAG, TACKLE, FEINT and raid lane buttons to the other side of the screen.
    public static bool LeftHanded
    {
        get => PlayerPrefs.GetInt("set_lefthanded", 0) == 1;
        set { PlayerPrefs.SetInt("set_lefthanded", value ? 1 : 0); PlayerPrefs.Save(); }
    }

    // Hard mode unlocks after the first cup win.
    public static bool HardUnlocked => Records.Book.championships >= 1;

    // Kit colours unlock as you win matches: one more every four wins, six in all.
    public static readonly Color[] Kits =
    {
        new Color(0.2f, 0.55f, 1f), new Color(0.1f, 0.7f, 0.35f), new Color(0.95f, 0.75f, 0.1f),
        new Color(0.6f, 0.3f, 0.9f), new Color(0.95f, 0.5f, 0.1f), new Color(0.9f, 0.9f, 0.95f),
    };
    static readonly string[] KitNames = { "BLUE", "GREEN", "GOLD", "PURPLE", "ORANGE", "WHITE" };

    public static int KitIndex
    {
        get => PlayerPrefs.GetInt("set_kit", 0);
        set { PlayerPrefs.SetInt("set_kit", value); PlayerPrefs.Save(); }
    }

    public static bool KitUnlocked(int i) => i < 1 + Records.Book.matchesWon / 4;
    public static Color KitColor => Kits[KitUnlocked(KitIndex) ? KitIndex : 0];
    public static string KitName => KitNames[KitUnlocked(KitIndex) ? KitIndex : 0];

    // Moves to the next unlocked kit colour.
    public static void CycleKit()
    {
        int n = KitIndex;
        do n = (n + 1) % Kits.Length; while (!KitUnlocked(n));
        KitIndex = n;
    }

    public static string Summary =>
        $"Music: {(Music ? "ON" : "OFF")}     Sound: {(Sound ? "ON" : "OFF")}     Vibration: {(Vibration ? "ON" : "OFF")}\n" +
        $"Low-end mode (30 fps): {(LowEnd ? "ON" : "OFF")}\n" +
        $"Kit: {KitName} (tap KIT COLOUR to change)     Hard mode: {(HardUnlocked ? "unlocked" : "win a cup to unlock")}";
}
