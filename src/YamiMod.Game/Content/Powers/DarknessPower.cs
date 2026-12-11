using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace YamiMod.Game.Content.Powers;

/// <summary>
/// 黑暗值载体。
///
/// 为什么用 Power 而不是自定义字段：
/// Power 由游戏序列化、随战斗保存与联机同步，不需要我们额外处理存档；
/// 同时它显示在角色血条下方，天然是黑暗槽的载体（P5 先显示数值，
/// 专用 UI 留到表现阶段）。
///
/// 数值规则来自 Core 的 DarknessRules，这里只做镜像，不重复实现规则。
/// Power 没有卡池概念，不需要 [Pool]。
/// </summary>
public sealed class DarknessPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    /// <summary>Counter：同源叠加只累加层数，不会创建多个实例。</summary>
    public override PowerStackType StackType => PowerStackType.Counter;
}
