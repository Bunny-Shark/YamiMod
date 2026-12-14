# 美术生成工作区

这个目录用于本地的生图 API 配置、参考图和生成结果，**不要提交到仓库**。

## 目录

```text
art/
├─ .env                 # 生图 API 配置（已 gitignore）
├─ references/          # 参考图放这里
│  ├─ normal.png        # 普通形态（人形 / 小暗）
│  └─ darkness.png      # darkness / 暗堕形态
├─ prompts/             # 提示词手册（入库）
│  ├─ prompt-bible.md   # 角色设定、世界观、STS2 专属槽位
│  ├─ cards.json        # 88 张卡图逐卡 scene/background
│  └─ assets.json       # Power/遗物/事件/角色/STS2 图标
└─ generated/           # 生成结果（已 gitignore）
   ├─ cards/
   ├─ powers/
   ├─ relics/
   ├─ events/
   └─ character/
```

## 参考图

请把 2 张图放进 `art/references/`：

| 文件名 | 内容 |
|---|---|
| `normal.png` | 普通形态 / 人形的小暗（伊芙） |
| `darkness.png` | darkness / 暗堕形态 |

建议：

- PNG，分辨率尽量高（1024 以上）。
- 正面或半身，人物主体清晰。
- 背景简单或透明都可以，主要是给图生图做角色一致性参考。

## 生成结果命名

```text
generated/cards/yamimod-slash_card.png
generated/powers/yamimod-darkness_power.png
generated/relics/yamimod-limiter_earrings_relic.png
generated/events/yamimod-taiyaki_stall_event.png
generated/character/yamimod-character_select_icon.png
```

我会按这个命名把图片接进 mod。

## 密钥

`art/.env` 已经被 `.gitignore` 忽略。不要提交它，也不要把 key 发到聊天里。

## 当前生成进度（2026-12-14）

| 类别 | 已生成 | 备注 |
|---|---|---|
| 卡图 | 88 / 88 | 全套按新提示词重画：常态用成人女性/中性服装，暗堕用覆盖式黑皮战斗服；头发武器化卡单独写场景 |
| Power 图标 | 7 / 7 | 全部完成 |
| 遗物图标 | 14 / 14 | 全部完成 |
| 事件立绘 | 5 / 5 | 全部完成并通过 `CustomArtPatch` 接入 |
| 角色 | 9 项 | 选择立绘/顶栏/锁定版/选择背景/地图标记/能量球/卡面费用/描边/猜拳手势 |
| STS2 专属图标 | 6 / 6 | 能量球、卡面费用、4 个猜拳手势、描边、地图标记 |

全部资产已生成完毕。游戏内实测：`Missing sprite: 0`，50 个 Harmony patch 全部生效。

- 可运行时替换（`Texture2D`）：卡图、Power、遗物、事件立绘、顶栏头像、描边、猜拳手势、卡面费用。
- `YamiMod.pck`：选人立绘、锁定版、地图标记已打进 pck，运行时用 `ResourceLoader.Load<CompressedTexture2D>` 读取。
- 选人背景：在 `NCharacterSelectButton.Select/Deselect` 时往 `_bgContainer` 叠加全屏背景 + 右侧全身立绘。
- 战斗角色：隐藏铁甲战士 spine，换成透明战斗立绘 + 呼吸浮动；攻击/施法暂时没有骨骼动画。
- `build/pack-art.ps1` 会用 Godot 4.5 导入 PNG 并重新生成 `YamiMod.pck`，`package.ps1` 会自动调用它。

想重画某类资产：

```bash
python art/generate_art.py --events --workers 1
python art/generate_art.py --select
python art/generate_art.py --character
python art/generate_art.py --cards --rarity basic,common,uncommon,rare,token,event,curse --force --workers 2
```

脚本会自动跳过已存在的文件。

## 已接入的加载方式

- 卡图：`YamiCardModel.CustomPortrait` 直接从 `mods/YamiMod/art/cards/<entry>.png` 读盘。
- Power / 遗物 / 角色顶栏 / 描边 / 猜拳手势 / 卡面费用 / 事件立绘：`CustomArtPatch` 用 `Image.LoadFromFile` + `ImageTexture` 覆盖图标。
- `build/package.ps1` 会把 `art/generated` 一起复制进 mod 包。

