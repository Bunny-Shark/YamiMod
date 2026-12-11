using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace YamiMod.Game.Content.Powers;

/// <summary>
/// 暗堕状态标记。进入暗堕时挂上，退出时移除。
/// 规则细节由 Core 的 DarkfallRules 决定。
///
/// 图标阶段一借用原版恶魔形态图标。
/// </summary>
public sealed class DarkfallPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override string CustomPackedIconPath => "res://images/powers/demon_form_power.png";

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId}-DARKFALL_POWER.title", "暗堕"),
        ($"{ModEntry.ModId}-DARKFALL_POWER.description", "攻击强化，技能凶器化。每回合结束黑暗 -3，降至 0 时退出。")
    };
}
