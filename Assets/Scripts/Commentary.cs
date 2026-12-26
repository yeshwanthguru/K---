using UnityEngine;

// Short English commentary lines for subtitles. Text only, no voice.
public static class Commentary
{
    static readonly string[] ScoreLines = { "Lovely raid! That's a point on the board.", "Brilliant! Back across the line with a point.", "Point to your side!" };
    static readonly string[] TagLines = { "Touched, and back safely!", "Quick hand and out again!" };
    static readonly string[] TackleLines = { "Strong tackle, the raider is held!", "Good defence, they're down!" };
    static readonly string[] WhistleLines = { "The referee blows the whistle.", "Whistle! Time for the next raid." };

    public static string Pick(SfxType type)
    {
        string[] lines = type == SfxType.Score ? ScoreLines : type == SfxType.Tag ? TagLines : type == SfxType.Tackle ? TackleLines : WhistleLines;
        return lines[Random.Range(0, lines.Length)];
    }
}
