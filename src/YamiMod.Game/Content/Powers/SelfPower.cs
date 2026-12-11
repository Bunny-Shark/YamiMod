using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace YamiMod.Game.Content.Powers;

/// <summary>自我：已部署时，每回合第一次因卡牌效果降低黑暗后抽 1（角色设计 §3.4）。</summary>
public sealed class SelfPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override string CustomPackedIconPath => "res://images/powers/strength_power.png";

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId}-SELF_POWER.title", "自我"),
        ($"{ModEntry.ModId}-SELF_POWER.description", "每回合第一次因卡牌效果使黑暗下降时，抽 1 张牌。")
    };
}
