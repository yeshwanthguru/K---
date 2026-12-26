using UnityEngine;

// A short choice between matches. Each event has two options, and each option changes money, morale or training.
public class VillageEvent
{
    public string Title;
    public string Text;
    public string[] Labels;
    public string[] Results;
    public int[] Money;
    public int[] Morale;
    public int[] Training;
    public int[] Heal;
    public int[] Fans;
    public int[] Sponsor;

    static VillageEvent Make(string title, string text,
        string labelA, string resultA, int moneyA, int moraleA, int trainA,
        string labelB, string resultB, int moneyB, int moraleB, int trainB)
    {
        return new VillageEvent
        {
            Title = title,
            Text = text,
            Labels = new[] { labelA, labelB },
            Results = new[] { resultA, resultB },
            Money = new[] { moneyA, moneyB },
            Morale = new[] { moraleA, moraleB },
            Training = new[] { trainA, trainB },
            Heal = new[] { 0, 0 },
            Fans = new[] { 0, 0 },
            Sponsor = new[] { 0, 0 }
        };
    }

    // A random event for the gap between two matches.
    public static VillageEvent Pick()
    {
        switch (Random.Range(0, 9))
        {
            case 0:
                return Make("A sponsor visits",
                    "A shop owner from the market offers money for a banner on your jersey.",
                    "Take the banner (+Rs 400, -5 morale)", "The banner goes up. The village cheers, but the critics are loud.", 400, -5, 0,
                    "Politely decline (+5 morale)", "You keep your jersey clean. The elders nod.", 0, 5, 0);
            case 1:
                return Make("Pump house repairs",
                    "The village pump house is broken. The elders ask the team for help.",
                    "Pay for repairs (-Rs 300, +10 morale)", "The pump works again. The village remembers.", -300, 10, 0,
                    "Tell them to wait (-10 morale)", "The elders are disappointed, and so is the squad.", 0, -10, 0);
            case 2:
                return Make("A rival's offer",
                    "A rival manager offers money if your captain plays a friendly for his team.",
                    "Take the money (+Rs 500, -15 morale)", "The money is useful, but the squad feels sold out.", 500, -15, 0,
                    "Refuse (+5 morale)", "You tell him your captain plays for the village. The squad is proud.", 0, 5, 0);
            case 4:
                return Make("Team talk",
                    "The captain wants a word with the squad before the next match.",
                    "Give the captain the floor (+8 morale)", "The speech goes around the village. The squad stands taller.", 0, 8, 0,
                    "Keep it quiet (-3 morale)", "Nobody says much. The silence sits heavy.", 0, -3, 0);
            case 5:
                return Make("Coach's review",
                    "The coach goes through the last match tape with the squad.",
                    "Hard drills (+1 training point, -5 morale)", "Long hours. Sore muscles, sharper minds.", 0, -5, 1,
                    "Stick to the old plan (+5 morale)", "The squad likes the familiar routine.", 0, 5, 0);
            case 6:
                return Make("A rival's taunt",
                    "A rival captain tells a reporter the village team will not last the season.",
                    "Answer on the court (+3 morale, -Rs 100)", "A quiet answer, and a point to prove.", -100, 3, 0,
                    "Ignore the press (+2 morale)", "You do not feed the rumour. The squad relaxes.", 0, 2, 0);
            case 7:
                var physio = Make("Physio session",
                    "A village physio offers treatment for the squad's knocks.",
                    "Book the physio (-Rs 200)", "The squad feels lighter. Injuries ease.", -200, 0, 0,
                    "Skip it (no change)", "The knocks stay with them.", 0, 0, 0);
                physio.Heal = new[] { 1, 0 };
                return physio;
            case 8:
                var deal = Make("A sponsor's offer",
                    "A transport firm offers a deal: money only if the team wins its next match.",
                    "Sign the deal (Rs 300 after a win)", "The logo goes on the bus. The deal is on the line.", 0, 0, 0,
                    "Decline (no change)", "You keep your options open.", 0, 0, 0);
                deal.Sponsor = new[] { 300, 0 };
                return deal;
            default:
                return Make("Dawn training",
                    "The old coaches invite you to train at sunrise on the riverbank.",
                    "Join the dawn session (-Rs 150, +1 training point)", "Cold water, sore legs, and a sharper body.", -150, 0, 1,
                    "Rest at home (+5 morale)", "You sleep in. Good for the mind, not for the legs.", 0, 5, 0);
        }
    }

    // The press conference after each match. Its options change morale and fans.
    public static VillageEvent Press(bool won)
    {
        var e = Make(won ? "Press conference: after the win" : "Press conference: after the defeat",
            won ? "A reporter asks about the win. What do you say?" : "A reporter asks what went wrong. What do you say?",
            "Praise the squad (+3 morale, +2 fans)", "The squad reads the papers with a smile.", 0, 3, 0,
            won ? "Credit the defence (+1 fans)" : "Blame the raiders (-3 morale)",
            won ? "Your defenders are proud." : "The raiders are not happy.", 0, won ? 0 : -3, 0);
        e.Fans = new[] { 2, won ? 1 : 0 };
        return e;
    }

    // Applies one option to the career. A cost the team can't pay turns into the rest option instead.
    public static string Apply(Tournament t, VillageEvent e, int option)
    {
        if (e.Money[option] < 0 && t.Money + e.Money[option] < 0)
        {
            t.AddMorale(5);
            return "The team can't afford that. You rest instead (+5 morale).";
        }
        t.AddMoney(e.Money[option]);
        t.AddMorale(e.Morale[option]);
        t.AddTraining(e.Training[option]);
        t.HealInjuries(e.Heal[option]);
        t.AddFans(e.Fans[option]);
        t.SetSponsor(e.Sponsor[option]);
        return e.Results[option];
    }
}
