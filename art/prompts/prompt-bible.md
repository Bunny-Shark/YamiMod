# YamiMod 生图提示词手册

> 用途：给 `art/generate_art.py` 提供统一的角色、世界观、背景与《杀戮尖塔 2》风格描述。
> 角色：小暗 / 伊芙（Golden Darkness）。

---

## 1. 角色设定

### 1.1 身份

- 本名：**伊芙（Eve）**
- 别名：**金色之闇（Golden Darkness / 小暗）**
- 定位：宇宙生物兵器 / 顶级杀手，后来成为有自己意志的少女。
- 性格：冷静、寡言、外冷内热；喜欢**鲷鱼烧**和**读书**；不擅长表达感情。
- 能力：身体由纳米机械构成，可以把头发变成刀刃，操纵黑色暗物质与金色光，进入**darkness / 暗堕形态**。

### 1.2 普通形态外观（normal）

- 成年女性，身材纤细（避免幼态描述）。
- **金色长直发**，银色与黑色猫耳发夹。
- **暗红瞳**，表情无口、平静。
- 黑色哥特战斗裙，胸口有**星形镂空**。
- 黑色分离袖、腰间皮带、黑色腿环、黑色长靴。
- 常带道具：**鲷鱼烧**。
- 气质：安静、日常感、克制。

### 1.3 darkfall / 暗堕形态（darkness）

- 同一角色，头发漂浮，红瞳发光。
- 黑色与金色交织的暗物质光环，背后有**黑金色翼状/爪状**能量。
- 手上可出现**红黑色利爪**，黑色碎裂甲片。
- 气质：优雅但压迫感强，像“杀手本能”被完全释放。
- 注意：不是怪物化，仍然是同一个人，只是力量外泄。

### 1.4 常用背景母题

- 黑色尖塔、哥特废墟、破碎石桥、黑色森林。
- 金色月亮 / 金色日食 / 黑色星空。
- 金色几何符文、黑色锁链、悬浮碎石。
- **Sainan 镇**：安静的日本小镇街道、小店、午后阳光、柔和阴影。
- 学园都市的夜晚：学校天台、走廊、学园祭灯笼。
- 鲷鱼烧摊的暖色灯光。
- 镜中世界 / 异空间 / 虫洞。
- 纳米实验室、宇宙船残骸。

---

## 2. 普通形态 prompt（英文，可直接拼进生图）

```text
Yami (Golden Darkness / Eve), a slender adult woman, long straight blonde hair, dark red eyes, expressionless, black gothic battle dress, star-shaped chest cutout, silver and black cat-ear hair clips, holding a taiyaki, walking on a quiet Japanese town street, Sainan town, small shops, warm afternoon sunlight, soft shadows, anime style, detailed background, slice of life atmosphere, masterpiece, best quality
```

> 做卡图时，`holding a taiyaki`、`walking on a quiet Japanese town street` 这些场景句按卡牌替换；外观部分（长直金发、暗红瞳、无口、星形镂空、猫耳发夹、黑哥特战斗裙）固定。

## 3. darkfall 形态 prompt

```text
Yami (Golden Darkness / Eve), Darkness form, an adult woman with long blonde hair, dark red eyes, two black horns, sharp red claws, a fully covering black leather battle outfit with antique gold trim, dynamic pose, anime style, cinematic lighting, detailed background, masterpiece, best quality
```

## 4. 《杀戮尖塔 2》风格 prompt

```text
Slay the Spire 2 card illustration style: hand-painted dark fantasy, painterly brushwork, strong chiaroscuro, limited palette of black, charcoal, antique gold and crimson, slightly gritty ink-and-charcoal texture, clear central silhouette readable at card size, dramatic rim light, atmospheric depth. No text, no UI, no card frame, no border, no watermark, no logo, no 3D render, no photorealistic, no anime screencap, no chibi, no character sheet, no multiple views.
```

## 5. 负面词

