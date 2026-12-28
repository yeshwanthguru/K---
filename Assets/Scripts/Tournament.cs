using System.Collections.Generic;
using UnityEngine;

// A team with a random manager and coach. Public fields so JsonUtility can save it.
[System.Serializable]
public class Team
{
    public string Name;
    public string City;
    public string Manager;
    public string Coach;
    public string Captain; // the rival captain, who gets his own line in the briefing
    public int Strength; // 1 (weak) to 5 (strong)

    public static Team Create(string city, int strength)
    {
        return new Team
        {
            City = city,
            Name = city + " " + TNData.RandomMascot() + " KC",
            Manager = TNData.RandomPersonName(),
            Coach = TNData.RandomPersonName(),
            Captain = TNData.RandomPersonName(),
            Strength = strength
        };
    }
}

[System.Serializable]
public class MatchRecord
{
    public string OpponentName;
    public string OpponentCity;
    public bool Won;
    public int Yours;
    public int Theirs;
}

// A match the player is not in. Team numbers: 0 is the player's team, 1 to 4 are the opponents.
[System.Serializable]
public class AiResult
{
    public int A;
    public int B;
    public int ScoreA;
    public int ScoreB;

    public int Winner => ScoreA > ScoreB ? A : B;
}

// The player's season: a five-team league (each team plays four matches), then a semi-final and a final.
// The top four in the league go through: 1st v 4th and 2nd v 3rd. Results between the other teams are
// simulated once, when the season starts, and saved with the career.
[System.Serializable]
public class Tournament
{
    public const int LeagueMatches = 4;
    public const int TotalMatches = 6; // 4 league + semi-final + final
    public const int SquadSize = 7;
    public const int Starters = 4;
    public const float InjuryChance = 0.08f; // chance that a player who played is hurt

    const int SemiStage = 4;
    const int FinalStage = 5;
    const int DerbyStage = 2; // the third league match is the derby

    [SerializeField] string playerName;
    [SerializeField] string village;
    [SerializeField] Team home;
    [SerializeField] List<Team> opponents = new List<Team>();
    [SerializeField] List<MatchRecord> records = new List<MatchRecord>();
    [SerializeField] List<AiResult> leagueAi = new List<AiResult>();
    [SerializeField] bool hasOtherSemi;
    [SerializeField] AiResult otherSemi;
    [SerializeField] bool eliminated;
    [SerializeField] List<PlayerData> squad = new List<PlayerData>();
    [SerializeField] int captain;
    [SerializeField] int trainingPoints;
    [SerializeField] int morale = 50; // 0 to 100; up after a win, down after a loss
    [SerializeField] int saveVersion;     // which save format this career was written in (see SaveSystem)
    [SerializeField] int wins;
    [SerializeField] int losses;
    [SerializeField] bool champion;
    [SerializeField] int money = 1000; // rupees; village events raise or lower it
    [SerializeField] string lastNews = "";
    [SerializeField] int tier; // 0 village cup, 1 district cup, 2 state cup
    [SerializeField] int fans = 50;       // 0 to 100; up after a win, down after a loss
    [SerializeField] int seasonGoal = -1; // 0 top two, 1 three wins, 2 reach the final
    [SerializeField] bool goalDecided;
    [SerializeField] string goalNote = "";
    [SerializeField] int sponsorPay;      // paid if the next match is won, then the deal lapses
    [SerializeField] int sponsorValue;    // the deal's value, used to set the renewal
    [SerializeField] int sponsorSeasonsLeft; // seasons the deal can still renew for
    [SerializeField] string rivalCaptain = ""; // the rival captain's name, carried over between seasons
    [SerializeField] bool mentorUsed;     // one retire-and-mentor per season
    [SerializeField] bool physio;         // a physio is on staff: injuries heal faster, costs Rs 20 a match
    [SerializeField] int stadiumLevel;    // 0 to 2: bigger home gates
    [SerializeField] int coachTrust;      // -3 to 3: up after wins, down after losses
    [SerializeField] List<string> headlines = new List<string>();
    [SerializeField] int seasonIncome;    // this season's money in
    [SerializeField] int seasonWages;     // this season's wages
    [SerializeField] int seasonTravel;    // this season's away trips
    [SerializeField] int seasonSpend;     // this season's purchases and physio

