using BaseLib.Abstracts;

namespace YamiMod.Game.Content.Relics;

/// <summary>
/// 本 mod 遗物基类。阶段一没有自己的图标资源，统一借用原版「燃烧之血」的图集条目。
/// </summary>
public abstract class YamiRelicModel : CustomRelicModel
{
    protected override string IconBaseName => "burning_blood";
}
