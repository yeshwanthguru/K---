using UnityEngine;

public enum MatchPhase { Countdown, Formation, YourRaid, TheirRaid, Finished }

// How your side lines up when defending.
public enum DefenceFormation { Wide, Balanced, Tight }

// Kabaddi match: alternating raids. You raid on odd rounds and defend on even rounds.
// Your raider's and defender's stats change speed, raid time, tag reach, and tackle chances.
public class Match
{
    const int RaidsPerSide = 3;
    const int RegulationRaids = RaidsPerSide * 2;
    const int ShootoutRaids = 5;        // tie-break raids each side
    const int MaxSubs = 2;              // defender substitutions per match
    const float Baseline = 9f;          // raider's distance from the centre line
    const float DefenceLine = 4f;       // defenders stand this far from the centre
    const float BonusLine = 4.5f;         // caught beyond this line gives the defence a bonus point
    const float SteerSpeed = 3f;
    const float DefenderSpeed = 2.2f;
    const float TackleRange = 0.9f;
    const float AiTagChancePerSecond = 0.5f;
    const float AiTackleRatePerSecond = 0.6f;
    const float AllOutBonus = 2f;
    const float ZLimit = 4.5f;
    const float ChainWindow = 2f;       // seconds to tag another defender for a chain tag
    const int SuperTackleLimit = 3;     // a tackle with this many defenders or fewer left is a super tackle
    const float WeakDefenderTackleFactor = 0.5f; // the scouted weak defender tackles half as often
    const float FeintSeconds = 1.2f;    // how long a feint keeps the defence off balance
    const float FeintCooldown = 4f;     // seconds before the next feint is ready
    const float FeintChaseFactor = 0.3f; // defenders chase at this fraction of speed during a feint
    const float FeintTackleFactor = 0.2f; // and tackle at this fraction of their usual rate
    const float FormationTime = 6f;     // seconds to pick a formation before Balanced is used
    const float RevivalSeconds = 2f;    // a caught raider is held this long before revival
    const int MaxTimeouts = 2;          // per match, for your side

    public MatchPhase Phase { get; private set; } = MatchPhase.Countdown;
    public int YourScore { get; private set; }
    public int TheirScore { get; private set; }
    public float RaidTimeLeft { get; private set; }
    public int TimeoutsLeft { get; private set; } = MaxTimeouts;
    public int SubsLeft { get; private set; } = MaxSubs;
    public bool InShootout { get; private set; }
    public int AllOuts => allOuts;
    public bool TimeoutCalled { get; private set; } // true while a timeout holds the formation clock

    // 1 when the raid starts, 0 when breath runs out. Shown as the breath meter.
    public float BreathFraction => raidSeconds > 0f ? Mathf.Clamp01(RaidTimeLeft / raidSeconds) : 0f;

    // Personal-best inputs for the record book (your raids only).
    public int BiggestRaid { get; private set; }
    public int MostTagsInRaid { get; private set; }
    public int ChainTags => yourChainTags;
    public int DefenceTackles => defenceTackles;
    public string Instruction { get; private set; } = "";
    public string LastEvent { get; private set; } = "";
    public float LaneInput { get; set; }

    // Called with a sound to play. Game connects this to the Sfx class.
    public System.Action<SfxType> OnEvent;

    public string RaiderName { get; }
    public string OpponentName { get; }
    public float Difficulty { get; }

    readonly float raiderSpeed;
    readonly float raidSeconds;
    readonly float tagRange;
    float humanTackleChance;
    int raidLimit;          // raids in this match: six, plus the tie-break if level
    readonly float tackleResistance;
    readonly int weakDefender;          // index of the scouted weak defender on the rival team, or -1

    readonly Player[] yours = new Player[4];
    readonly Player[] theirs = new Player[4];
    int raidsPlayed;
    float countdown;
    float dir = 1f;
    float u;
    bool outbound;
    int tagged;
    int pendingChains;      // chain tags in the current raid; only count if the raid succeeds
    float chainWindow;      // time left to chain another tag
    float feintLeft;        // time left on an active feint
    float feintCooldown;    // time until the next feint is ready
    DefenceFormation formation = DefenceFormation.Balanced;
    float formationLeft;    // time left to pick a formation
    bool revivalUsed;       // a caught raider gets one revival per raid
    int[] emptyStreak = new int[2]; // consecutive raids with no points: [0] yours, [1] theirs
    bool doOrDie;           // this raid must score, or the defence gets a point
    float holdLeft;         // time left while a caught raider is held on the spot
    bool replayPending;     // set on all-outs and big raids; Game reads it once for a slow-motion replay
    bool raiderIsHuman;
    Player raider;
    Player[] defenders;
    Player humanDefender;
    float aiRetarget;
    float aiTargetZ;

