using UnityEngine;

// Short tips for the title screen. One is picked at random each visit.
public static class Tips
{
    static readonly string[] All =
    {
        "The instruction line tells you what to do next.",
        "Use a timeout to reset your formation when the rival is pressing.",
        "Feints can open a gap in the defence. Three in one raid earn a bonus point.",
        "The momentum bar shows who has won the last few raids.",
        "Calm captains start raids safely. Fiery captains attack from the first touch.",
        "Train the stats that suit your raider on the squad screen.",
        "A bigger fan base fills the stands and brings in more money.",
        "The coach trusts a winning side. Keep the run going.",
        "Turn on subtitles in Settings to read the crowd's cues.",
        "Reduced motion in Settings turns off screen shake and zoom.",
    };

    public static string Next() => All[Random.Range(0, All.Length)];
}