    public Tournament() { } // needed by JsonUtility

    public Tournament(string playerName, string village, string homeCity, int tier = 0)
    {
        this.playerName = playerName;
        this.tier = tier;
        this.village = village;
        home = Team.Create(homeCity, 3);

        var cities = new List<string>(TNData.Cities);
        cities.Remove(homeCity);
        Shuffle(cities);

        for (int i = 0; i < LeagueMatches; i++)
            opponents.Add(Team.Create(cities[i], Random.Range(1, 6)));

        // Weakest first, so the toughest league opponent is the last one the player faces.
        opponents.Sort((a, b) => a.Strength.CompareTo(b.Strength));

        // The matches between the four opponents, played out now so the league table is complete.
        for (int a = 1; a <= LeagueMatches; a++)
            for (int b = a + 1; b <= LeagueMatches; b++)
                leagueAi.Add(Play(a, b));

        seasonGoal = Random.Range(0, 3);
        for (int i = 0; i < SquadSize; i++)
            squad.Add(PlayerData.Create());
    }

    public string PlayerName => playerName;
    public string Village => village;
    public Team Home => home;
    public int Wins => wins;
    public int SaveVersion => saveVersion;
    public void SetSaveVersion(int v) => saveVersion = v;

    // Brings an older save up to date. Players from before contracts had no contract set, so they get two seasons.
    public void Migrate()
    {
        foreach (PlayerData p in squad)
        {
            if (p.Contract <= 0) p.Contract = 2;
            if (p.Age <= 0) p.Age = 24; // saves from before ages existed
        }
        saveVersion = SaveSystem.CurrentVersion;
    }
    public int Losses => losses;
    public bool Champion => champion;
    public bool Eliminated => eliminated;

    public IReadOnlyList<PlayerData> Squad => squad;
    public int Captain => captain;
    public int TrainingPoints => trainingPoints;
    public int Morale => morale;
    public int Money => money;
    public int Fans => fans;
    public bool HasPhysio => physio;
    public int StadiumLevel => stadiumLevel;
    // Dressing-room chemistry: the squad's average mood, -2 to 2.
    public int Chemistry
    {
        get
        {
            int total = 0;
            foreach (PlayerData p in squad) total += p.Mood;
            return total / Mathf.Max(1, squad.Count);
        }
    }
    public string FanMood => fans >= 75 ? "packed stands" : fans >= 50 ? "happy crowd" : fans >= 25 ? "lukewarm crowd" : "sulking crowd";
    public IReadOnlyList<string> Headlines => headlines;
    public string BudgetText =>
        $"Budget this season: in Rs {seasonIncome}, out Rs {seasonWages + seasonTravel + seasonSpend} " +
        $"(wages Rs {seasonWages}, travel Rs {seasonTravel}, purchases and physio Rs {seasonSpend})";
    public string CoachAdvice =>
        coachTrust >= 2 ? "Coach: we are in form. Trust the plan and go ATTACK." :
        coachTrust <= -2 ? "Coach: back to basics. Play SAFE and defend tight." :
        "Coach: stay focused, one raid at a time.";
    // Wages come out of the money after every match: a little per player, more for the stronger ones.
    public int WageBill
    {
        get
        {
            int total = 0;
            foreach (PlayerData p in squad) total += 5 + p.Total / 5;
            return total;
        }
    }
    public bool IsHome => Stage < LeagueMatches && Stage % 2 == 0;
    public float HomeBonus => IsHome ? 0.02f + 0.02f * tier : 0f;
    public bool IsDerby => Stage == DerbyStage && !Finished;
    public string SponsorText => sponsorPay > 0 ? $"Sponsor deal: Rs {sponsorPay} if you win the next match." : "";
    public string GoalText =>
        seasonGoal < 0 ? "" :
        "Season goal: " + (seasonGoal == 0 ? "finish in the top two of the league" : seasonGoal == 1 ? "win at least three league matches" : "reach the final")
        + (goalDecided ? " (" + goalNote + ")" : " (Rs 300 bonus)");
    public string LastNews => lastNews;
    public void AddMoney(int amount) => money = Mathf.Max(0, money + amount);
    public void AddMorale(int amount) => morale = Mathf.Clamp(morale + amount, 0, 100);
    public void AddTraining(int amount) => trainingPoints += amount;
    public void AddFans(int amount) => fans = Mathf.Clamp(fans + amount, 0, 100);
    public void SetSponsor(int amount)
    {
        if (amount <= 0) return;
        sponsorPay = amount;
        sponsorValue = amount;
        sponsorSeasonsLeft = 2; // a sponsor deal lasts two seasons, then it can renew
    }

