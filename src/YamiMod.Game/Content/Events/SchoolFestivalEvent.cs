using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace YamiMod.Game.Content.Events;

/// <summary>事件·学园祭的邀请：获得朋友的便当或学园祭照片。</summary>
public sealed class SchoolFestivalEvent : YamiEventModel
{
    public override List<(string, string)> Localization => new()
    {
        ($"{Id.Entry}.title", "学园祭的邀请"),
        ($"{Id.Entry}.pages.INITIAL.description",
            "走廊里飘着烤面包的香味。有人把一张手写的邀请函塞到你手里。"),
        ($"{Id.Entry}.pages.FINISHED.description", "你收下了那份热闹。"),
        ($"{Id.Entry}.pages.INITIAL.options.LUNCH.title", "收下便当"),
        ($"{Id.Entry}.pages.INITIAL.options.LUNCH.description", "获得「朋友的便当」。"),
        ($"{Id.Entry}.pages.INITIAL.options.PHOTO.title", "拍一张照片"),
        ($"{Id.Entry}.pages.INITIAL.options.PHOTO.description", "获得「学园祭照片」。"),
        ($"{Id.Entry}.pages.INITIAL.options.LEAVE.title", "离开"),
        ($"{Id.Entry}.pages.INITIAL.options.LEAVE.description", "什么也不做。")
    };

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        return new[]
        {
            Option(() => AddCard<Cards.FriendLunchCard>(), OptionLoc("LUNCH", "title"), OptionLoc("LUNCH", "description"), Array.Empty<IHoverTip>()),
            Option(() => AddCard<Cards.FestivalPhotoCard>(), OptionLoc("PHOTO", "title"), OptionLoc("PHOTO", "description"), Array.Empty<IHoverTip>()),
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
