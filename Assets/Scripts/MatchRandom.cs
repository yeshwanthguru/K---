using UnityEngine;

// The match's own random source. Seeding it gives the same opponent behaviour and random events for the same match code.
// Sound effects and the career keep using Unity's random source.
public static class MatchRandom
{
    static System.Random rng = new System.Random();

    public static void Seed(int seed) => rng = new System.Random(seed);

    public static float value => (float)rng.NextDouble();
}
