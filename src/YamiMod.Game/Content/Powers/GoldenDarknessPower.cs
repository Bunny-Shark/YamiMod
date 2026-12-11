using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace YamiMod.Game.Content.Powers;

/// <summary>
/// 黄金之闇：已部署时暗堕中攻击牌获得额外武装加成；本场第一次退出暗堕不获得虚脱
/// （角色设计 §3.4）。
/// </summary>
public sealed class GoldenDarknessPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override string CustomPackedIconPath => "res://images/powers/strength_power.png";

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId}-GOLDEN_DARKNESS_POWER.title", "黄金之闇"),
        ($"{ModEntry.ModId}-GOLDEN_DARKNESS_POWER.description",
            "暗堕中攻击牌获得武装加成。本场第一次退出暗堕不获得虚脱。")
    };
}