```text
Avoid: text, letters, watermark, signature, logo, UI, HUD, card frame, border, low quality, blurry, jpeg artifacts, extra limbs, extra fingers, deformed hands, split image, multiple views, character sheet, chibi, 3D render, photorealistic, anime screencap, modern streetwear, bright saturated colors, clutter, overexposed, duplicate face.
```

---

## 6. 卡图构图规则

- 4:3 横向，主体居中偏左/右，留出卡面裁切余量。
- 一张卡只讲一个动作/一个核心意象，不要塞多个场景。
- 人物占画面 50%–70%；攻击牌要有明确动作线，技能牌要有防御/蓄力/施法姿态，能力牌要有“已部署”的光环/符文。
- 背景服务角色设定：尖塔、金色月亮、哥特废墟、异空间、学园夜晚、鲷鱼烧摊、纳米实验室。
- 不要生成卡名、费用、描述文字。
- 不要生成卡框；卡框由游戏提供。

## 7. 按流派背景

| 流派 | 背景 |
|---|---|
| general | 黑色尖塔庭院，金色月光，碎石与金色余烬 |
| blade | 黑铁锻造场 / 哥特废墟，金色刀光、火星、黑色尖刺 |
| space | 黑色星空、蓝紫色空间裂隙、悬浮碎石、金色星尘 |
| creation | 黑水与黑土工坊，蓝绿色能量、金色几何构造 |
| dark | 金色日食下的哥特深渊，黑色锁链、红黑暗物质、金色符文 |
| curse | 黑色虚空 / 破碎镜面，红黑诅咒纹路 |

## 8. 按卡牌类型的动作

| 类型 | 动作 |
|---|---|
| attack | 明确的攻击动作：挥刀、突进、爪击、投掷、斩击 |
| skill | 防御/闪避/施法/蓄力/读书/屏息等非攻击动作 |
| power | 已部署的光环、悬浮符文、护甲、召唤物、领域 |
| curse | 物品/纹路/破碎镜面，不出现角色 |

## 9. 具体资产规则

### 卡图
- 1024×768 最终图。
- 使用角色参考图（普通 / darkfall）做图生图。
- 每张卡按 `art/prompts/cards.json` 的 `scene` + `background` 生成。

### Power 图标
- 256×256，透明背景。
- 单个符号/物品/能量核心，强剪影，金色+黑色。
- 不出现完整人物，不要卡框。

### 遗物图标
- 256×256，透明背景。
- 单个物件特写：耳饰、鲷鱼烧、书签、黑猫挂饰、拳套、钥匙、核心等。
- 暗黑奇幻物件，磨损质感，金色高光。

### 事件立绘
- 1024×1024。
- 场景插画，不是卡图：摊贩、镜厅、宇宙船残骸、学园祭走廊、纳米实验室。
- 可以出现角色，也可以只画场景/物件。

### 角色选择图标
- 1024×1024。
- 全身/大半身角色立绘，普通形态，暗色背景，金色暗物质光环。
- 不出现文字/UI/卡框。

### 背景 / 地图标记
- 选择背景 1920×1080，哥特城堡 + 金色月亮。
- 地图标记 128×128，透明背景，金色新月/星形符号。

---

## 10. 每张卡的具体描述

完整逐卡 `scene` / `background` 见：

```text
art/prompts/cards.json
```

字段：

```json
{
  "id": "yami.card.slash",
  "name": "斩击",
  "scene": "Yami performs a diagonal sword slash...",
  "background": "a ruined gothic courtyard at night...",
  "form": "normal"
}
```

`form` 可选 `normal` / `darkness` / `none`。`none` 表示画面里不出现角色（纯物件/场景）。
没有条目时使用流派模板。

## 11. 《杀戮尖塔 2》专属资产槽位

这一节描述的是只有 STS2 才有的图片/场景槽位，不是普通插画。做 mod 时它们分别出现在选人界面、顶栏、地图、卡面、猜拳事件和商店/营火里。

