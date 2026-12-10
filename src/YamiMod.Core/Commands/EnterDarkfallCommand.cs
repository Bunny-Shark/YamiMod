using YamiMod.Core.Rules;
using YamiMod.Core.State;

namespace YamiMod.Core.Commands;

public readonly record struct EnterDarkfallResult(
    bool Entered,
    int EntryNumber,
    int AmbushDamage);

/// <summary>
/// 入场。只负责状态与暗袭数值；暗袭的伤害实例由适配层按 DamageKind.EntryAmbush 入队。
/// </summary>
public static class EnterDarkfallCommand
{
    public static EnterDarkfallResult Execute(YamiCombatState state)
    {
        if (!DarkfallRules.Enter(state))
        {
            return new EnterDarkfallResult(false, state.EntryCount, 0);
        }

        return new EnterDarkfallResult(true, state.EntryCount, DarkfallRules.EntryAmbushDamage);
    }
}
