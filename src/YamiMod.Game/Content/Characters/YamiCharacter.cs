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

    /// <summary>起始 10 张：4 斩击 + 4 防御 + 变身 + 自制。调试模式下换成四闭环测试牌组。</summary>
    public override IEnumerable<CardModel> StartingDeck
    {
        get
        {
            if (Debug.AutoPilot.AllCards)
            {
                // 全卡池冒烟测试：每个已实现卡牌各 1 张，token/事件/诅咒除外。
                var pool = ModelDb.CardPool<YamiCardPool>();
                foreach (var card in pool.AllCards)
                {
                    if (card is not YamiCardModel)
                    {
                        continue;
                    }

                    if (card.Rarity is CardRarity.Token
                        or CardRarity.Status
                        or CardRarity.Quest)
                    {
                        continue;
                    }

                    yield return card;
                }

                yield break;
            }

            if (Debug.AutoPilot.TestDeck)
            {
                // 四闭环测试牌组（技术设计 §18 阶段三）。
                yield return ModelDb.Card<SlashCard>();
                yield return ModelDb.Card<SlashCard>();
                yield return ModelDb.Card<DefendCard>();
                yield return ModelDb.Card<DefendCard>();
                yield return ModelDb.Card<ClawCard>();
                yield return ModelDb.Card<KneeStrikeCard>();
                yield return ModelDb.Card<CrushStoneCard>();
                yield return ModelDb.Card<PunchCard>();
                yield return ModelDb.Card<BarrageCard>();
                yield return ModelDb.Card<LiberateCard>();
                yield return ModelDb.Card<SidestepCard>();
                yield return ModelDb.Card<GlideCard>();
                yield return ModelDb.Card<HoldBreathCard>();
                yield return ModelDb.Card<SelfCard>();
                yield return ModelDb.Card<AbyssCoreCard>();
                yield return ModelDb.Card<GoldenDarknessCard>();
                yield return ModelDb.Card<WaterBladeCard>();
                yield return ModelDb.Card<WaterScreenCard>();
                yield return ModelDb.Card<EarthSpearCard>();
                yield return ModelDb.Card<CreatorCard>();
                yield return ModelDb.Card<TransformCard>();
                yield return ModelDb.Card<RestraintCard>();
                yield break;
            }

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

    public override IReadOnlyList<RelicModel> StartingRelics
    {
        get
        {
            if (Debug.AutoPilot.AllRelics)
            {
                return new RelicModel[]
                {
                    ModelDb.Relic<Relics.LimiterEarrings>(),
                    ModelDb.Relic<Relics.NanoRepairRelic>(),
                    ModelDb.Relic<Relics.SpaceshipKeyRelic>(),
                    ModelDb.Relic<Relics.WeaponizationAmplifierRelic>(),
                    ModelDb.Relic<Relics.SecondPersonaRelic>(),
                    ModelDb.Relic<Relics.GoldenDarknessRelic>(),
                    ModelDb.Relic<Relics.LimiterReleaseRelic>(),
                    ModelDb.Relic<Relics.PlanetaryArmorRelic>(),
                    ModelDb.Relic<Relics.LunatiqueRelic>(),
                    ModelDb.Relic<Relics.DarknessCoreRelic>()
                };
            }

            return new[] { ModelDb.Relic<Relics.LimiterEarrings>() };
        }
    }

    public override float AttackAnimDelay => 0.15f;

    public override float CastAnimDelay => 0.15f;

    public override List<string> GetArchitectAttackVfx() => new();
}
