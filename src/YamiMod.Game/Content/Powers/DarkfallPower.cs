using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace YamiMod.Game.Content.Powers;

/// <summary>
/// 暗堕状态标记。进入暗堕时挂上，退出时移除。
/// 规则细节（衰减、凶器化、退出虚脱）由 Core 的 DarkfallRules 决定，
/// 这个 Power 只负责「让玩家和存档知道现在是暗堕」。
/// </summary>
public sealed class DarkfallPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;
}
