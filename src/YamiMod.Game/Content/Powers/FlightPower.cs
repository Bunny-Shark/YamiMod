using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace YamiMod.Game.Content.Powers;

/// <summary>
/// 飞行：可见层数。敌方攻击伤害结算时按 Core 的 FlightRules 减半（角色设计 §1.6）。
/// 减伤逻辑在 FlightDamagePatch，这里只承载层数。
/// </summary>
public sealed class FlightPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://images/powers/strength_power.png";

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId}-FLIGHT_POWER.title", "飞行"),
        ($"{ModEntry.ModId}-FLIGHT_POWER.description", "敌方攻击未能被格挡完全吸收时，消耗 1 层，将伤害减半。")
    };
}
