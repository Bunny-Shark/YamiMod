using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Timeline;

namespace YamiMod.Game.Content.Epochs;

/// <summary>
/// 角色解锁用的时间线节点。没有 epoch，自定义角色不会出现在选人界面
/// （UnlockState.Characters 用 IsEpochRevealed 过滤，见 ModelDb/UnlockState 反编译）。
///
/// 放在最早的时代、位置 0，避免与官方节点冲突。
/// </summary>
public sealed class YamiEpoch : EpochModel
{
    public override string Id => "YAMI_EPOCH";

    public override EpochEra Era => EpochEra.Seeds0;

    public override int EraPosition => 0;

    public override string StoryId => "yami";

    /// <summary>
    /// 解锁内容。自定义角色默认不可见，这里把角色加进解锁队列。
    /// </summary>
    public override void QueueUnlocks()
    {
        // 空实现即可：epoch 被标记为 revealed 后，角色就会出现在选人界面。
    }
}
