using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace YamiMod.Game.Content.Powers;

/// <summary>
/// 黑暗值载体。
///
/// 为什么用 Power：由游戏序列化、随战斗保存与联机同步，且显示在角色血条下方。
/// 数值规则来自 Core 的 DarknessRules，这里只做镜像。
///
/// 注意：ModelDb 里的是 canonical 实例，战斗中使用必须 ToMutable()，
/// 否则抛 CanonicalModelException（2026-12-11 实测）。
///
/// 图标阶段一借用原版力量图标，避免 Power 因缺图而不显示。
/// </summary>
public sealed class DarknessPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://images/powers/strength_power.png";

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId}-DARKNESS_POWER.title", "黑暗"),
        ($"{ModEntry.ModId}-DARKNESS_POWER.description", "当前黑暗值。达到 10 时进入暗堕。")
    };
}
