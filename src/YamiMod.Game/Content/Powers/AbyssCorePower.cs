using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace YamiMod.Game.Content.Powers;

/// <summary>深渊之核：已部署时暗堕每回合结束黑暗 -2 而非 -3（角色设计 §3.4）。</summary>
public sealed class AbyssCorePower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override string CustomPackedIconPath => "res://images/powers/demon_form_power.png";

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId}-ABYSS_CORE_POWER.title", "深渊之核"),
        ($"{ModEntry.ModId}-ABYSS_CORE_POWER.description", "暗堕中每回合结束黑暗 -2。")
    };
}