    // Higher morale makes the opposition tackle less often, lower morale makes them tackle more.
    public float MoraleFactor => 1.2f - 0.4f * morale / 100f;
    // Fit players who are not on court: the substitutes for a match.
    public List<PlayerData> FitBench()
    {
        List<PlayerData> onCourt = Lineup();
        var bench = new List<PlayerData>();
        foreach (PlayerData p in squad)
            if (!onCourt.Contains(p) && !p.Injured) bench.Add(p);
        return bench;
    }

    public PlayerData Raider => Lineup()[captain];
    // A physio session shortens every injury by this many matches.
    public void HealInjuries(int n)
    {
        foreach (PlayerData p in squad)
            if (p.InjuredMatches > 0) p.InjuredMatches = Mathf.Max(0, p.InjuredMatches - n);
    }

    // True if the player's team beat this team in a league match this season.
    public bool BeatTeamBefore(Team o)
    {
        foreach (MatchRecord r in records)
            if (r.OpponentName == o.Name && r.Won) return true;
        return false;
    }

    // Village academy: at the start of each season the weakest bench player is replaced by a local recruit.
    public void RecruitAcademy()
    {
        int weakest = WeakestBench();
        if (weakest < 0) return;
        PlayerData rookie = PlayerData.Create();
        squad[weakest] = rookie;
        lastNews = $"Village academy: {rookie.Name} joins the squad.";
    }

    int WeakestBench()
    {
        int weakest = -1;
        for (int i = Starters; i < squad.Count; i++)
            if (weakest < 0 || squad[i].Total < squad[weakest].Total) weakest = i;
        return weakest;
    }

    // Transfer market: Rs 300 for the better of two players. The signing replaces the weakest bench player.
    public string BuyPlayer()
    {
        const int cost = 300;
        if (money < cost) return $"Not enough money. A transfer costs Rs {cost}.";
        int slot = WeakestBench();
        if (slot < 0) return "No bench spot to fill.";
        PlayerData a = PlayerData.Create();
        PlayerData b = PlayerData.Create();
        PlayerData signing = a.Total >= b.Total ? a : b;
        money -= cost;
        squad[slot] = signing;
        return $"Signed {signing.Name} for Rs {cost}. They take the weakest bench spot.";
    }

    // Retire the best veteran on the bench (total stats of 30 or more) and mentor a rookie in his place. Once a season.
    public string RetireAndMentor()
    {
        if (mentorUsed) return "You have already mentored a player this season.";
        int vet = -1;
        for (int i = Starters; i < squad.Count; i++)
            if (squad[i].Total >= 30 && (vet < 0 || squad[i].Total > squad[vet].Total)) vet = i;
        if (vet < 0) return "No veteran on the bench to retire (needs total stats of 30 or more).";
        PlayerData retiring = squad[vet];
        PlayerData rookie = PlayerData.Create();
        rookie.Mentor(retiring);
        squad[vet] = rookie;
        mentorUsed = true;
        return $"{retiring.Name} retires with a legacy of {retiring.Total} stat points. {rookie.Name} joins, with a little of their best skill.";
    }

