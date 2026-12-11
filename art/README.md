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

## 当前生成进度（2026-12-12）

| 类别 | 已生成 | 备注 |
|---|---|---|
| 卡图 | 88 / 88 | 逐卡详细 prompt 已写好；旧图可直接用，需要时加 `--force` 重生成 |
| Power 图标 | 4 / 7 | 黑暗、暗堕、飞行、自我；缺深渊之核、黄金之闇、造物主 |
| 遗物图标 | 1 / 14 | 限制器耳饰；其余待生成 |
| 事件立绘 | 0 / 5 | 待生成 |
| 角色 | 选择图标 1 | 顶栏图标/锁定版/背景/地图标记待生成 |
| STS2 专属图标 | 0 / 6 | 能量球、卡面费用、猜拳手势、描边、地图标记 |

当前 API 额度已耗尽：

```text
token remain quota: 0.005000, need quota: 0.045000
```

请给 `art/.env` 换一个有余量的 key，或给当前 key 充值。然后继续运行：

```bash
python art/generate_art.py --powers  --workers 1
python art/generate_art.py --relics  --workers 1
python art/generate_art.py --events  --workers 1
python art/generate_art.py --character
```

卡图想用新的详细描述重画：

```bash
python art/generate_art.py --cards --rarity basic,common,uncommon,rare,token,event,curse --force --workers 2
```

脚本会自动跳过已存在的文件。

## 已接入的加载方式

- 卡图：`YamiCardModel.CustomPortrait` 直接从 `mods/YamiMod/art/cards/<entry>.png` 读盘。
- Power / 遗物 / 角色顶栏 / 事件立绘：`CustomArtPatch` 用 `Image.LoadFromFile` + `ImageTexture` 覆盖图标。
- `build/package.ps1` 会把 `art/generated` 一起复制进 mod 包。

