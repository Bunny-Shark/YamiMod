using YamiMod.Core.Identifiers;
using YamiMod.Core.Models;

namespace YamiMod.Core.Rules;

/// <summary>
/// 目标选择。排序稳定，不依赖 UI 顺序或列表下标，联机可复现（伤害管线 §8）。
/// </summary>
public static class TargetSelection
{
    /// <summary>
    /// 「生命最低的敌人」：按当前生命值升序，同值按稳定实体 ID 升序。
    /// </summary>
    public static CombatEntityId SelectLowestHp(IReadOnlyList<EnemyState> enemies)
    {
        if (enemies.Count == 0)
        {
            throw new ArgumentException("No enemies to select from.", nameof(enemies));
        }

        return enemies
            .OrderBy(e => e.CurrentHp)
            .ThenBy(e => e.Id)
            .First().Id;
    }

    /// <summary>群攻目标：所有敌人，按稳定实体 ID 升序。</summary>
    public static IReadOnlyList<CombatEntityId> SelectAll(IReadOnlyList<EnemyState> enemies) =>
        enemies.Select(e => e.Id).OrderBy(id => id).ToList();
}
