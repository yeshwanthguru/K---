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
    const int MinBonusDefenders = 3;    // bonus point needs this many defenders still on the mat (of four)

    public MatchPhase Phase { get; private set; } = MatchPhase.Countdown;
    public int YourScore { get; private set; }
    public int TheirScore { get; private set; }
    public float RaidTimeLeft { get; private set; }
    public int TimeoutsLeft { get; private set; } = MaxTimeouts;
    public int SubsLeft { get; private set; } = MaxSubs;
    public bool InShootout { get; private set; }
    public int AllOuts => allOuts;
    public int EmptyStreak => emptyStreak[0];
    public bool RevivalAvailable => !revivalUsed;
    public bool YourRaidNext => Phase == MatchPhase.Countdown && YourTurn;
    // Your raid comes on every other raid, except in survival, where they always raid.
    bool YourTurn => (raidsPlayed % 2 == 0) != startsWithTheirRaid && survivalLives == 0;
    public bool CaptainCallReady => !callUsed;
    public string PlanName => raidPlan == 1 ? "ATTACK" : raidPlan == 2 ? "SAFE" : "BALANCED";
    public string CourtName { get; private set; } = "dry";
    public bool TimeoutCalled { get; private set; } // true while a timeout holds the formation clock

    // 1 when the raid starts, 0 when breath runs out. Shown as the breath meter.
    public float BreathFraction => raidSeconds > 0f ? Mathf.Clamp01(RaidTimeLeft / raidSeconds) : 0f;

    // Personal-best inputs for the record book (your raids only).
    public int BiggestRaid { get; private set; }
    public int MostTagsInRaid { get; private set; }
    public int ChainTags => yourChainTags;
    public int Tags => yourTags;
    public int RaidsStopped => theirRaidsStopped;
    public bool Survival => survivalLives > 0;
    public int LivesLeft => survivalLives > 0 ? Mathf.Max(0, survivalLives - TheirScore) : 0;
    public bool CanUndo => undoLeft > 0f && Phase == MatchPhase.TheirRaid;
    public float RaiderX => raider != null ? raider.X : 0f;
    public string WeatherName { get; private set; } = "clear";
    public int DefenceTackles => defenceTackles;
    public bool TossOpen => tossOpen;
    public bool HalfTimeTalkOpen => halfTimeTalkOpen;
    public bool SubSuggested => missStreak >= 2;
    public int TagsThisRaid => tagged;
    public int Turnovers => turnovers;
    public int RoarLevel => Mathf.Min(roar, 5);
    public int Momentum
    {
        get
        {
            int m = 0;
            for (int i = 0; i < recentCount; i++) m += recentResults[i];
            return m;
        }
    }
    public string MomentumText => Momentum > 0 ? "Momentum +" + Momentum : Momentum < 0 ? "Momentum " + Momentum : "Momentum even";
    // Match stars: a win, a win by five or more, and eight or more tags by your raiders.
    public int Stars => (YourScore > TheirScore ? 1 : 0) + (YourScore - TheirScore >= 5 ? 1 : 0) + (yourTags >= 8 ? 1 : 0);
    public string RaiderGrade => yourTags >= 5 ? "A" : yourTags >= 3 ? "B" : yourTags >= 1 ? "C" : "D";
    public string Instruction { get; private set; } = "";
    public string LastEvent { get; private set; } = "";
    public float LaneInput { get; set; }

    // Called with a sound to play. Game connects this to the Sfx class.
    public System.Action<SfxType> OnEvent;

    public string RaiderName { get; private set; }
    public string OpponentName { get; }
    public float Difficulty { get; }

    float raiderSpeed;
    float raidSeconds;
    float tagRange;
    float humanTackleChance;
    int raidLimit;          // raids in this match: six, plus the tie-break if level
    bool timeoutBoost;      // a timeout gives the next defence a tackle boost
    bool halfTimeDone;
    bool foulCalled;        // a defender stepped out this raid; one foul per raid
    bool captainCall;       // this raid's points are doubled
    bool callUsed;          // the captain's call is once per match
    int raidPlan;           // 0 balanced, 1 attack, 2 safe; set in your huddle
    float courtFactor = 1f; // raider speed on this court
    float windSteer = 1f;   // raider steering in the wind
    float homeBonus;        // home crowd bonus to your tackling
    int survivalLives;      // survival: the match ends when they score this many points
    float undoLeft;         // time left to take back a formation pick
    DefenceFormation undoFrom;
    bool tossOpen;              // the coin toss is waiting for a call; the clock is frozen
    bool startsWithTheirRaid;   // you lost the toss, so they raid first
    bool halfTimeTalkOpen;      // the half-time talk is waiting for a pick
    int captainPlan;            // the plan each of your raids returns to (0 balanced, 1 attack, 2 safe)
    int missStreak;             // defence tackles missed in a row
    int yourScoreStreak;        // your raids that scored in a row
    int theirStopStreak;        // their raids you stopped in a row
    bool rivalTight;            // the rival switched to a tight defence
    bool rivalAdapt;            // the rival's next raid is more aggressive
    bool adaptThisRaid;
    bool ankleSuccess;          // this raid's ankle hold landed: one extra defence point
    int feintsThisRaid;
    bool tripleFeint;           // three feints in one raid: one bonus point
    int turnovers;              // your raids that did not score
    int roar;                   // your scoring raids and their stops, in a row
    readonly int[] recentResults = new int[3]; // +1 good for you, -1 bad, the last three raids
    int resultIndex;
    int recentCount;
    bool dummy;                 // practice: the defence does not chase or tackle
    Color kitColour;
    float lastTint = -1f;
    float feintWindow;      // time left to press FEINT again for a double feint
    float humanTackleBase;  // your defender's tackle chance before any fatigue
    float tackleResistance;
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
        raidSeconds = (20f + 2f * raiderData.Breath) * Settings.RaidPaceFactor;             // 26 to 40 seconds per raid
        tagRange = 1.2f + 0.05f * raiderData.Raid;              // wider reach for better raiders
        tackleResistance = Mathf.Max(0.3f, 1f - 0.05f * raiderData.Strength); // strong raiders are harder to hold
        humanTackleChance = 0.5f + 0.04f * defenderData.Defence; // better defenders tackle more often
        humanTackleBase = humanTackleChance;
        kitColour = Settings.KitColor;

        for (int i = 0; i < 4; i++)
        {
            yours[i] = new Player("You " + i, Settings.KitColor);
            theirs[i] = new Player("Rival " + i, Settings.RivalColor);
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
        if (undoLeft > 0f) undoLeft -= dt;
        if (Phase == MatchPhase.Countdown)
        {
            if (tossOpen) return;
            countdown -= dt;
            if (countdown <= 0f)
            {
                halfTimeTalkOpen = false;
                if (YourTurn) StartRaid(true);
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
        if (feintLeft > 0f && feintWindow > 0f)
        {
            feintLeft = FeintSeconds * 2f;
            feintWindow = 0f;
            LastEvent = "DOUBLE FEINT! The defence is off balance.";
            return;
        }
        if (feintCooldown > 0f)
        {
            LastEvent = $"Feint ready in {Mathf.CeilToInt(feintCooldown)}s";
            return;
        }
        feintLeft = FeintSeconds;
        feintWindow = 0.6f;
        feintCooldown = FeintCooldown;
        feintsThisRaid++;
        if (feintsThisRaid == 3) tripleFeint = true;
        Notify(SfxType.Tag);
        LastEvent = feintsThisRaid == 3 ? "THREE FEINTS! Bonus point ready." : "FEINT! The defenders bite.";
    }

    // Human input: during your formation pick, stop the clock. Two per match.
    public bool CallTimeout()
    {
        if (Phase != MatchPhase.Formation || TimeoutCalled || TimeoutsLeft <= 0) return false;
        TimeoutsLeft--;
        TimeoutCalled = true;
        timeoutBoost = true;
        Instruction = "TIMEOUT. Take your time. Pick your defence.";
        LastEvent = $"Timeout called. {TimeoutsLeft} left.";
        return true;
    }

    // Human input: during your formation pick, bring a fresh defender on in place of your defender.
    public bool SubstituteDefender(PlayerData incoming)
    {
        if (Phase != MatchPhase.Formation || incoming == null) return false;
        bool free = SubSuggested;          // two misses in a row: the coach's sub costs nothing
        if (!free && SubsLeft <= 0) return false;
        if (free) missStreak = 0;
        else SubsLeft--;
        humanTackleBase = humanTackleChance = 0.5f + 0.04f * incoming.Defence + homeBonus;
        LastEvent = free ? $"Coach's sub: {incoming.Name} on, free of charge. {SubsLeft} subs left." : $"SUB: {incoming.Name} comes on to defend. {SubsLeft} subs left.";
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
        float chance = humanTackleChance * FormationTackle * (timeoutBoost ? 1.2f : 1f);
        if (MatchRandom.value < chance)
        {
            humanTackleChance = Mathf.Max(humanTackleBase * 0.7f, humanTackleChance - 0.03f); // tired after each catch
            missStreak = 0;
            Caught("Great tackle!");
        }
        else
        {
            missStreak++;
            LastEvent = missStreak >= 2 ? "Missed again! Your coach can send a sub for free." : "Missed the tackle!";
        }
    }

    // Ankle hold: a risky tackle, harder to land. A landed hold earns one extra point; a missed hold gives the raider one.
    public void PressAnkleHold()
    {
        if (Phase != MatchPhase.TheirRaid || humanDefender == null || humanDefender.Out || holdLeft > 0f) return;
        if (!InContact(raider, humanDefender, TackleRange * 1.5f))
        {
            LastEvent = "Too far for an ankle hold";
            return;
        }
        float chance = Mathf.Clamp01(humanTackleChance * FormationTackle * 1.5f);
        if (MatchRandom.value < chance)
        {
            ankleSuccess = true;
            missStreak = 0;
            Caught("ANKLE HOLD!");
        }
        else
        {
            TheirScore++;
            missStreak++;
            LastEvent = "Ankle hold missed! The raider scores 1.";
            Notify(SfxType.Tackle);
        }
    }

    // Text for the match report screen.
    public string ReportText()
    {
        string bestPlayer = yourTags > 0 ? RaiderName : "nobody this time";
        return
            $"Your raids: {yourRaids}\n" +
            $"Raid points: {yourRaidPoints}    Tags: {yourTags}    Chain tags: {yourChainTags}\n" +
            $"Their raids stopped: {theirRaidsStopped}\n" +
            $"All-outs: {allOuts}    Bonus line points: {bonusPoints}\n" +
            $"Defence tackles: {defenceTackles}    Turnovers: {turnovers}\n" +
            $"Raider grade: {RaiderGrade}    Stars: {Stars} of 3\n\n" +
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
        Instruction = "Pick your defence: 1 WIDE, 2 BALANCED or 3 TIGHT. TIGHT tackles more but tires your defenders."
            + (SubSuggested ? " Two misses: a free coach's sub is open (S)." : "");
        LastEvent = "";
    }

    public void ChooseFormation(DefenceFormation f)
    {
        if (Phase != MatchPhase.Formation) return;
        undoFrom = formation;
        undoLeft = 1f;
        formation = f;
        if (f == DefenceFormation.Tight) humanTackleChance = Mathf.Max(humanTackleBase * 0.7f, humanTackleChance - 0.02f); // tight lines tire faster
        StartRaid(false);
    }

    // Takes back a formation pick made in the last second, while the raid has only just started.
    public bool UndoFormation()
    {
        if (!CanUndo) return false;
        formation = undoFrom;
        undoLeft = 0f;
        BeginFormation();
        LastEvent = "Formation pick undone.";
        return true;
    }

    // Survival: the match ends when they score this many points. 0 means no limit.
    public void SetSurvival(int lives) { survivalLives = lives; }

    // Time attack: the clock has run out, so the match ends now.
    public void StopClock()
    {
        if (Phase == MatchPhase.Finished) return;
        Phase = MatchPhase.Finished;
        Instruction = "Time's up!";
        Notify(SfxType.Whistle);
    }

    // Coin toss before a match: the clock waits until ChooseToss is called.
    public void OpenToss() { tossOpen = true; }

    // Call the toss (true for heads). Returns true if you won, and you raid first.
    public bool ChooseToss(bool heads)
    {
        if (!tossOpen) return false;
        tossOpen = false;
        bool result = MatchRandom.value < 0.5f;
        bool won = heads == result;
        startsWithTheirRaid = !won;
        LastEvent = $"It was {(result ? "heads" : "tails")}. " + (won ? "You won the toss: you raid first." : "They won the toss: you defend first.");
        StartCountdown();
        return won;
    }

    // Half-time talk, once per match: 0 hit harder, 1 fresh legs, 2 feint now, 3 keep calm.
    public bool ChooseTalk(int pick)
    {
        if (!halfTimeTalkOpen || Phase != MatchPhase.Countdown) return false;
        halfTimeTalkOpen = false;
        switch (pick)
        {
            case 0:
                humanTackleBase += 0.05f;
                humanTackleChance += 0.05f;
                LastEvent = "Talk: hit harder. Your defence tackles better.";
                break;
            case 1:
                humanTackleChance = humanTackleBase;
                LastEvent = "Talk: fresh legs. Your defenders are no longer tired.";
                break;
            case 2:
                feintCooldown = 0f;
                LastEvent = "Talk: feint now. A feint is ready at once.";
                break;
            default:
                LastEvent = "Talk: keep calm. Steady as you go.";
                break;
        }
        return true;
    }

    // Captain style: calm starts each of your raids on SAFE, fiery on ATTACK.
    public void SetCaptainStyle(bool fiery)
    {
        captainPlan = fiery ? 1 : 2;
        raidPlan = captainPlan;
    }

    // Practice: the defence stands still and does not tackle.
    public void SetDummy(bool on) { dummy = on; }

    public DefenceFormation Formation => formation;

    // Sets the court before the match starts. Wet or muddy courts slow the raiders.
    public void SetCourt(string name, float factor)
    {
        CourtName = name;
        courtFactor = factor;
    }

    // Home crowd: your defence tackles a little better on home ground.
    public void SetHomeAdvantage(float bonus)
    {
        homeBonus = bonus;
        humanTackleBase += bonus;
        humanTackleChance += bonus;
    }

    // Weather: wind slows your raider's steering a little.
    public void SetWeather(string name, float steer)
    {
        WeatherName = name;
        windSteer = steer;
    }

    // Huddle before your raid: cycle the plan (balanced, attack, safe).
    public void CyclePlan()
    {
        if (YourRaidNext) raidPlan = (raidPlan + 1) % 3;
    }

    // Huddle before your raid: bring a fresh player on to raid. Uses one of the two subs.
    public bool SubstituteRaider(PlayerData incoming)
    {
        if (!YourRaidNext || SubsLeft <= 0 || incoming == null) return false;
        SubsLeft--;
        raiderSpeed = 3.0f + 0.25f * incoming.Speed;
        raidSeconds = (20f + 2f * incoming.Breath) * Settings.RaidPaceFactor;
        tagRange = 1.2f + 0.05f * incoming.Raid;
        tackleResistance = Mathf.Max(0.3f, 1f - 0.05f * incoming.Strength);
        RaiderName = incoming.Name;
        LastEvent = $"SUB: {incoming.Name} comes on to raid. {SubsLeft} subs left.";
        return true;
    }

    // Once per match, while raiding: this raid's points are doubled.
    public bool CallCaptain()
    {
        if (Phase != MatchPhase.YourRaid || callUsed) return false;
        callUsed = true;
        captainCall = true;
        LastEvent = "CAPTAIN'S CALL! Points doubled this raid.";
        return true;
    }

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
        if (!halfTimeDone && raidsPlayed == RegulationRaids / 2 && raidLimit == RegulationRaids)
        {
            halfTimeDone = true;
            halfTimeTalkOpen = true;
            countdown = 8f;
            Instruction = "HALF TIME. Drinks, a talk, and a fresh plan.";
            return;
        }
        // Before your own raid there is a longer huddle: time for a sub, a plan or the captain's call.
        countdown = YourTurn ? 4f : 1.5f;
        Instruction = YourTurn ? "Get ready. Your raid next." : "Get ready. Their raid next.";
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
        foulCalled = false;
        captainCall = false;
        feintsThisRaid = 0;
        tripleFeint = false;
        ankleSuccess = false;
        adaptThisRaid = !youRaid && rivalAdapt;
        rivalAdapt = false;
        lastTint = -1f;
        revivalUsed = InShootout; // no revivals in the tie-break
        holdLeft = 0f;
        doOrDie = emptyStreak[youRaid ? 0 : 1] >= 2;
        RaidTimeLeft = raidSeconds;
        aiRetarget = 0f;
        LastEvent = adaptThisRaid ? "The rival adapts: a more aggressive raid!" : "";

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
            float spacing = team == yours ? FormationSpacing : (rivalTight ? 1.5f : 2f);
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
        if (feintWindow > 0f) feintWindow -= dt;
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
        float fatigue = BreathFraction < 0.4f ? 0.85f : 1f; // tired raiders slow down late in the raid
        float planSpeed = raiderIsHuman && raidPlan == 1 ? 1.1f : 1f;
        float step = raiderSpeed * courtFactor * fatigue * planSpeed * dt;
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
            z += LaneInput * SteerSpeed * windSteer * dt;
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
        if (raiderIsHuman && Mathf.Abs(z) >= ZLimit)
        {
            EndRaid(false, "OUT OF BOUNDS!");
            return;
        }
        z = Mathf.Clamp(z, -ZLimit, ZLimit);
        raider.Position = new Vector3(dir * u, 0f, z);

        // Human-controlled defender.
        if (humanDefender != null && !humanDefender.Out)
        {
            float hz = humanDefender.Z + LaneInput * SteerSpeed * 1.2f * dt;
            if (!raiderIsHuman && !foulCalled && Mathf.Abs(hz) >= ZLimit)
            {
                foulCalled = true;
                TheirScore++;
                LastEvent = "Defender stepped out! +1 to the raiders.";
                Notify(SfxType.Whistle);
            }
            humanDefender.Position = new Vector3(humanDefender.X, 0f, Mathf.Clamp(hz, -ZLimit, ZLimit));
            // The defender's kit fades toward red as they tire.
            float tired = Mathf.Clamp01((humanTackleBase - humanTackleChance) / Mathf.Max(0.01f, humanTackleBase * 0.3f));
            if (Mathf.Abs(tired - lastTint) > 0.1f)
            {
                lastTint = tired;
                humanDefender.Tint(Color.Lerp(kitColour, new Color(0.9f, 0.25f, 0.1f), tired));
            }
        }

        // AI defenders chase the raider.
        foreach (Player d in defenders)
        {
            if (d.Out || d == humanDefender || dummy) continue;
            float defenceChase = raiderIsHuman ? 1f : FormationChase;
            float chase = DefenderSpeed * defenceChase * (feintLeft > 0f ? FeintChaseFactor : 1f) * dt;
            d.Position = new Vector3(d.X, 0f, Mathf.MoveTowards(d.Z, raider.Z, chase));
        }

        // AI raider touches defenders automatically.
        if (!raiderIsHuman)
        {
            foreach (Player d in defenders)
            {
                if (!d.Out && InContact(raider, d, tagRange) && MatchRandom.value < AiTagChancePerSecond * (adaptThisRaid ? 1.5f : 1f) * dt)
                    TagDefender(d);
            }
        }

        // AI defenders can tackle; the human defender uses the TACKLE button.
        for (int i = 0; i < defenders.Length; i++)
        {
            Player d = defenders[i];
            if (d.Out || d == humanDefender || dummy) continue;
            float rate = AiTackleRatePerSecond * Difficulty * tackleResistance;
            if (raiderIsHuman && i == weakDefender) rate *= WeakDefenderTackleFactor;
            if (feintLeft > 0f) rate *= FeintTackleFactor;
            if (!raiderIsHuman) rate *= FormationTackle;
            if (raiderIsHuman) rate *= raidPlan == 1 ? 1.15f : raidPlan == 2 ? 0.85f : 1f;
            if (raiderIsHuman && rivalTight) rate *= 1.2f;
            if (InContact(raider, d, TackleRange) && MatchRandom.value < rate * dt)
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
        timeoutBoost = false;
        if (youRaid) raidPlan = captainPlan;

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
            int points = (tagged + pendingChains + raidBonus + (tripleFeint && youRaid ? 1 : 0)) * (captainCall && youRaid ? 2 : 1);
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
            bool beyondBonus = Mathf.Abs(u) >= BonusLine && AliveDefenders() >= MinBonusDefenders;
            if (beyondBonus)
            {
                points += 1;
                bonusPoints++;
            }

            // A tackle when the defence is down to three or fewer is a super tackle: one extra point.
            bool superTackle = tackle && AliveDefenders() <= SuperTackleLimit;
            if (superTackle) points += 1;
            if (ankleSuccess && !youRaid) points += 1;

            if (youRaid) TheirScore += points;
            else YourScore += points;

            if (!youRaid) theirRaidsStopped++;

            string superText = superTackle ? " SUPER TACKLE!" : "";
            bool lastDitch = tackle && !youRaid && raidsPlayed + 1 >= raidLimit && YourScore >= TheirScore;
            string heroText = lastDitch ? " HERO TACKLE!" : "";
            if (lastDitch) Notify(SfxType.Score);
            string bonusText = beyondBonus ? " Bonus line!" : "";
            LastEvent = reason + superText + heroText + bonusText + $" Defence scores {points}.";
            Notify(SfxType.Tackle);
        }

        // Momentum, roar, turnovers and the rival's habits.
        bool good = youRaid ? success : !success;
        recentResults[resultIndex] = good ? 1 : -1;
        resultIndex = (resultIndex + 1) % recentResults.Length;
        recentCount = Mathf.Min(recentCount + 1, recentResults.Length);
        roar = good ? roar + 1 : 0;
        if (youRaid && !success) turnovers++;
        if (youRaid)
        {
            yourScoreStreak = success ? yourScoreStreak + 1 : 0;
            if (!success) rivalTight = false;
            else if (yourScoreStreak >= 3 && !rivalTight)
            {
                rivalTight = true;
                LastEvent += " The rival switches to a tight defence!";
            }
        }
        else
        {
            theirStopStreak = success ? 0 : theirStopStreak + 1;
            if (theirStopStreak >= 3)
            {
                rivalAdapt = true;
                theirStopStreak = 0;
            }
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

        // The last raid of a level match is worth a slow-motion replay.
        if (raidsPlayed == raidLimit - 1 && YourScore == TheirScore) replayPending = true;
        if (raidsPlayed >= raidLimit || (Survival && TheirScore >= survivalLives))
        {
            Phase = MatchPhase.Finished;
            Instruction = Survival ? $"Out! You stopped {theirRaidsStopped} raids." : YourScore > TheirScore ? "You win the match!"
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
