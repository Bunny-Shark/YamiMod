using YamiMod.Core.Rules;
using YamiMod.Core.State;

namespace YamiMod.Core.Commands;

/// <summary>
/// 统一退出函数的唯一入口。所有退出来源（自然衰减、自制清零、战力质变、暗堕·终）都走这里。
/// </summary>
public static class ExitDarkfallCommand
{
    public static bool Execute(YamiCombatState state, bool ignoreExhaustion = false) =>
        DarkfallRules.Exit(state, ignoreExhaustion);
}