    // Report counters for your side.
    int yourRaids;
    int yourRaidPoints;
    int yourTags;
    int yourChainTags;
    int theirRaidsStopped;
    int allOuts;
    int bonusPoints;
    int defenceTackles;     // tackles your defence made, for the challenges

    public Match(PlayerData raiderData, PlayerData defenderData, string opponentName, float difficulty, int weakDefender = -1, int raidLimit = RegulationRaids)
    {
        this.weakDefender = weakDefender;
        this.raidLimit = raidLimit;
        RaiderName = raiderData.Name;
        OpponentName = opponentName;
        Difficulty = difficulty;

        raiderSpeed = 3.0f + 0.25f * raiderData.Speed;          // roughly 3.75 to 5.5 units per second
        raidSeconds = 20f + 2f * raiderData.Breath;             // 26 to 40 seconds per raid
        tagRange = 1.2f + 0.05f * raiderData.Raid;              // wider reach for better raiders
        tackleResistance = Mathf.Max(0.3f, 1f - 0.05f * raiderData.Strength); // strong raiders are harder to hold
        humanTackleChance = 0.5f + 0.04f * defenderData.Defence; // better defenders tackle more often

        for (int i = 0; i < 4; i++)
        {
            yours[i] = new Player("You " + i, new Color(0.2f, 0.55f, 1f));
            theirs[i] = new Player("Rival " + i, new Color(0.95f, 0.3f, 0.2f));
        }
        StartCountdown();
    }

    public void Dispose()
    {
        foreach (Player p in yours) p.Destroy();
        foreach (Player p in theirs) p.Destroy();
    }

    // Called every frame by Game.
    public void Update(float dt)
    {
        if (Phase == MatchPhase.Countdown)
        {
            countdown -= dt;
            if (countdown <= 0f)
            {
                if (raidsPlayed % 2 == 0) StartRaid(true);
                else BeginFormation();
            }
        }
        else if (Phase == MatchPhase.Formation)
        {
            if (!TimeoutCalled)
            {
                formationLeft -= dt;
                if (formationLeft <= 0f) ChooseFormation(DefenceFormation.Balanced);
            }
        }
        else if (Phase == MatchPhase.YourRaid || Phase == MatchPhase.TheirRaid)
        {
            UpdateRaid(dt);
        }
    }

    // Human input: touch the nearest defender in reach while raiding.
    public void PressTag()
    {
        if (Phase != MatchPhase.YourRaid || holdLeft > 0f) return;
        foreach (Player d in defenders)
        {
            if (!d.Out && InContact(raider, d, tagRange))
            {
                TagDefender(d);
                return;
            }
        }
        LastEvent = "No defender in reach";
    }

    // Human input: a feint while raiding. For a short time the defenders chase slowly and tackle rarely.
    public void PressFeint()
    {
        if (Phase != MatchPhase.YourRaid) return;
        if (feintCooldown > 0f)
        {
            LastEvent = $"Feint ready in {Mathf.CeilToInt(feintCooldown)}s";
            return;
        }
        feintLeft = FeintSeconds;
        feintCooldown = FeintCooldown;
        Notify(SfxType.Tag);
        LastEvent = "FEINT! The defenders bite.";
    }

    // Human input: during your formation pick, stop the clock. Two per match.
    public bool CallTimeout()
    {
        if (Phase != MatchPhase.Formation || TimeoutCalled || TimeoutsLeft <= 0) return false;
        TimeoutsLeft--;
        TimeoutCalled = true;
        Instruction = "TIMEOUT. Take your time. Pick your defence.";
        LastEvent = $"Timeout called. {TimeoutsLeft} left.";
        return true;
    }

    // Human input: during your formation pick, bring a fresh defender on in place of your defender.
    public bool SubstituteDefender(PlayerData incoming)
    {
        if (Phase != MatchPhase.Formation || SubsLeft <= 0 || incoming == null) return false;
        SubsLeft--;
        humanTackleChance = 0.5f + 0.04f * incoming.Defence;
        LastEvent = $"SUB: {incoming.Name} comes on to defend. {SubsLeft} subs left.";
        return true;
    }

    // Human input: try to tackle the raider while defending.
    public void PressTackle()
    {
        if (Phase != MatchPhase.TheirRaid || humanDefender == null || humanDefender.Out) return;
        if (!InContact(raider, humanDefender, TackleRange * 1.5f))
        {
            LastEvent = "Too far to tackle";
            return;
        }
        if (Random.value < humanTackleChance * FormationTackle) Caught("Great tackle!");
        else LastEvent = "Missed the tackle!";
    }

