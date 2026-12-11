using BaseLib.Abstracts;
using Godot;

namespace YamiMod.Game.Content.Pools;

/// <summary>
/// 角色卡池，继承 BaseLib 的 CustomCardPoolModel。
///
/// 直接继承 CardPoolModel 时，CardFrameMaterialPath 的拼接规则需要自己猜
/// （曾出现 materials/cards/frames/ 被拼两遍）。CustomCardPoolModel 提供
/// ShaderColor / HSV 与 CustomFrame，交给 BaseLib 生成材质，不再依赖具体资源路径。
///
/// autoAdd 已在卡牌基类打开，卡牌会自动进本池；GenerateAllCards 仍返回空即可。
/// </summary>
public sealed class YamiCardPool : CustomCardPoolModel
{
    public override string Title => "Yami";

    public override string EnergyColorName => "ironclad";

    public override Color DeckEntryCardColor => new(0.45f, 0.25f, 0.65f);

    /// <summary>卡框着色。没有自己的卡框资源时用它区分角色。</summary>
    public override Color ShaderColor => new(0.45f, 0.25f, 0.65f);

    public override bool IsColorless => false;
}