### 11.1 角色（`CharacterModel`）

| 属性 | 类型 | 用途 | 我们的输出 |
|---|---|---|---|
| `CharacterSelectIcon` | `CompressedTexture2D` | 选人界面立绘 | `character/yamimod-character_select_icon.png` |
| `CharacterSelectLockedIcon` | `CompressedTexture2D` | 未解锁立绘（灰度） | 由立绘派生 |
| `IconTexture` | `Texture2D` | 顶栏/局内角色头像 | `character/yamimod-character_icon.png` |
| `IconOutlineTexture` | `Texture2D` | 头像高亮描边 | `character/yamimod-character_icon_outline.png` |
| `MapMarker` | `CompressedTexture2D` | 地图上的角色标记 | `character/yamimod-character_map_marker.png` |
| `ArmPointing` / `ArmRock` / `ArmPaper` / `ArmScissors` | `Texture2D` | STS2 猜拳事件手势 | `character/yamimod-arm_*.png` |

补充的 STS2 专属场景/路径（不是单张图，需要 pck 或节点替换）：

- `CharacterSelectBg`：选人界面背景场景，对应 `character/yamimod-character_select_bg.png` 的概念图。
- `CharacterSelectTransitionPath`：进入选人界面的转场。
- `VisualsPath`：战斗中的角色立绘/动画场景。
- `EnergyCounterPath`：能量计数器节点，对应 `character/yamimod-energy_icon.png`。
- `MerchantAnimPath` / `RestSiteAnimPath`：商店与营火的角色动画。
- `TrailPath`：卡牌拖拽轨迹。

### 11.2 卡面（`CardModel`）

| 属性 | 用途 | 说明 |
|---|---|---|
| `Portrait` | 卡图 | 已用 `CustomPortrait` 接入 |
| `EnergyIcon` | 卡牌费用图标 | `character/yamimod-card_energy_icon.png` |
| `Frame` | 卡框 | 黑金卡框，建议后期用 9-slice，不直接生图 |
| `PortraitBorder` | 卡图边框 | 黑金细边 + 四角星 |
| `BannerTexture` | 卡名横幅 | 黑色底、金色描边 |
| `AncientTextBg` / `AncientBorder` | 远古卡文本底/边 | 只在远古卡使用 |

### 11.3 能力 / 遗物 / 事件

| 属性 | 用途 | 输出 |
|---|---|---|
| `PowerModel.Icon` / `BigIcon` | 能力图标 | `powers/yamimod-<entry>.png` |
| `RelicModel.Icon` / `BigIcon` | 遗物图标 | `relics/yamimod-<entry>.png` |
| `RelicModel.IconOutline` | 遗物描边 | `relics/yamimod-<entry>_outline.png` |
| `EventModel.CreateInitialPortrait` | 事件立绘 | `events/yamimod-<entry>.png` |

### 11.4 加载限制

- `Texture2D` 槽位可以用 `Image.LoadFromFile` + `ImageTexture` 运行时替换。
- `CompressedTexture2D` 槽位（`CharacterSelectIcon`、`CharacterSelectLockedIcon`、`MapMarker`）不能直接塞 `ImageTexture`，必须走 `.pck` 里的 `.ctex`，或者替换节点。当前先保留原版占位。

## 12. 资产提示词文件

- 卡图逐卡描述：`art/prompts/cards.json`（88 条，全部卡牌）。
- Power / 遗物 / 事件 / 角色 / STS2 专属槽位：`art/prompts/assets.json`。

`assets.json` 每条字段：

```json
{
  "entry": "ABYSS_CORE_POWER",
  "name": "深渊之核",
  "form": "darkness",
  "desc_zh": "中文设定说明",
  "scene": "English subject description",
  "background": "transparent 或英文背景描述",
  "px": [256, 256]
}
```

生成器会把这些字段拼成完整 prompt；`form` 决定参考图用 `normal.png` 还是 `darkness.png`。
