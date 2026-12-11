using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace YamiMod.Game.Content.Events;

/// <summary>事件·镜中的金色之闇：获得深渊契约或自制心。</summary>
public sealed class GoldenDarknessMirrorEvent : YamiEventModel
{
    public override List<(string, string)> Localization => new()
    {
        ($"{Id.Entry}.title", "镜中的金色之闇"),
        ($"{Id.Entry}.pages.INITIAL.description",
            "镜面里的另一个你没有笑。她伸出手，掌心浮着一枚暗金色的契约。"),
        ($"{Id.Entry}.pages.FINISHED.description", "你做出了选择。"),
        ($"{Id.Entry}.pages.INITIAL.options.CONTRACT.title", "签下契约"),
        ($"{Id.Entry}.pages.INITIAL.options.CONTRACT.description", "获得「深渊契约」。"),
        ($"{Id.Entry}.pages.INITIAL.options.DISCIPLINE.title", "保持自制"),
        ($"{Id.Entry}.pages.INITIAL.options.DISCIPLINE.description", "获得「自制心」。"),
        ($"{Id.Entry}.pages.INITIAL.options.LEAVE.title", "离开"),
        ($"{Id.Entry}.pages.INITIAL.options.LEAVE.description", "什么也不做。")
    };

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        return new[]
        {
            Option(() => AddCard<Cards.AbyssContractCard>(), OptionLoc("CONTRACT", "title"), OptionLoc("CONTRACT", "description"), Array.Empty<IHoverTip>()),
            Option(() => AddCard<Cards.SelfDisciplineCard>(), OptionLoc("DISCIPLINE", "title"), OptionLoc("DISCIPLINE", "description"), Array.Empty<IHoverTip>()),
            Option(OnLeave, OptionLoc("LEAVE", "title"), OptionLoc("LEAVE", "description"), Array.Empty<IHoverTip>())
        };
    }

    private LocString OptionLoc(string option, string field) =>
        new("events", $"{Id.Entry}.pages.INITIAL.options.{option}.{field}");

    private Task AddCard<TCard>() where TCard : CardModel
    {
        var card = ModelDb.Card<TCard>().ToMutable();
        card.Owner = Owner!;
        var deck = Owner!.Deck;
        deck.AddInternal(card, deck.Cards.Count, silent: true);
        deck.InvokeCardAddFinished();
        MegaCrit.Sts2.Core.Logging.Log.Info($"[YamiMod] event card added to deck: {card.Id}", 1);
        SetEventFinished(PageDescription("FINISHED"));
        return Task.CompletedTask;
    }

    private Task OnLeave()
    {
        SetEventFinished(PageDescription("FINISHED"));
        return Task.CompletedTask;
    }
}
