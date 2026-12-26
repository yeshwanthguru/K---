using UnityEngine;

public enum SfxType { Whistle, Tag, Tackle, Score }

// Sound effects and crowd noise, generated in code so no audio files are needed.
public class Sfx
{
    const int Rate = 22050;

    readonly AudioSource oneShot;
    readonly AudioSource ambience;
    readonly AudioSource music;
    readonly AudioSource village;
    readonly AudioClip[] whistles;
    readonly AudioClip tag, tackle, score, crowd, villageClip;
    readonly AudioClip clap, fanfare, fanfareBig, levelUp;

    public Sfx(AudioSource oneShot, AudioSource ambience, AudioSource music, AudioSource village = null)
    {
        this.oneShot = oneShot;
        this.ambience = ambience;
        this.music = music;
        this.village = village;

        // Three whistle variations, picked at random each time.
        whistles = new[]
        {
            Make("whistle", 0.5f, t => Mathf.Sin(2f * Mathf.PI * (2400f + 80f * Mathf.Sin(2f * Mathf.PI * 30f * t)) * t) * Mathf.Exp(-t * 4f)),
            Make("whistle2", 0.6f, t => Mathf.Sin(2f * Mathf.PI * (2800f + 60f * Mathf.Sin(2f * Mathf.PI * 22f * t)) * t) * Mathf.Exp(-t * 5f)),
            Make("whistle3", 0.4f, t => Mathf.Sin(2f * Mathf.PI * (2000f + 300f * Mathf.Sin(2f * Mathf.PI * 14f * t)) * t) * Mathf.Exp(-t * 3f)),
        };
        tag = Make("tag", 0.12f, t =>
            Mathf.Sin(2f * Mathf.PI * 880f * t) * Mathf.Exp(-t * 25f));
        tackle = Make("tackle", 0.25f, t =>
            (Random.value * 2f - 1f) * Mathf.Exp(-t * 14f));
        score = Make("score", 0.6f, t =>
            (Mathf.Sin(2f * Mathf.PI * 660f * t) + 0.5f * Mathf.Sin(2f * Mathf.PI * 990f * t)) * Mathf.Exp(-t * 3f));

        clap = Make("clap", 0.09f, t => (Random.value * 2f - 1f) * Mathf.Exp(-t * 60f) * 0.7f);
        fanfare = Make("fanfare", 1.2f, t => Note(t, 0.25f, FanfareNotes));
        fanfareBig = Make("fanfarebig", 2.2f, t => Note(t, 0.25f, FanfareNotesBig));
        levelUp = Make("levelup", 0.5f, t => Note(t, 0.12f, LevelUpNotes));

        float state = 0f;
        crowd = Make("crowd", 4f, t =>
        {
            state = state * 0.97f + (Random.value * 2f - 1f) * 0.03f;
            return state;
        });

        ambience.clip = crowd;
        ambience.loop = true;
        ambience.volume = 0.15f;

        music.clip = MakeMusic();
        music.loop = true;
        music.volume = 0.22f;

        // Village ambience: a bird call every 1.6 seconds. The 8-second loop repeats cleanly.
        villageClip = Make("village", 8f, t =>
        {
            float phase = t % 1.6f;
            if (phase > 0.3f) return 0f;
            float f = 2600f + 500f * Mathf.Sin(2f * Mathf.PI * 9f * phase);
            return Mathf.Sin(2f * Mathf.PI * f * phase) * Mathf.Exp(-phase * 12f) * 0.5f;
        });
        if (village != null)
        {
            village.clip = villageClip;
            village.loop = true;
            village.volume = 0.12f;
        }
    }

    // Background loop. Plays from launch on every screen.
    public void StartMusic()
    {
        if (!music.isPlaying) music.Play();
        if (village != null && !village.isPlaying) village.Play();
        ApplySettings();
    }

    // Mutes music or sound effects to match the settings screen.
    public void ApplySettings()
    {
        music.mute = !Settings.Music;
        music.volume = 0.22f * Settings.MusicVolume;
        oneShot.mute = !Settings.Sound;
        ambience.mute = !Settings.Sound;
        if (village != null)
        {
            village.mute = !Settings.Music;
            village.volume = 0.12f * Settings.MusicVolume;
        }
    }

