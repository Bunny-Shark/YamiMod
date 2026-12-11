using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Localization;
using YamiMod.Game.Content.Cards;
using YamiMod.Game.Content.Pools;

namespace YamiMod.Game.Content.Characters;

/// <summary>
/// 占位角色（P3）。只验证「角色出现在选人界面 + 起始牌组能进战斗」。
/// 立绘、动画、音效在表现阶段补齐，这里全部走空实现。
/// </summary>
public sealed class YamiCharacter : CharacterModel
{
    /// <summary>必须在选人界面可见。默认值不一定为 true。</summary>
    public override bool IsPlayable => true;

    public override Color NameColor => new(0.55f, 0.35f, 0.75f);

    public override CharacterGender Gender => CharacterGender.Feminine;

    protected override CharacterModel? UnlocksAfterRunAs => null;

    public override int StartingHp => 70;

    public override int StartingGold => 99;

    public override CardPoolModel CardPool => ModelDb.CardPool<YamiCardPool>();

    public override RelicPoolModel RelicPool => ModelDb.RelicPool<YamiRelicPool>();

    public override PotionPoolModel PotionPool => ModelDb.PotionPool<YamiPotionPool>();

    /// <summary>起始 10 张：4 斩击 + 4 防御 + 2 张防御（变身/自制在 P5 补）。</summary>
    public override IEnumerable<CardModel> StartingDeck
    {
        get
        {
            for (var i = 0; i < 4; i++)
            {
                yield return ModelDb.Card<SlashCard>();
            }

            for (var i = 0; i < 4; i++)
            {
                yield return ModelDb.Card<DefendCard>();
            }

            yield return ModelDb.Card<TransformCard>();
            yield return ModelDb.Card<RestraintCard>();
        }
    }

    public override IReadOnlyList<RelicModel> StartingRelics => new[] { ModelDb.Relic<Relics.LimiterEarrings>() };

    public override float AttackAnimDelay => 0.15f;

    public override float CastAnimDelay => 0.15f;

    public override List<string> GetArchitectAttackVfx() => new();
}
