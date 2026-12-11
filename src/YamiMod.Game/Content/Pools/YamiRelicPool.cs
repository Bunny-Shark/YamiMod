using BaseLib.Abstracts;

namespace YamiMod.Game.Content.Pools;

/// <summary>遗物池。autoAdd 会把 CustomRelicModel 子类自动收进来。</summary>
public sealed class YamiRelicPool : CustomRelicPoolModel
{
    public override string EnergyColorName => "ironclad";
}
