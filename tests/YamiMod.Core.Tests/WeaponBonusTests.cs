using YamiMod.Core.Rules;
using Xunit;

namespace YamiMod.Core.Tests;

public class WeaponBonusTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(3, 0)]
    [InlineData(4, 2)]
    [InlineData(7, 2)]
    [InlineData(8, 4)]
    [InlineData(9, 4)]
    public void IntervalBonus_FollowsDarknessBands(int darkness, int expected)
    {
        Assert.Equal(expected, WeaponBonusRules.IntervalBonus(darkness, isDarkfall: false, cardHasDarkfallEntry: false));
    }

    [Fact]
    public void DarkfallGenericBonus_IsFour()
    {
        Assert.Equal(4, WeaponBonusRules.IntervalBonus(5, isDarkfall: true, cardHasDarkfallEntry: false));
    }

    [Fact]
    public void DarkfallEntryCard_GetsNoGenericBonus()
    {
        Assert.Equal(0, WeaponBonusRules.IntervalBonus(5, isDarkfall: true, cardHasDarkfallEntry: true));
    }
}