    // Text for the match report screen.
    public string ReportText()
    {
        string bestPlayer = yourTags > 0 ? RaiderName : "nobody this time";
        return
            $"Your raids: {yourRaids}\n" +
            $"Raid points: {yourRaidPoints}    Tags: {yourTags}    Chain tags: {yourChainTags}\n" +
            $"Their raids stopped: {theirRaidsStopped}\n" +
            $"All-outs: {allOuts}    Bonus line points: {bonusPoints}\n\n" +
            $"Player of the match: {bestPlayer}";
    }

    // Read once by Game: true when the last moment is worth a slow-motion replay.
    public bool TakeReplayFlag()
    {
        bool v = replayPending;
        replayPending = false;
        return v;
    }

    void Notify(SfxType type) => OnEvent?.Invoke(type);

    // Before each of your defences: pick how the side lines up.
    void BeginFormation()
    {
        Phase = MatchPhase.Formation;
        formationLeft = FormationTime;
        TimeoutCalled = false;
        Instruction = "Pick your defence: 1 WIDE, 2 BALANCED or 3 TIGHT.";
        LastEvent = "";
    }

    public void ChooseFormation(DefenceFormation f)
    {
        if (Phase != MatchPhase.Formation) return;
        formation = f;
        StartRaid(false);
    }

    public DefenceFormation Formation => formation;

    public int RaidPoints => yourRaidPoints;

    // Where your four defenders stand for a formation: their Z positions.
    public float[] FormationZs(DefenceFormation f)
    {
        float spacing = f == DefenceFormation.Wide ? 2.6f : f == DefenceFormation.Tight ? 1.5f : 2f;
        var zs = new float[4];
        for (int i = 0; i < 4; i++) zs[i] = (i - 1.5f) * spacing;
        return zs;
    }

    // Spacing between your defenders on the line.
    float FormationSpacing =>
        formation == DefenceFormation.Wide ? 2.6f : formation == DefenceFormation.Tight ? 1.5f : 2f;

    // Your defence moves and tackles differently depending on the formation.
    float FormationChase =>
        formation == DefenceFormation.Wide ? 0.8f : formation == DefenceFormation.Tight ? 1.2f : 1f;

    float FormationTackle =>
        formation == DefenceFormation.Wide ? 0.8f : formation == DefenceFormation.Tight ? 1.25f : 1f;

    void StartCountdown()
    {
        Phase = MatchPhase.Countdown;
        countdown = 1.5f;
        Instruction = raidsPlayed % 2 == 0 ? "Get ready. Your raid next." : "Get ready. Their raid next.";
    }

    void StartRaid(bool youRaid)
    {
        dir = youRaid ? 1f : -1f;
        Player[] raidTeam = youRaid ? yours : theirs;
        Player[] defTeam = youRaid ? theirs : yours;

        Arrange(raidTeam, true);
        Arrange(defTeam, false);

        raider = raidTeam[0];
        defenders = defTeam;
        raiderIsHuman = youRaid;
        humanDefender = youRaid ? null : yours[1];

        u = -Baseline;
        outbound = true;
        tagged = 0;
        pendingChains = 0;
        chainWindow = 0f;
        feintLeft = 0f;
        revivalUsed = InShootout; // no revivals in the tie-break
        holdLeft = 0f;
        doOrDie = emptyStreak[youRaid ? 0 : 1] >= 2;
        RaidTimeLeft = raidSeconds;
        aiRetarget = 0f;
        LastEvent = "";

        Phase = youRaid ? MatchPhase.YourRaid : MatchPhase.TheirRaid;
        Instruction = youRaid
            ? $"RAID: {RaiderName}. Steer LEFT/RIGHT, TAG a defender, then get back!"
            : "DEFEND: steer LEFT/RIGHT, press TACKLE when the raider is close!";

        Notify(SfxType.Whistle);
    }

    void Arrange(Player[] team, bool raidingSide)
    {
        for (int i = 0; i < team.Length; i++)
        {
            float spacing = team == yours ? FormationSpacing : 2f;
            float z = raidingSide ? -3f + i * 2f : (i - 1.5f) * spacing;
            Vector3 pos = raidingSide
                ? new Vector3(dir * (-Baseline + (i == 0 ? 0f : 1.5f)), 0f, i == 0 ? 0f : z)
                : new Vector3(dir * DefenceLine, 0f, z);
            team[i].Reset(pos);
        }
    }

