using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace YamiMod.Game.Content.Powers;

/// <summary>造物主：已部署时，回合结束若本回合打出过「水刃」，对全体造成伤害（角色设计 §3.4）。</summary>
public sealed class CreatorPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override string CustomPackedIconPath => "res://images/powers/demon_form_power.png";

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId}-CREATOR_POWER.title", "造物主"),
        ($"{ModEntry.ModId}-CREATOR_POWER.description", "回合结束若本回合打出过「水刃」，对所有敌人造成伤害。")
    };
}
