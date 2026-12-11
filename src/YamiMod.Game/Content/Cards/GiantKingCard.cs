using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>
/// 巨人王：3 费能力。召唤巨人王：全体 6 伤；召唤时本回合每打出 1 张 token +2（最多 +6），
/// 持续 2 回合。
/// </summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class GiantKingCard : YamiCardModel
{
    public GiantKingCard()
        : base(3, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override string CardTitle => "巨人王";

    public override string CardDescription =>
        "召唤巨人王：回合结束对全体造成 {Damage:diff()} 点伤害；召唤时本回合每打出 1 张「水刃」+2（最多 +6），持续 2 回合。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("Damage", 6)
    };

    protected override void OnUpgrade() => DynamicVars["Damage"].UpgradeValueBy(2);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        var state = StateOf(cardPlay);
        var bonus = Math.Min(state.Turn.TokensPlayed * 2, 6);
        AddSummon(cardPlay, "giant_king", DynamicVars["Damage"].IntValue + bonus, 2, hitsAll: true);
    }
}
