using YamiMod.Core.State;

namespace YamiMod.Core.Rules;

/// <summary>
/// 召唤物持续回合。伤害由适配层在回合结束队列第 2 步执行，Core 只负责计数。
/// </summary>
public static class SummonRules
{
    public static IReadOnlyList<SummonState> Active(YamiCombatState state) =>
        state.Summons.Where(s => !s.Expired).ToList();

    /// <summary>回合结束结算完伤害后调用，持续回合 -1 并清除到期召唤物。</summary>
    public static void Tick(YamiCombatState state) => state.TickSummons();
}