    // Off-season signings. Rookies come free; transfers cost money. Each signing takes the weakest bench spot.
    public static int OfferCost(PlayerData p) => Mathf.Max(100, 150 + 10 * (p.Total - 25));
    public static int StadiumCost(int level) => 400 * (level + 1);

    public string SignRookie(PlayerData p)
    {
        int slot = WeakestBench();
        if (slot < 0) return "No bench spot to fill.";
        squad[slot] = p;
        return $"{p.Name} joins from the rookie draft. They take the weakest bench spot.";
    }

    public string SignOffer(PlayerData p)
    {
        int cost = OfferCost(p);
        if (money < cost) return $"Not enough money. {p.Name} costs Rs {cost}.";
        int slot = WeakestBench();
        if (slot < 0) return "No bench spot to fill.";
        money -= cost;
        seasonSpend += cost;
        squad[slot] = p;
        return $"Signed {p.Name} for Rs {cost}.";
    }

    public string HirePhysio()
    {
        if (physio) return "You already have a physio.";
        const int cost = 200;
        if (money < cost) return $"Not enough money. A physio costs Rs {cost}.";
        money -= cost;
        seasonSpend += cost;
        physio = true;
        return "Physio hired: injuries heal faster, and treatment costs Rs 20 a match.";
    }

    public string UpgradeStadium()
    {
        if (stadiumLevel >= 2) return "The stadium is at its largest.";
        int cost = StadiumCost(stadiumLevel);
        if (money < cost) return $"Not enough money. The upgrade costs Rs {cost}.";
        money -= cost;
        seasonSpend += cost;
        stadiumLevel++;
        return "Stadium upgraded: bigger home gates.";
    }

    // Prestige carry-over: the captain of a new career starts with a little extra on every stat.
    public void ApplyPrestige(int n)
    {
        if (n > 0 && squad.Count > captain) squad[captain].Gift(n);
    }

    // Season goal: checked after the league, and after the final.
    void CheckSeasonGoal()
    {
        if (seasonGoal < 0 || goalDecided) return;
        bool met;
        bool early = false;
        if (seasonGoal == 2)
        {
            if (!Finished) return;
            met = records.Count > FinalStage;
        }
        else if (seasonGoal == 1 && wins >= 3)
        {
            met = true;
            early = !LeagueOver; // three wins before the league is over: an early finish
        }
        else
        {
            if (!LeagueOver) return;
            met = seasonGoal == 0 ? PlayerRank() <= 2 : wins >= 3;
        }
        goalDecided = true;
        if (met) { money += early ? 450 : 300; AddMorale(10); }
        goalNote = met ? (early ? "met early: +Rs 450 and +10 morale" : "met: +Rs 300 and +10 morale") : "missed";
    }

    // The season summary card shown at the end of a season.
    public string SeasonCard()
    {
        int scored = 0, conceded = 0;
        foreach (MatchRecord r in records) { scored += r.Yours; conceded += r.Theirs; }
        return $"{TierName}: {wins} wins, {losses} losses. Points for {scored}, against {conceded}.\n" +
               $"Fans {fans}/100 ({FanMood}).   Money Rs {money}.\n" + GoalText +
               $"\nPlayer of the season: {Raider.Name} (level {Raider.Level}).\n" + BudgetText;
    }

    public PlayerData RaiderForMatch => Raider.Boosted();

    public int Tier => tier;
    public string TierName => tier == 0 ? "Village cup" : tier == 1 ? "District cup" : "State cup";

    // Career matches earn XP for the raider. Returns a note if the raider levelled up.
    public string AddRaiderXp(int amount)
    {
        PlayerData r = Raider;
        int before = r.Level;
        r.Xp += amount;
        if (r.Level <= before) return "";
        bool perk = Mathf.Min(2, (r.Level - 1) / 3) > Mathf.Min(2, (before - 1) / 3);
        return $"\n\n{r.Name} reached level {r.Level}!" + (perk ? " New perk: +1 raid point." : "");
    }

