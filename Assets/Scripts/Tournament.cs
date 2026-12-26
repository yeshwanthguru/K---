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

// The player's season: four league matches, then a final against the strongest team.
// Also holds the squad, the captain, and training points.
[System.Serializable]
public class Tournament
{
    public const int TotalMatches = 5;
    public const int SquadSize = 7;
    public const int Starters = 4;
    public const float InjuryChance = 0.08f; // chance that a player who played is hurt

    [SerializeField] string playerName;
    [SerializeField] string village;
    [SerializeField] Team home;
    [SerializeField] List<Team> opponents = new List<Team>();
    [SerializeField] List<MatchRecord> records = new List<MatchRecord>();
    [SerializeField] List<PlayerData> squad = new List<PlayerData>();
    [SerializeField] int captain;
    [SerializeField] int trainingPoints;
    [SerializeField] int morale = 50; // 0 to 100; up after a win, down after a loss
    [SerializeField] int wins;
    [SerializeField] int losses;
    [SerializeField] bool champion;
    [SerializeField] int money = 1000; // rupees; village events raise or lower it
    [SerializeField] string lastNews = "";

    public Tournament() { } // needed by JsonUtility

    public Tournament(string playerName, string village, string homeCity)
    {
        this.playerName = playerName;
        this.village = village;
        home = Team.Create(homeCity, 3);

        var cities = new List<string>(TNData.Cities);
        cities.Remove(homeCity);
        Shuffle(cities);

        for (int i = 0; i < TotalMatches; i++)
            opponents.Add(Team.Create(cities[i], Random.Range(1, 6)));

        // Weakest first, so the final (last entry) is the strongest team.
        opponents.Sort((a, b) => a.Strength.CompareTo(b.Strength));

        for (int i = 0; i < SquadSize; i++)
            squad.Add(PlayerData.Create());
    }

    public string PlayerName => playerName;
    public string Village => village;
    public Team Home => home;
    public int Wins => wins;
    public int Losses => losses;
    public bool Champion => champion;

    public IReadOnlyList<PlayerData> Squad => squad;
    public int Captain => captain;
    public int TrainingPoints => trainingPoints;
    public int Morale => morale;
    public int Money => money;
    public string LastNews => lastNews;
    public void AddMoney(int amount) => money = Mathf.Max(0, money + amount);
    public void AddMorale(int amount) => morale = Mathf.Clamp(morale + amount, 0, 100);
    public void AddTraining(int amount) => trainingPoints += amount;

    // Higher morale makes the opposition tackle less often, lower morale makes them tackle more.
    public float MoraleFactor => 1.2f - 0.4f * morale / 100f;
    public PlayerData Raider => Lineup()[captain];
    public PlayerData Defender => Lineup()[(captain + 1) % Starters];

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

    // Saves from older versions have no squad, so they can't be continued.
    public bool IsValid => squad.Count == SquadSize && opponents.Count == TotalMatches;

    public int Stage => records.Count;
    public Team CurrentOpponent => opponents[Stage];
    public int RoundNumber => Stage + 1;
    public bool IsFinal => Stage == TotalMatches - 1;
    public bool Finished => Stage >= TotalMatches;
    public float Difficulty => 0.6f + 0.15f * CurrentOpponent.Strength;

    public void CycleCaptain()
    {
        captain = (captain + 1) % Starters;
    }

    public bool Train(StatType s)
    {
        if (trainingPoints <= 0) return false;
        if (!squad[captain].Train(s)) return false;
        trainingPoints--;
        return true;
    }

    public void RecordResult(bool won, int yours, int theirs)
    {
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
        if (wasFinal && won) champion = true;

        // Injuries: players who were out recover, then each player who played may get hurt.
        List<PlayerData> played = Lineup();
        foreach (PlayerData p in squad)
            if (p.InjuredMatches > 0) p.InjuredMatches--;

        var news = new System.Text.StringBuilder();
        foreach (PlayerData p in played)
        {
            if (Random.value < InjuryChance)
            {
                p.InjuredMatches = 1;
                news.Append($"{p.Name} is injured and out for the next match. ");
            }
        }
        lastNews = news.Length > 0 ? news.ToString().Trim() : "No injuries this match.";

        trainingPoints++; // one training point per match played
    }

    // Plain text list of every fixture, with results for the ones already played.
    public string FixturesText()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"Team morale: {morale}/100     Money: Rs {money}");
        sb.AppendLine($"Team news: {lastNews}");
        sb.AppendLine();
        for (int i = 0; i < TotalMatches; i++)
        {
            string label = i == TotalMatches - 1 ? "Final" : "Round " + (i + 1);
            Team o = opponents[i];
            if (i < records.Count)
            {
                MatchRecord r = records[i];
                sb.AppendLine($"{label}: {o.Name}   {(r.Won ? "WON" : "LOST")} {r.Yours}-{r.Theirs}");
            }
            else
            {
                sb.AppendLine($"{label}: {o.Name} ({o.City})   upcoming");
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
