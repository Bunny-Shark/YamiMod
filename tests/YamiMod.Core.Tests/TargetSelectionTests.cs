using YamiMod.Core.Identifiers;
using YamiMod.Core.Models;
using YamiMod.Core.Rules;
using Xunit;

namespace YamiMod.Core.Tests;

public class TargetSelectionTests
{
    private static EnemyState Enemy(int id, int hp) => new(new CombatEntityId(id), hp);

    [Fact]
    public void SelectsTheLowestCurrentHp()
    {
        var enemies = new[] { Enemy(1, 40), Enemy(2, 20), Enemy(3, 60) };

        Assert.Equal(new CombatEntityId(2), TargetSelection.SelectLowestHp(enemies));
    }

    [Fact]
    public void BreaksTiesByStableId()
    {
        var enemies = new[] { Enemy(7, 30), Enemy(3, 30) };

        Assert.Equal(new CombatEntityId(3), TargetSelection.SelectLowestHp(enemies));
    }

    [Fact]
    public void ThrowsWhenNoEnemies()
    {
        Assert.Throws<ArgumentException>(
            () => TargetSelection.SelectLowestHp(Array.Empty<EnemyState>()));
    }

    [Fact]
    public void SelectAll_ReturnsEveryEnemySortedById()
    {
        var enemies = new[] { Enemy(5, 1), Enemy(1, 1), Enemy(3, 1) };

        var all = TargetSelection.SelectAll(enemies);

        Assert.Equal(new[] { 1, 3, 5 }, all.Select(id => id.Value));
    }
}
