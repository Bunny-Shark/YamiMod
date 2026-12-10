using YamiMod.Core.Models;
using YamiMod.Core.Rules;
using YamiMod.Core.State;

namespace YamiMod.Core.Commands;

/// <summary>统一的黑暗变更入口。卡牌不得直接写 <see cref="YamiCombatState.Darkness"/>。</summary>
public static class ChangeDarknessCommand
{
    public static DarknessChange Execute(YamiCombatState state, int delta, RuleSource source) =>
        DarknessRules.Change(state, delta, source);
}