    // A fresh season for the same team, squad and money, at the given tier.
    public Tournament NextSeason(int nextTier)
    {
        var next = new Tournament(playerName, village, home.City, nextTier);
        next.home = home;
        next.squad = squad;
        next.captain = captain;
        next.money = money;
        next.morale = morale;
        next.trainingPoints = trainingPoints;
        next.fans = fans;
        next.physio = physio;
        next.stadiumLevel = stadiumLevel;
        next.coachTrust = coachTrust;

        // Rivalry: the strongest opponent keeps the same captain name from season to season.
        string rival = rivalCaptain != "" ? rivalCaptain : opponents[opponents.Count - 1].Captain;
        next.rivalCaptain = rival;
        next.opponents[next.opponents.Count - 1].Captain = rival;

        // Contracts: one season is up. Unhappy players leave; the rest renew for two seasons.
        var news = new System.Text.StringBuilder();
        for (int i = 0; i < next.squad.Count; i++)
        {
            PlayerData p = next.squad[i];
            p.Age++;
            p.Contract--;
            if (p.Contract > 0) continue;
            if (p.Mood < 0)
            {
                news.Append($"{p.Name} leaves when the contract ends. ");
                next.squad[i] = PlayerData.Create();
            }
            else
            {
                p.Contract = 2;
                news.Append($"{p.Name} renews for two seasons. ");
            }
        }
        // Sponsor: with fans at 50 or more, the sponsor renews at a 20 per cent rise (up to Rs 600). Otherwise it leaves.
        if (sponsorSeasonsLeft > 0)
        {
            if (fans >= 50)
            {
                next.sponsorValue = Mathf.Min(600, sponsorValue * 6 / 5);
                next.sponsorSeasonsLeft = sponsorSeasonsLeft - 1;
                next.sponsorPay = next.sponsorValue;
                news.Append($"The sponsor renews at Rs {next.sponsorValue}. ");
            }
            else news.Append("The sponsor leaves: the fans are not behind the team. ");
        }

        // Captaincy handover: a captain aged 33 or more hands the armband to the best other starter.
        if (next.squad[next.captain].Age >= 33)
        {
            int best = -1;
            for (int i = 0; i < Starters; i++)
                if (i != next.captain && (best < 0 || next.squad[i].Total > next.squad[best].Total)) best = i;
            if (best >= 0)
            {
                news.Append($"{next.squad[next.captain].Name} hands the captaincy to {next.squad[best].Name}. ");
                next.captain = best;
            }
        }
        next.lastNews = news.Length > 0 ? news.ToString().Trim() : "No contract changes.";
        return next;
    }
    public PlayerData Defender => Lineup()[(captain + 1) % Starters];

    // One line for the season archive, kept on this device.
    public string ArchiveLine() =>
        $"{TierName} {System.DateTime.Now.Year}: {wins} wins, {losses} losses, " +
        (champion ? "CHAMPIONS" : eliminated ? "knocked out" : "season over");

    // The four players on court for the next match. An injured starter is replaced by a fit bench player.
    // If no fit bench player is left, the injured player plays on.
    public List<PlayerData> Lineup()
    {
        var lineup = new List<PlayerData>();
        int bench = Starters;
        for (int i = 0; i < Starters; i++)
        {
            PlayerData p = squad[i];
            if (p.Injured)
            {
                while (bench < squad.Count && squad[bench].Injured) bench++;
                if (bench < squad.Count) p = squad[bench++];
            }
            lineup.Add(p);
        }
        return lineup;
    }

    // Saves from older versions (five-match seasons) can't be continued.
    public bool IsValid => squad.Count == SquadSize && opponents.Count == LeagueMatches && leagueAi.Count == 6;