    void UpdateRaid(float dt)
    {
        RaidTimeLeft -= dt;
        if (chainWindow > 0f) chainWindow -= dt;
        if (feintLeft > 0f) feintLeft -= dt;
        if (feintCooldown > 0f) feintCooldown -= dt;
        if (RaidTimeLeft <= 0f)
        {
            EndRaid(false, "Time up!");
            return;
        }

        // A caught raider is held for a moment; the defence only scores if they are caught again.
        if (holdLeft > 0f)
        {
            holdLeft -= dt;
            if (holdLeft <= 0f) LastEvent = "REVIVED! The raider is back on the court.";
            return;
        }

        // Raider runs out to the baseline and back.
        float step = raiderSpeed * dt;
        if (outbound)
        {
            u += step;
            if (u >= Baseline)
            {
                u = Baseline;
                outbound = false;
            }
        }
        else
        {
            u -= step;
            if (u <= -Baseline)
            {
                EndRaid(true, "");
                return;
            }
        }

        // Raider steering: human uses input, AI picks a defender's lane.
        float z = raider.Z;
        if (raiderIsHuman)
        {
            z += LaneInput * SteerSpeed * dt;
        }
        else
        {
            aiRetarget -= dt;
            if (aiRetarget <= 0f)
            {
                aiRetarget = 1f;
                aiTargetZ = NearestOpenDefenderZ(z);
            }
            z = Mathf.MoveTowards(z, aiTargetZ, SteerSpeed * 0.8f * dt);
        }
        z = Mathf.Clamp(z, -ZLimit, ZLimit);
        raider.Position = new Vector3(dir * u, 0f, z);

        // Human-controlled defender.
        if (humanDefender != null && !humanDefender.Out)
        {
            float hz = humanDefender.Z + LaneInput * SteerSpeed * 1.2f * dt;
            humanDefender.Position = new Vector3(humanDefender.X, 0f, Mathf.Clamp(hz, -ZLimit, ZLimit));
        }

        // AI defenders chase the raider.
        foreach (Player d in defenders)
        {
            if (d.Out || d == humanDefender) continue;
            float defenceChase = raiderIsHuman ? 1f : FormationChase;
            float chase = DefenderSpeed * defenceChase * (feintLeft > 0f ? FeintChaseFactor : 1f) * dt;
            d.Position = new Vector3(d.X, 0f, Mathf.MoveTowards(d.Z, raider.Z, chase));
        }

        // AI raider touches defenders automatically.
        if (!raiderIsHuman)
        {
            foreach (Player d in defenders)
            {
                if (!d.Out && InContact(raider, d, tagRange) && Random.value < AiTagChancePerSecond * dt)
                    TagDefender(d);
            }
        }

        // AI defenders can tackle; the human defender uses the TACKLE button.
        for (int i = 0; i < defenders.Length; i++)
        {
            Player d = defenders[i];
            if (d.Out || d == humanDefender) continue;
            float rate = AiTackleRatePerSecond * Difficulty * tackleResistance;
            if (raiderIsHuman && i == weakDefender) rate *= WeakDefenderTackleFactor;
            if (feintLeft > 0f) rate *= FeintTackleFactor;
            if (!raiderIsHuman) rate *= FormationTackle;
            if (InContact(raider, d, TackleRange) && Random.value < rate * dt)
            {
                Caught("Tackled!");
                return;
            }
        }
    }

    // A tackle on the raider. The first catch holds the raider; a second catch scores for the defence.
    void Caught(string reason)
    {
        if (holdLeft > 0f) return;
        if (Phase == MatchPhase.TheirRaid) defenceTackles++;
        if (!revivalUsed && RaidTimeLeft > 0f)
        {
            revivalUsed = true;
            holdLeft = RevivalSeconds;
            LastEvent = reason + " Held! Back in a moment.";
            Notify(SfxType.Tackle);
            return;
        }
        EndRaid(false, reason, true);
    }

    static bool InContact(Player a, Player b, float range) =>
        Mathf.Abs(a.X - b.X) < range && Mathf.Abs(a.Z - b.Z) < range;

    float NearestOpenDefenderZ(float fromZ)
    {
        float best = fromZ;
        float bestDist = float.MaxValue;
        foreach (Player d in defenders)
        {
            if (d.Out) continue;
            float dist = Mathf.Abs(d.Z - fromZ);
            if (dist < bestDist)
            {
                bestDist = dist;
                best = d.Z;
            }
        }
        return best;
    }

