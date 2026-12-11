using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace YamiMod.Game.Content.Events;

/// <summary>事件·纳米实验室：获得纳米增殖或自我复制。</summary>
public sealed class NanoLaboratoryEvent : YamiEventModel
{
    public override List<(string, string)> Localization => new()
    {
        ($"{Id.Entry}.title", "纳米实验室"),
        ($"{Id.Entry}.pages.INITIAL.description",
            "废弃的实验台上还亮着培养舱。纳米机械在液体里缓慢旋转，等待新的指令。"),
        ($"{Id.Entry}.pages.FINISHED.description", "你带走了实验数据。"),
        ($"{Id.Entry}.pages.INITIAL.options.PROLIFERATION.title", "注入纳米增殖"),
        ($"{Id.Entry}.pages.INITIAL.options.PROLIFERATION.description", "获得「纳米增殖」。"),
        ($"{Id.Entry}.pages.INITIAL.options.COPY.title", "启动自我复制"),
        ($"{Id.Entry}.pages.INITIAL.options.COPY.description", "获得「自我复制」。"),
        ($"{Id.Entry}.pages.INITIAL.options.LEAVE.title", "离开"),
        ($"{Id.Entry}.pages.INITIAL.options.LEAVE.description", "什么也不做。")
    };

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        return new[]
        {
            Option(() => AddCard<Cards.NanoProliferationCard>(), OptionLoc("PROLIFERATION", "title"), OptionLoc("PROLIFERATION", "description"), Array.Empty<IHoverTip>()),
            Option(() => AddCard<Cards.SelfCopyCard>(), OptionLoc("COPY", "title"), OptionLoc("COPY", "description"), Array.Empty<IHoverTip>()),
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