    public int Stage => records.Count;
    public bool LeagueOver => records.Count >= LeagueMatches;
    public bool IsSemi => records.Count == SemiStage;
    public bool IsFinal => records.Count == FinalStage;
    public bool Finished => eliminated || records.Count >= TotalMatches;
    public int RoundNumber => Stage + 1;
    public string RoundLabel =>
        Stage < LeagueMatches ? $"Round {Stage + 1} of {LeagueMatches}" : IsSemi ? "Semi-final" : "Final";
    public Team CurrentOpponent => OpponentAt(Stage);
    // Form counts: a team on a winning run is pressed harder by the opposition, and the reverse.
    public float Difficulty => 0.6f + 0.15f * CurrentOpponent.Strength + 0.1f * tier + Mathf.Clamp(0.03f * (wins - losses), -0.1f, 0.1f);

    // Team number to team: 0 is the player's team.
    public Team TeamAt(int n) => n == 0 ? home : opponents[n - 1];

    // Team numbers in league order: points, then points difference, then team number.
    public List<int> Order()
    {
        Tally(out int[] played, out int[] won, out int[] pts, out int[] diff);
        var order = new List<int> { 0, 1, 2, 3, 4 };
        order.Sort((x, y) =>
        {
            int c = pts[y].CompareTo(pts[x]);
            if (c == 0) c = diff[y].CompareTo(diff[x]);
            return c != 0 ? c : x.CompareTo(y);
        });
        return order;
    }

    // The player's league position, 1 (top) to 5.
    public int PlayerRank() => Order().IndexOf(0) + 1;

    // The team the player faces at each stage.
    Team OpponentAt(int stage)
    {
        if (stage < LeagueMatches) return opponents[stage];
        if (stage == SemiStage)
        {
            int rank = PlayerRank();
            if (rank > 4) return opponents[0]; // not qualified; no semi-final to play
            List<int> order = Order();
            return TeamAt(order[4 - rank]); // 1st v 4th, 2nd v 3rd
        }
        return hasOtherSemi ? TeamAt(otherSemi.Winner) : opponents[LeagueMatches - 1];
    }

    public void CycleCaptain()
    {
        captain = (captain + 1) % Starters;
    }

    public bool Train(StatType s)
    {
        if (trainingPoints <= 0) return false;
        if (squad[captain].Mood <= -1) return false; // an unhappy captain will not train
        if (!squad[captain].Train(s)) return false;
        if (squad[captain].Mood >= 2) squad[captain].Train(s); // a happy captain gets a bonus point
        trainingPoints--;
        return true;
    }