    int AliveDefenders()
    {
        int n = 0;
        foreach (Player d in defenders)
            if (!d.Out) n++;
        return n;
    }

    void TagDefender(Player d)
    {
        d.MarkOut();
        tagged++;
        Notify(SfxType.Tag);

        // A tag made within the chain window of the previous tag adds one point if the raid succeeds.
        if (chainWindow > 0f)
        {
            pendingChains++;
            LastEvent = $"CHAIN TAG! {tagged} so far";
        }
        else
        {
            LastEvent = $"Tagged! {tagged} so far";
        }
        chainWindow = ChainWindow;

        bool allOut = true;
        foreach (Player p in defenders)
        {
            if (!p.Out) { allOut = false; break; }
        }
        if (allOut && !InShootout) AllOut();
    }

    // Every defender is out: the raiding side gets a bonus, and the defence comes back on court.
    void AllOut()
    {
        bool youRaid = Phase == MatchPhase.YourRaid;
        if (youRaid) YourScore += (int)AllOutBonus;
        else TheirScore += (int)AllOutBonus;

        allOuts++;
        replayPending = true;
        Notify(SfxType.Score);
        LastEvent = "ALL OUT! +2 bonus. The defence is back on court.";
        Arrange(defenders, false); // revives every defender at the defence line
    }

    void EndRaid(bool success, string reason, bool tackle = false)
    {
        bool youRaid = Phase == MatchPhase.YourRaid;

        // Do-or-die: after two empty raids in a row, a raid with no points is a failure.
        if (success && doOrDie && tagged + pendingChains == 0)
        {
            success = false;
            reason = "DO-OR-DIE: no point!";
        }
        int side = youRaid ? 0 : 1;
        if (success && tagged + pendingChains == 0) emptyStreak[side]++;
        else emptyStreak[side] = 0;

        if (youRaid)
        {
            yourRaids++;
            yourTags += tagged;
            MostTagsInRaid = Mathf.Max(MostTagsInRaid, tagged);
        }

        if (success)
        {
            int raidBonus = tagged >= 5 ? 2 : tagged >= 3 ? 1 : 0;
            string bigText = tagged >= 5 ? " MEGA RAID!" : tagged >= 3 ? " SUPER RAID!" : "";
            int points = tagged + pendingChains + raidBonus;
            if (tagged >= 3) replayPending = true;
            if (youRaid) BiggestRaid = Mathf.Max(BiggestRaid, points);
            if (youRaid)
            {
                YourScore += points;
                yourRaidPoints += points;
                yourChainTags += pendingChains;
            }
            else
            {
                TheirScore += points;
            }
            string chainText = pendingChains > 0 ? $" Chain tags +{pendingChains}!" : "";
            LastEvent = $"Raid scored {points}!{bigText}{chainText}";
            Notify(SfxType.Score);
        }
        else
        {
            int points = 1;
            bool beyondBonus = Mathf.Abs(u) >= BonusLine;
            if (beyondBonus)
            {
                points += 1;
                bonusPoints++;
            }

            // A tackle when the defence is down to three or fewer is a super tackle: one extra point.
            bool superTackle = tackle && AliveDefenders() <= SuperTackleLimit;
            if (superTackle) points += 1;

            if (youRaid) TheirScore += points;
            else YourScore += points;

            if (!youRaid) theirRaidsStopped++;

            string superText = superTackle ? " SUPER TACKLE!" : "";
            string bonusText = beyondBonus ? " Bonus line!" : "";
            LastEvent = reason + superText + bonusText + $" Defence scores {points}.";
            Notify(SfxType.Tackle);
        }

        raidsPlayed++;
        if (!InShootout && raidsPlayed == RegulationRaids && YourScore == TheirScore && raidLimit == RegulationRaids)
        {
            // Level after regulation: tie-break, five raids each, no revivals or all-outs.
            InShootout = true;
            raidLimit = RegulationRaids + 2 * ShootoutRaids;
            LastEvent = "Level after six raids. Tie-break shootout!";
            StartCountdown();
            return;
        }

        // Golden raid: if the shootout is still level when its raids run out, play on until a raid settles it.
        if (InShootout && raidsPlayed >= raidLimit && YourScore == TheirScore) raidLimit++;

        if (raidsPlayed >= raidLimit)
        {
            Phase = MatchPhase.Finished;
            Instruction = YourScore > TheirScore ? "You win the match!"
                : YourScore < TheirScore ? "You lost the match."
                : "Match drawn.";
            Notify(SfxType.Whistle);
        }
        else
        {
            StartCountdown();
        }
    }
}
