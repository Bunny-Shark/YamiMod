using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace YamiMod.Game.Content.Events;

/// <summary>事件·露娜提克号残骸：获得虫洞发生器、曲率残骸或星图。</summary>
public sealed class LunatiqueWreckEvent : YamiEventModel
{
    public override List<(string, string)> Localization => new()
    {
        ($"{Id.Entry}.title", "露娜提克号残骸"),
        ($"{Id.Entry}.pages.INITIAL.description",
            "锈蚀的舰体半埋在沙里，舱门还亮着微弱的蓝光。里面散落着几件还能用的装置。"),
        ($"{Id.Entry}.pages.FINISHED.description", "你带着找到的装置离开了残骸。"),
        ($"{Id.Entry}.pages.INITIAL.options.GENERATOR.title", "拿走虫洞发生器"),
        ($"{Id.Entry}.pages.INITIAL.options.GENERATOR.description", "获得「虫洞发生器」。"),
        ($"{Id.Entry}.pages.INITIAL.options.WRECK.title", "检查曲率残骸"),
        ($"{Id.Entry}.pages.INITIAL.options.WRECK.description", "获得「曲率残骸」。"),
        ($"{Id.Entry}.pages.INITIAL.options.CHART.title", "带走星图"),
        ($"{Id.Entry}.pages.INITIAL.options.CHART.description", "获得「星图」。"),
        ($"{Id.Entry}.pages.INITIAL.options.LEAVE.title", "离开"),
        ($"{Id.Entry}.pages.INITIAL.options.LEAVE.description", "什么也不做。")
    };

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        return new[]
        {
            Option(() => AddCard<Cards.WormholeGeneratorCard>(), OptionLoc("GENERATOR", "title"), OptionLoc("GENERATOR", "description"), Array.Empty<IHoverTip>()),
            Option(() => AddCard<Cards.CurvatureWreckCard>(), OptionLoc("WRECK", "title"), OptionLoc("WRECK", "description"), Array.Empty<IHoverTip>()),
            Option(() => AddCard<Cards.StarChartCard>(), OptionLoc("CHART", "title"), OptionLoc("CHART", "description"), Array.Empty<IHoverTip>()),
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
