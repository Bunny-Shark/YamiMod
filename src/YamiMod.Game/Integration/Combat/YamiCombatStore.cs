using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace YamiMod.Game.Integration.Combat;

/// <summary>
/// 每场战斗一份 Core 状态，按玩家隔离。
///
/// 为什么不直接读 Power 层数：Power 是表现与存档载体，Core 才是规则权威。
/// 两者的一致性由 <see cref="YamiCombatBridge"/> 保证：每次变更先走 Core，再同步 Power。
///
/// 战斗结束清空，避免跨战斗残留。
/// </summary>
public static class YamiCombatStore
{
    private static readonly Dictionary<ulong, YamiMod.Core.State.YamiCombatState> States = new();

    public static YamiMod.Core.State.YamiCombatState For(Player player)
    {
        if (!States.TryGetValue(player.NetId, out var state))
        {
            state = new YamiMod.Core.State.YamiCombatState();
            States[player.NetId] = state;
        }

        return state;
    }

    public static void Clear() => States.Clear();
}
