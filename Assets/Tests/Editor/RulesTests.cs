using NUnit.Framework;

// Edit-mode tests for the pure rules. Run them from Window > General > Test Runner (needs the Unity Test Framework package).
public class RulesTests
{
    [Test]
    public void OfferCostHasAFloorOfOneHundred()
    {
        var weak = new PlayerData { Speed = 1, Breath = 1, Strength = 1, Raid = 1, Defence = 1 };
        Assert.AreEqual(100, Tournament.OfferCost(weak));
    }

    [Test]
    public void OfferCostRisesWithQuality()
    {
        var strong = new PlayerData { Speed = 9, Breath = 9, Strength = 9, Raid = 9, Defence = 9 };
        Assert.AreEqual(150 + 10 * (45 - 25), Tournament.OfferCost(strong));
    }

    [Test]
    public void StadiumUpgradesCostMore()
    {
        Assert.AreEqual(400, Tournament.StadiumCost(0));
        Assert.AreEqual(800, Tournament.StadiumCost(1));
    }
}
