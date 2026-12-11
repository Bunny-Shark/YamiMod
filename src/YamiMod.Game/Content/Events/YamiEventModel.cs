using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Helpers;

namespace YamiMod.Game.Content.Events;

/// <summary>
/// 本 mod 事件基类：阶段一没有自己的事件立绘，借用原版角色选择图作为占位，
/// 避免缺图导致的 AssetLoadException 让事件界面无法打开。
/// </summary>
public abstract class YamiEventModel : CustomEventModel
{
    public override string CustomInitialPortraitPath =>
        ImageHelper.GetImagePath("packed/character_select/char_select_ironclad.png");
}
