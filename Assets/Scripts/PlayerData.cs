using UnityEngine;

public enum StatType { Speed, Breath, Strength, Raid, Defence }

// A squad player. Stats run from 1 to MaxStat and change how matches play out.
[System.Serializable]
public class PlayerData
{
    public const int MaxStat = 10;

    public string Name;
    public int Speed;
    public int Breath;
    public int Strength;
    public int Raid;
    public int Defence;
    public int InjuredMatches; // matches still to be missed because of an injury

    public bool Injured => InjuredMatches > 0;

    public int Xp;      // raider experience, earned in career matches
    public int Style;   // 0 Balanced, 1 Quick, 2 Power

    public static string StyleName(int s) => s == 1 ? "QUICK" : s == 2 ? "POWER" : "BALANCED";
    public int Level => 1 + Xp / 6;
    // One extra raid point for every three levels, up to two.
    public int PerkBonus => Mathf.Min(2, (Level - 1) / 3);

    // A copy of this raider with the style and perks applied, for one match.
    public PlayerData Boosted()
    {
        var b = new PlayerData { Name = Name, Speed = Speed, Breath = Breath, Strength = Strength, Raid = Raid, Defence = Defence, InjuredMatches = InjuredMatches, Xp = Xp, Style = Style };
        if (Style == 1) { b.Speed = Mathf.Min(MaxStat, b.Speed + 2); b.Breath = Mathf.Max(1, b.Breath - 1); }
        if (Style == 2) { b.Strength = Mathf.Min(MaxStat, b.Strength + 2); b.Speed = Mathf.Max(1, b.Speed - 1); }
        b.Raid = Mathf.Min(MaxStat, b.Raid + PerkBonus);
        return b;
    }

    public static PlayerData Create()
    {
        return new PlayerData
        {
            Name = TNData.RandomPersonName(),
            Speed = Random.Range(3, 8),
            Breath = Random.Range(3, 8),
            Strength = Random.Range(3, 8),
            Raid = Random.Range(3, 8),
            Defence = Random.Range(3, 8)
        };
    }

    public string Role
    {
        get
        {
            if (Raid >= Defence + 2) return "Raider";
            if (Defence >= Raid + 2) return "Defender";
            return "All-rounder";
        }
    }

    // Adds one point to a stat. Returns false if the stat is already at the maximum.
    public bool Train(StatType s)
    {
        int v = Get(s);
        if (v >= MaxStat) return false;
        Set(s, v + 1);
        return true;
    }

    int Get(StatType s)
    {
        switch (s)
        {
            case StatType.Speed: return Speed;
            case StatType.Breath: return Breath;
            case StatType.Strength: return Strength;
            case StatType.Raid: return Raid;
            default: return Defence;
        }
    }

    void Set(StatType s, int value)
    {
        switch (s)
        {
            case StatType.Speed: Speed = value; break;
            case StatType.Breath: Breath = value; break;
            case StatType.Strength: Strength = value; break;
            case StatType.Raid: Raid = value; break;
            default: Defence = value; break;
        }
    }
}