    public void RecordResult(bool won, int yours, int theirs)
    {
        int playedStage = Stage;
        bool away = playedStage < LeagueMatches && playedStage % 2 == 1;
        bool wasFinal = IsFinal;
        var o = CurrentOpponent;
        records.Add(new MatchRecord
        {
            OpponentName = o.Name,
            OpponentCity = o.City,
            Won = won,
            Yours = yours,
            Theirs = theirs
        });
        if (won) wins++; else losses++;
        morale = Mathf.Clamp(morale + (won ? 10 : -10), 0, 100);
        coachTrust = Mathf.Clamp(coachTrust + (won ? 1 : -1), -3, 3);
        foreach (PlayerData p in squad) p.Mood = Mathf.Clamp(p.Mood + (won ? 1 : -1), -2, 2);
        if (Chemistry >= 1) morale = Mathf.Clamp(morale + 1, 0, 100); // a happy dressing room lifts morale
        fans = Mathf.Clamp(fans + (won ? 10 : -10), 0, 100);

        // Money: the prize (double in the derby, more in the knockouts), gate money on home ground, a sponsor, and wages.
        int prize = won ? 120 : 40;
        if (won && playedStage == DerbyStage) prize *= 2;
        if (won && playedStage == SemiStage) prize += 200;
        if (won && wasFinal) prize += 400;
        int prizeMoney = prize * (1 + tier);
        money += prizeMoney;
        seasonIncome += prizeMoney;
        int gate = fans * 2 * (4 + stadiumLevel) / 4; // a bigger stadium adds a quarter per level
        if (playedStage < LeagueMatches && playedStage % 2 == 0) { money += gate; seasonIncome += gate; }
        if (sponsorPay > 0 && won) { money += sponsorPay; seasonIncome += sponsorPay; }
        sponsorPay = 0;
        int wages = WageBill;
        money = Mathf.Max(0, money - wages);
        seasonWages += wages;
        if (away)
        {
            int travel = 30 * (1 + tier);
            money = Mathf.Max(0, money - travel);
            seasonTravel += travel;
            morale = Mathf.Clamp(morale - 1, 0, 100); // a long trip wears the squad down
        }
        if (physio)
        {
            money = Mathf.Max(0, money - 20);
            seasonSpend += 20;
        }
        if (wasFinal && won) champion = true;

        // A lost knockout match ends the season.
        if (!won && playedStage >= SemiStage) eliminated = true;

        // After the last league match: out if not in the top four, otherwise play the other semi-final.
        if (playedStage == LeagueMatches - 1)
        {
            int rank = PlayerRank();
            if (rank > 4) eliminated = true;
            else PlayOtherSemi(rank);
        }

        // Injuries: players who were out recover, then each player who played may get hurt.
        List<PlayerData> played = Lineup();
        foreach (PlayerData p in squad)
            if (p.InjuredMatches > 0) p.InjuredMatches = Mathf.Max(0, p.InjuredMatches - (physio ? 2 : 1));

        var news = new System.Text.StringBuilder();
        foreach (PlayerData p in played)
        {
            if (Random.value < InjuryChance)
            {
                p.InjuredMatches = Random.Range(2, 4);
                news.Append($"{p.Name} is injured and will miss the next few matches. ");
            }
        }
        lastNews = news.Length > 0 ? news.ToString().Trim() : "No injuries this match.";

        string headline = won ? $"{home.City} beat {o.City} {yours}-{theirs}" : $"{home.City} lost to {o.City} {theirs}-{yours}";
        if (won && o.Strength >= 4) headline = "UPSET: " + headline;
        headlines.Add(headline);
        if (headlines.Count > 5) headlines.RemoveAt(0);

        trainingPoints++; // one training point per match played
        if (records.Count == 3)
            foreach (PlayerData p in squad)
                if (p.Talent) lastNews += $" Scouts report: {p.Name} has real talent.";
        CheckSeasonGoal();
    }

    // The semi-final the player is not in: 1st v 4th and 2nd v 3rd, depending on where the player finished.
    void PlayOtherSemi(int playerRank)
    {
        List<int> order = Order();
        int a, b;
        if (playerRank == 1 || playerRank == 4) { a = order[1]; b = order[2]; }
        else { a = order[0]; b = order[3]; }
        otherSemi = Play(a, b);
        hasOtherSemi = true;
    }

    // Plays one simulated match. Stronger teams win more often, and there are no draws.
    AiResult Play(int a, int b)
    {
        int sa = TeamAt(a).Strength;
        int sb = TeamAt(b).Strength;
        bool aWins = Random.value < sa / (float)(sa + sb);
        int win = Random.Range(8, 16);
        int lose = Random.Range(3, win);
        return aWins
            ? new AiResult { A = a, B = b, ScoreA = win, ScoreB = lose }
            : new AiResult { A = a, B = b, ScoreA = lose, ScoreB = win };
    }

    // Wins, losses, points and points difference for all five teams. Team 0 is the player.
    void Tally(out int[] played, out int[] won, out int[] pts, out int[] diff)
    {
        played = new int[5];
        won = new int[5];
        pts = new int[5];
        diff = new int[5];

        for (int i = 0; i < records.Count && i < LeagueMatches; i++)
        {
            MatchRecord r = records[i];
            AddResult(played, won, pts, diff, 0, r.Won, r.Yours, r.Theirs);
            AddResult(played, won, pts, diff, i + 1, !r.Won, r.Theirs, r.Yours);
        }
        foreach (AiResult m in leagueAi)
        {
            AddResult(played, won, pts, diff, m.A, m.ScoreA > m.ScoreB, m.ScoreA, m.ScoreB);
            AddResult(played, won, pts, diff, m.B, m.ScoreB > m.ScoreA, m.ScoreB, m.ScoreA);
        }
    }

