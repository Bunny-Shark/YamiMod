using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace YamiMod.Game.Content.Events;

/// <summary>
/// 事件·深夜的鲷鱼烧摊：获得事件卡「刚出炉的鲷鱼烧」。
/// 单页两选项的简化版本，主要目的是让事件卡可以实际获得。
/// </summary>
public sealed class TaiyakiStallEvent : YamiEventModel
{
    public TaiyakiStallEvent()
    {
        MegaCrit.Sts2.Core.Logging.Log.Info(
            $"[{ModEntry.ModId}] event constructed, id={Id.Entry}", 1);
    }

    public override List<(string, string)> Localization => new()
    {
        ($"{Id.Entry}.title", "深夜的鲷鱼烧摊"),
        ($"{Id.Entry}.pages.INITIAL.description",
            "街角亮着一盏小灯。摊主把刚出炉的鲷鱼烧递过来，热气在夜色里散开。"),
        ($"{Id.Entry}.pages.FINISHED.description", "你带着温热的鲷鱼烧离开了小摊。"),
        ($"{Id.Entry}.pages.INITIAL.options.EAT.title", "吃一个"),
        ($"{Id.Entry}.pages.INITIAL.options.EAT.description",
            "获得「刚出炉的鲷鱼烧」。"),
        ($"{Id.Entry}.pages.INITIAL.options.LEAVE.title", "离开"),
        ($"{Id.Entry}.pages.INITIAL.options.LEAVE.description", "什么也不做。")
    };

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        return new[]
        {
            Option(OnEat, OptionLoc("EAT", "title"), OptionLoc("EAT", "description"), Array.Empty<IHoverTip>()),
            Option(OnLeave, OptionLoc("LEAVE", "title"), OptionLoc("LEAVE", "description"), Array.Empty<IHoverTip>())
        };
    }

    private LocString OptionLoc(string option, string field) =>
        new("events", $"{Id.Entry}.pages.INITIAL.options.{option}.{field}");

    private Task OnEat()
    {
        var card = ModelDb.Card<Cards.FreshTaiyakiCard>().ToMutable();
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
