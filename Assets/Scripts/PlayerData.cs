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