    static void AddResult(int[] played, int[] won, int[] pts, int[] diff, int team, bool win, int scored, int conceded)
    {
        played[team]++;
        if (win) { won[team]++; pts[team] += 2; }
        diff[team] += scored - conceded;
    }

    // Plain text: league table, league fixtures, and the knockouts.
    public string FixturesText()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"{TierName}     Team morale: {morale}/100     Money: Rs {money}");
        sb.AppendLine($"Fans: {FanMood}.   {CoachAdvice}");
        sb.AppendLine(BudgetText);
        foreach (string h in headlines) sb.AppendLine("Headline: " + h);
        sb.AppendLine($"Team news: {lastNews}");
        if (!Finished) sb.AppendLine(Scouting.Full(CurrentOpponent, BeatTeamBefore(CurrentOpponent)) + (Stage >= LeagueMatches ? "" : IsHome ? "  Home match." : "  Away match."));
        if (SponsorText != "") sb.AppendLine(SponsorText);
        if (GoalText != "") sb.AppendLine(GoalText);
        sb.AppendLine();

        Tally(out int[] played, out int[] won, out int[] pts, out int[] diff);
        List<int> order = Order();
        sb.AppendLine("League table   (ranked by points, then points difference, then team number)");
        for (int rank = 0; rank < order.Count; rank++)
        {
            int t = order[rank];
            string mark = t == 0 ? "  (you)" : "";
            sb.AppendLine($"{rank + 1}. {TeamAt(t).Name}{mark}   P{played[t]} W{won[t]} Pts{pts[t]} Diff{diff[t]:+0;-0;0}");
        }
        sb.AppendLine();

        for (int i = 0; i < LeagueMatches; i++)
        {
            Team o = opponents[i];
            if (i < records.Count)
            {
                MatchRecord r = records[i];
                sb.AppendLine($"Round {i + 1}: {o.Name}   {(r.Won ? "WON" : "LOST")} {r.Yours}-{r.Theirs}");
            }
            else
            {
                sb.AppendLine($"Round {i + 1}: {o.Name} ({o.City})   upcoming{(i == DerbyStage ? "  DERBY" : "")}");
            }
        }
        sb.AppendLine();

        if (!LeagueOver)
        {
            sb.AppendLine("Knockouts: the top four go through. Semi-finals: 1st v 4th, 2nd v 3rd.");
        }
        else if (PlayerRank() > 4)
        {
            sb.AppendLine($"You finished {PlayerRank()}th and did not qualify for the knockouts.");
        }
        else
        {
            if (hasOtherSemi)
                sb.AppendLine($"Other semi-final: {TeamAt(otherSemi.A).Name} v {TeamAt(otherSemi.B).Name}   winner: {TeamAt(otherSemi.Winner).Name}");

            if (records.Count > SemiStage)
            {
                MatchRecord r = records[SemiStage];
                sb.AppendLine($"Semi-final: you v {r.OpponentName}   {(r.Won ? "WON" : "LOST")} {r.Yours}-{r.Theirs}");
            }
            else
            {
                sb.AppendLine($"Semi-final: you v {CurrentOpponent.Name}   upcoming");
            }

            if (records.Count > FinalStage)
            {
                MatchRecord r = records[FinalStage];
                sb.AppendLine($"Final: you v {r.OpponentName}   {(r.Won ? "WON" : "LOST")} {r.Yours}-{r.Theirs}");
            }
            else if (IsFinal)
            {
                sb.AppendLine($"Final: you v {CurrentOpponent.Name}   upcoming");
            }
            else
            {
                sb.AppendLine("Final: the winner of the other semi-final");
            }
        }

        sb.AppendLine();
        sb.AppendLine($"Record: {wins} wins, {losses} losses");
        return sb.ToString();
    }

    static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}