    // A 4-bar loop built in code: bass pulse, kick, hi-hat, and a short lead line.
    // Tempo and key are picked at random each time the game starts, so every session sounds a little different.
    static AudioClip MakeMusic()
    {
        float beat = 60f / Random.Range(100f, 124f);
        float baseFreq = 330f * Mathf.Pow(2f, Random.Range(0, 12) / 12f);
        int[] scale = { 0, 3, 5, 7, 10, 12 };             // minor pentatonic steps, in semitones
        int[] lead = { 0, -1, 2, -1, 3, 4, 2, -1, 1, -1, 2, -1, 0, -1, -1, -1 }; // eighth-note slots, two bars
        int[] bassBars = { 0, 5, 7, 3 };                  // chord roots for each bar, in semitones
        float seconds = 16f * beat;

        return Make("music", seconds, t =>
        {
            float b = t / beat;                           // position in beats
            int bar = (int)(b / 4f) % 4;
            float inBeat = (b % 1f) * beat;               // seconds since the last beat

            // Kick on every beat.
            float kick = Mathf.Sin(2f * Mathf.PI * (50f + 80f * Mathf.Exp(-inBeat * 30f)) * inBeat)
                         * Mathf.Exp(-inBeat * 12f) * 0.35f;

            // Bass pluck on every beat, following the chord of the bar.
            float bassFreq = baseFreq * 0.5f * Mathf.Pow(2f, bassBars[bar] / 12f);
            float bass = Mathf.Sin(2f * Mathf.PI * bassFreq * inBeat) * Mathf.Exp(-inBeat * 4f) * 0.25f;

            // Hi-hat on every eighth note.
            float eighthLocal = (b * 2f % 1f) * beat * 0.5f;
            float hat = (Random.value * 2f - 1f) * Mathf.Exp(-eighthLocal * 80f) * 0.08f;

            // Lead line: the second half of the loop is up one step.
            int eighth = (int)(b * 2f) % 32;
            int slot = lead[eighth % 16];
            float melody = 0f;
            if (slot >= 0)
            {
                int degree = slot + (eighth >= 16 ? 1 : 0);
                float freq = baseFreq * Mathf.Pow(2f, scale[degree] / 12f);
                float x = 2f * Mathf.PI * freq * eighthLocal;
                melody = (Mathf.Sin(x) + 0.3f * Mathf.Sin(2f * x)) * Mathf.Exp(-eighthLocal * 6f) * 0.12f;
            }

            return kick + bass + hat + melody;
        });
    }

    public void Play(SfxType type)
    {
        switch (type)
        {
            case SfxType.Whistle: oneShot.PlayOneShot(whistles[Random.Range(0, whistles.Length)], Settings.EffectsVolume); break;
            case SfxType.Tag: oneShot.PlayOneShot(tag, Settings.EffectsVolume); break;
            case SfxType.Tackle: oneShot.PlayOneShot(tackle, Settings.EffectsVolume); break;
            case SfxType.Score: oneShot.PlayOneShot(score, Settings.EffectsVolume); break;
        }
    }

    static readonly float[] FanfareNotes = { 523f, 659f, 784f, 1046f };
    static readonly float[] FanfareNotesBig = { 523f, 659f, 784f, 1046f, 1046f, 1175f, 1318f, 1568f };
    static readonly float[] LevelUpNotes = { 660f, 880f, 1320f };

    // Plays notes one after another, each fading out, for a short fanfare or chime.
    static float Note(float t, float gap, float[] freqs)
    {
        int i = (int)(t / gap);
        if (i >= freqs.Length) return 0f;
        float local = t - i * gap;
        return Mathf.Sin(2f * Mathf.PI * freqs[i] * local) * Mathf.Exp(-local * 6f);
    }

    // Crowd clap for the chant rhythm, a victory fanfare, and a chime for a stat level-up.
    public void PlayClap() => oneShot.PlayOneShot(clap, Settings.EffectsVolume * 0.5f);
    public void PlayFanfare(bool big) => oneShot.PlayOneShot(big ? fanfareBig : fanfare, Settings.EffectsVolume);
    public void PlayLevelUp() => oneShot.PlayOneShot(levelUp, Settings.EffectsVolume);

    public void StartCrowd()
    {
        if (!ambience.isPlaying) ambience.Play();
    }

    public void StopCrowd()
    {
        ambience.Stop();
    }

    // The crowd is louder when the score is close (level 1) and quieter in a rout (level 0).
    public void SetCrowdLevel(float level)
    {
        ambience.volume = Mathf.Lerp(0.06f, 0.2f, level) * Settings.EffectsVolume;
    }

    // Builds a mono clip from a function of time (in seconds).
    static AudioClip Make(string name, float seconds, System.Func<float, float> sample)
    {
        int n = Mathf.Max(1, (int)(seconds * Rate));
        var data = new float[n];
        for (int i = 0; i < n; i++)
            data[i] = sample(i / (float)Rate) * 0.6f;

        var clip = AudioClip.Create(name, n, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
