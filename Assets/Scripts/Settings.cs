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

    // Volume steps: 0, 25, 50, 75 or 100 per cent. Default 100.
    static int VolumeStep(string key) => PlayerPrefs.GetInt(key, 4);
    public static float MusicVolume => VolumeStep("vol_music") / 4f;
    public static float EffectsVolume => VolumeStep("vol_fx") / 4f;
    public static void CycleMusicVolume() { PlayerPrefs.SetInt("vol_music", (VolumeStep("vol_music") + 1) % 5); PlayerPrefs.Save(); }
    public static void CycleEffectsVolume() { PlayerPrefs.SetInt("vol_fx", (VolumeStep("vol_fx") + 1) % 5); PlayerPrefs.Save(); }
    public static string VolumeText(string key) => (VolumeStep(key) * 25) + "%";

    // Text size: small, normal or large. Low-end phones also get a slightly smaller UI.
    public static int TextSizeStep
    {
        get => PlayerPrefs.GetInt("set_textsize", 1);
        set { PlayerPrefs.SetInt("set_textsize", value); PlayerPrefs.Save(); }
    }
    public static void CycleTextSize() => TextSizeStep = (TextSizeStep + 1) % 3;
    public static string TextSizeName => TextSizeStep == 0 ? "SMALL" : TextSizeStep == 2 ? "LARGE" : "NORMAL";
    public static float TextScale => (TextSizeStep == 0 ? 0.85f : TextSizeStep == 2 ? 1.25f : 1f) * (LowEnd ? 0.9f : 1f);

    static bool GetFlag(string key, bool def) => PlayerPrefs.GetInt(key, def ? 1 : 0) == 1;
    static void SetFlag(string key, bool v) { PlayerPrefs.SetInt(key, v ? 1 : 0); PlayerPrefs.Save(); }

    // Colour-blind mode: the rival team is orange instead of red, which reads better against blue.
    public static bool ColorBlind { get => GetFlag("set_colorblind", false); set => SetFlag("set_colorblind", value); }
    public static Color RivalColor => ColorBlind ? new Color(1f, 0.7f, 0.1f) : new Color(0.95f, 0.3f, 0.2f);

    // Haptics: LIGHT vibrates on scores; STRONG also vibrates on tackles.
    public static bool StrongHaptics { get => GetFlag("set_haptic", false); set => SetFlag("set_haptic", value); }
    public static bool Subtitles { get => GetFlag("set_subs", false); set => SetFlag("set_subs", value); }
    public static bool ScreenShake { get => GetFlag("set_shake", true); set => SetFlag("set_shake", value); }
    // Camera: FIXED stays still; FOLLOW pans gently toward the raider.
    public static bool CameraFollow { get => GetFlag("set_camfollow", false); set => SetFlag("set_camfollow", value); }

    // Raid pace: short, standard or long raids. Standard is the default.
    public static int RaidPace
    {
        get => PlayerPrefs.GetInt("set_pace", 1);
        set { PlayerPrefs.SetInt("set_pace", value); PlayerPrefs.Save(); }
    }
    public static void CyclePace() => RaidPace = (RaidPace + 1) % 3;
    public static float RaidPaceFactor => RaidPace == 0 ? 0.75f : RaidPace == 2 ? 1.35f : 1f;
    public static string PaceName => RaidPace == 0 ? "SHORT" : RaidPace == 2 ? "LONG" : "STANDARD";

    // Captain style: calm starts each of your raids on SAFE; fiery starts them on ATTACK.
    public static bool CaptainFiery { get => GetFlag("set_captain", false); set => SetFlag("set_captain", value); }

    // Accessibility: reduced motion stops shake, zoom and camera pans; high contrast makes text pure white.
    public static bool ReduceMotion { get => GetFlag("set_reducemotion", false); set => SetFlag("set_reducemotion", value); }
    public static bool HighContrast { get => GetFlag("set_contrast", false); set => SetFlag("set_contrast", value); }
    // Slow-motion on every tackle, so the moment can be read.
    public static bool TackleSlow { get => GetFlag("set_tackleslow", false); set => SetFlag("set_tackleslow", value); }
    // Experienced players can switch off the one-time tips.
    public static bool SkipTips { get => GetFlag("set_notips", false); set => SetFlag("set_notips", value); }
    // Battery saver: 30 frames a second, and no crowd claps or confetti.
    public static bool BatterySaver { get => GetFlag("set_battery", false); set => SetFlag("set_battery", value); }
    // Line spacing: more room between lines, for easier reading. Festival reminder: a title-screen line in the week before a festival.
    public static bool LineSpacing { get => GetFlag("set_spacing", false); set => SetFlag("set_spacing", value); }
    public static bool FestivalReminder { get => GetFlag("set_reminder", false); set => SetFlag("set_reminder", value); }

    public static string ExtraSummary =>
        $"Reduced motion {OnOff(ReduceMotion)}   High contrast {OnOff(HighContrast)}\n" +
        $"Tackle slow-motion {OnOff(TackleSlow)}   Tips {(SkipTips ? "OFF" : "ON")}\n" +
        $"Battery saver {OnOff(BatterySaver)}   Line spacing {OnOff(LineSpacing)}   Festival reminder {OnOff(FestivalReminder)}";

    static string OnOff(bool b) => b ? "ON" : "OFF";

    public static string Summary =>
        $"Music {OnOff(Music)}   Sound {OnOff(Sound)}   Vibration {OnOff(Vibration)}   Haptics {(StrongHaptics ? "STRONG" : "LIGHT")}\n" +
        $"Music volume {VolumeText("vol_music")}   Effects volume {VolumeText("vol_fx")}   Text {TextSizeName}\n" +
        $"Low-end {OnOff(LowEnd)}   Colour-blind {OnOff(ColorBlind)}   Subtitles {OnOff(Subtitles)}\n" +
        $"Screen shake {OnOff(ScreenShake)}   Camera {(CameraFollow ? "FOLLOW" : "FIXED")}   Kit {KitName}   Hard mode {(HardUnlocked ? "unlocked" : "win a cup")}\n" +
        $"Captain {(CaptainFiery ? "FIERY" : "CALM")}   Raid pace {PaceName}";
}
