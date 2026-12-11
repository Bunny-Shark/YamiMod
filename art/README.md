# 美术生成工作区

这个目录用于本地的生图 API 配置、参考图和生成结果，**不要提交到仓库**。

## 目录

```text
art/
├─ .env                 # 生图 API 配置（已 gitignore）
├─ references/          # 参考图放这里
│  ├─ normal.png        # 普通形态（人形 / 小暗）
│  └─ darkness.png      # darkness / 暗堕形态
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
