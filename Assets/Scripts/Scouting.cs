// Scouting: each opponent has one weak defender, who is slow to react to a raid.
public static class Scouting
{
    public static int WeakIndex(Team t) => (t.Name.Length + t.Strength) % 4;

    // The full report shown with the fixtures: strength, the weak defender, and the last meeting if you beat them.
    public static string Full(Team t, bool beatenBefore) =>
        $"Scouting: {t.Name}, strength {t.Strength}/5. Their number {WeakIndex(t) + 1} defender is slow to react." +
        (beatenBefore ? " You beat them in the league; they want it back." : "");

    public static string Report(Team t) =>
        $"Scouting report: their number {WeakIndex(t) + 1} defender is slow to react. Raid at him.";
}
