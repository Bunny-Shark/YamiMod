using BaseLib.Abstracts;

namespace YamiMod.Game.Content.Pools;

/// <summary>药水池。阶段一没有药水，保留空池以符合角色结构。</summary>
public sealed class YamiPotionPool : CustomPotionPoolModel
{
    public override string EnergyColorName => "ironclad";
}
