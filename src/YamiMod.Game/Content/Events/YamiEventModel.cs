using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Runs;

namespace YamiMod.Game.Content.Events;

/// <summary>
/// 本 mod 事件基类：阶段一没有自己的事件立绘，借用原版角色选择图作为占位，
/// 避免缺图导致的 AssetLoadException 让事件界面无法打开。
///
/// 目前事件选项与获得卡牌可运行，但 AutoSlayer 在事件结束后的
/// proceed 转场仍会卡住；在人工确认恢复正常前，默认不让它们进入普通事件池，
/// 只用 autopilot.txt 的 event-test 在开发环境强制测试。
/// </summary>
public abstract class YamiEventModel : CustomEventModel
{
    public override string CustomInitialPortraitPath =>
        ImageHelper.GetImagePath("packed/character_select/char_select_ironclad.png");

    public override bool IsAllowed(IRunState runState) => Debug.AutoPilot.EventTest;
}
