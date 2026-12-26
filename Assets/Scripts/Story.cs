// Story text. Names, teams and places come from the current tournament.
public static class Story
{
    public static string[] Intro(Tournament t) => new[]
    {
        $"{t.Village}, Tamil Nadu. Early morning. The village ground is still wet from last night's rain.",
        $"You are {t.PlayerName}. Fast feet, a loud voice, and a village that is counting on you.",
        $"The Tamil Nadu Kabaddi Cup has invited {t.Home.Name} from {t.Home.City}.",
        $"Manager {t.Home.Manager} says the state teams will not respect a village boy. Prove them wrong.",
        $"Coach {t.Home.Coach} draws a circle in the red earth. 'Four league matches, then the knockouts. Win them all, then we talk about glory.'"
    };

    public static readonly string[] Tutorial =
    {
        "Coach: 'Before the first whistle, learn the moves.'",
        "On your raid, hold LEFT or RIGHT (or A and D) to steer across the court.",
        "Press TAG when a defender is in reach. Each defender you tag is one point.",
        "Press FEINT on your raid to fool the defenders for a moment. It recharges after a few seconds.",
        "Before each of your defences, pick WIDE, BALANCED or TIGHT. Wide covers more court; tight tackles harder.",
        "On defence, steer your defender and press TACKLE when the raider is close.",
        "Get back to your own side alive to score. Get caught and the defence scores one.",
        "If every defender on a team is tagged out, that's an ALL-OUT. The raiding side gets 2 bonus points, and the defence comes back on court."
    };

    static string CaptainName(Team o) => string.IsNullOrEmpty(o.Captain) ? "their captain" : o.Captain;

    public static string[] Briefing(Tournament t)
    {
        var o = t.CurrentOpponent;
        string opening = t.IsFinal
            ? $"The final. {o.Name} from {o.City} won their way here, and they want the cup."
            : t.IsSemi
                ? $"Semi-final. {o.Name} from {o.City} stands between you and the final."
                : $"Round {t.RoundNumber} of {Tournament.LeagueMatches}. {o.Name} from {o.City} is next.";

        return new[]
        {
            opening,
            $"Their manager, {o.Manager}, says nobody has beaten them at home this season.",
            $"Their coach, {o.Coach}, watches your feet, not your face. Keep your breath steady.",
            t.IsFinal
                ? $"Their captain, {CaptainName(o)}, has told the papers he wants the cup tonight."
                : $"Their captain, {CaptainName(o)}, leads from the front. Tag him first if you can.",
            Scouting.Report(o),
            t.BeatTeamBefore(o)
                ? $"{CaptainName(o)} has not forgotten the league win. He wants it back. The whistle is ready."
                : "The whistle is ready. Touch, return, and come back alive."
        };
    }

    // The season's ending, picked from the result. Shown on the result screen.
    public static string[] Ending(Tournament t)
    {
        if (t.Champion && t.Wins == Tournament.TotalMatches)
            return new[] { "PERFECT SEASON", $"Every match won, {t.Home.Name} never lost, and {t.Village} will tell this story for years." };
        if (t.Champion)
            return new[] { "CHAMPIONS", $"The Tamil Nadu Kabaddi Cup goes home to {t.Village}." };
        if (t.Stage == Tournament.TotalMatches)
            return new[] { "A PROUD RUNNER-UP", $"{t.Wins} wins and a final lost. Coach {t.Home.Coach} says the next season starts tomorrow." };
        if (t.Stage == Tournament.TotalMatches - 1)
            return new[] { "OUT IN THE SEMI-FINAL", $"{t.Wins} wins this season, so close to the final. Manager {t.Home.Manager} says the village is still proud." };
        return new[] { "A LONG ROAD HOME", $"{t.Wins} wins this season. Manager {t.Home.Manager} still believes in you." };
    }

    // One line the player can copy and share themselves. Nothing is posted automatically.
    public static string ShareCard(Tournament t) =>
        $"Kabaddi: Tamil Nadu Cup. {t.Home.Name}: {t.Wins} wins, {t.Losses} losses" + (t.Champion ? ". CHAMPIONS!" : ".");

    // Call before Tournament.RecordResult, so CurrentOpponent is still the team just played.
    public static string[] Outro(Tournament t, bool won, int yours, int theirs)
    {
        var o = t.CurrentOpponent;
        string score = $"Final score {yours} - {theirs}.";

        if (t.IsFinal && won)
            return new[]
            {
                score + " Champions! The Tamil Nadu Kabaddi Cup is yours.",
                $"{t.Village} lights up the night. Coach {t.Home.Coach} wipes his eyes and smiles."
            };

        if (won)
            return new[]
            {
                score + $" {o.Name} falls.",
                $"Manager {t.Home.Manager} claps your back: 'Rest tonight. Next match, same fire.'"
            };

        if (t.IsFinal)
            return new[]
            {
                score + " Runners-up.",
                $"Manager {t.Home.Manager}: 'The village still carries you home.'"
            };

        if (t.IsSemi)
            return new[]
            {
                score + $" Knocked out by {o.Name} in the semi-final.",
                $"Coach {t.Home.Coach}: 'The village will be waiting. Next season, we go all the way.'"
            };

        return new[]
        {
            score + $" A hard loss to {o.Name}.",
            $"Coach {t.Home.Coach}: 'We lost today. We train before sunrise tomorrow.'"
        };
    }
}