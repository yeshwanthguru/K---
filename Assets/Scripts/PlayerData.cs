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
    public int Trained; // stat points earned by training
    public int Mood;     // -2 to 2: up after wins, down after losses. Unhappy captains won't train.
    public int Contract; // seasons left on the contract
    public bool Talent;  // hidden until scouts report it after three matches; adds one to the stat cap
    public int Age;      // years old: veterans of 33 or more hand over the captaincy
    public int Potential; // 1 to 5: a hidden growth ceiling; 4 or more adds one to the stat cap
    // The stat cap rises by one after every five training points, up to two.
    public int Cap => MaxStat + Mathf.Min(2, Trained / 5) + (Talent ? 1 : 0) + (Potential >= 4 ? 1 : 0);
    public int Total => Speed + Breath + Strength + Raid + Defence;

    public static string StyleName(int s) => s == 1 ? "QUICK" : s == 2 ? "POWER" : "BALANCED";
    public int Level => 1 + Xp / 6;
    // One extra raid point for every three levels, up to two.
    public int PerkBonus => Mathf.Min(2, (Level - 1) / 3);

    // A copy of this raider with the style and perks applied, for one match.
    public PlayerData Boosted()
    {
        var b = new PlayerData { Name = Name, Speed = Speed, Breath = Breath, Strength = Strength, Raid = Raid, Defence = Defence, InjuredMatches = InjuredMatches, Xp = Xp, Style = Style, Trained = Trained, Talent = Talent };
        if (Style == 1) { b.Speed = Mathf.Min(Cap, b.Speed + 2); b.Breath = Mathf.Max(1, b.Breath - 1); }
        if (Style == 2) { b.Strength = Mathf.Min(Cap, b.Strength + 2); b.Speed = Mathf.Max(1, b.Speed - 1); }
        b.Raid = Mathf.Min(Cap, b.Raid + PerkBonus);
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
            Defence = Random.Range(3, 8),
            Contract = Random.Range(1, 4),
            Talent = Random.value < 0.2f,
            Age = Random.Range(18, 33),
            Potential = Random.Range(1, 6)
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
        if (v >= Cap) return false;
        Set(s, v + 1);
        Trained++;
        return true;
    }

    // A veteran's best stat rubs off on a rookie: +1 to that stat, up to the cap.
    public void Mentor(PlayerData vet)
    {
        int best = vet.Speed;
        StatType which = StatType.Speed;
        if (vet.Breath > best) { best = vet.Breath; which = StatType.Breath; }
        if (vet.Strength > best) { best = vet.Strength; which = StatType.Strength; }
        if (vet.Raid > best) { best = vet.Raid; which = StatType.Raid; }
        if (vet.Defence > best) { best = vet.Defence; which = StatType.Defence; }
        if (Get(which) < Cap) Set(which, Get(which) + 1);
    }

    // Prestige carry-over: adds a little to every stat, up to the cap.
    public void Gift(int n)
    {
        Speed = Mathf.Min(Cap, Speed + n);
        Breath = Mathf.Min(Cap, Breath + n);
        Strength = Mathf.Min(Cap, Strength + n);
        Raid = Mathf.Min(Cap, Raid + n);
        Defence = Mathf.Min(Cap, Defence + n);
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
