using YamiMod.Core.Rules;
using Xunit;

namespace YamiMod.Core.Tests;

public class FlightTests
{
    [Fact]
    public void FullBlock_DoesNotConsumeFlight()
    {
        var outcome = FlightRules.Resolve(incomingDamage: 10, block: 10, flightStacks: 1);

        Assert.False(outcome.Consumed);
        Assert.Equal(0, outcome.HpLoss);
        Assert.Equal(10, outcome.Blocked);
    }

    [Fact]
    public void PartialBlock_ConsumesFlightAndHalves()
    {
        var outcome = FlightRules.Resolve(incomingDamage: 10, block: 6, flightStacks: 1);

        Assert.True(outcome.Consumed);
        Assert.Equal(5, outcome.AfterFlight);
        Assert.Equal(5, outcome.Blocked);
        Assert.Equal(0, outcome.HpLoss);
    }

    [Fact]
    public void InsufficientBlock_LosesRemainingHp()
    {
        var outcome = FlightRules.Resolve(incomingDamage: 10, block: 3, flightStacks: 1);

        Assert.True(outcome.Consumed);
        Assert.Equal(2, outcome.HpLoss);
        Assert.Equal(3, outcome.Blocked);
    }

    [Fact]
    public void NoFlight_TakesFullDamage()
    {
        var outcome = FlightRules.Resolve(incomingDamage: 10, block: 3, flightStacks: 0);

        Assert.False(outcome.Consumed);
        Assert.Equal(7, outcome.HpLoss);
    }

    [Fact]
    public void HalvingFloorsDown()
    {
        var outcome = FlightRules.Resolve(incomingDamage: 5, block: 0, flightStacks: 1);

        Assert.Equal(2, outcome.AfterFlight);
        Assert.Equal(2, outcome.HpLoss);
    }
}
