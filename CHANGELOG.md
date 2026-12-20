# 变更记录

本文件记录玩家可感知的发行变化。版本以[模组清单](STS2-Ayaka.json)为唯一来源；Release工作流提取对应版本段作为发行说明。开发过程与设计调整见[技术历史](docs/history/README.md)，当前发布状态见[STATUS](STATUS.md)。

## [Unreleased]

## [0.4.2] - 2026-12-20

### 工坊摘要 / Workshop summary

适配游戏测试版 0.115.0、RitsuLib 0.6.24+ 与 Random Foreseer 0.20.x，保留正式版 0.111.1 支持。

Adapt for game Beta 0.115.0, RitsuLib 0.6.24+, and Random Foreseer 0.20.x while keeping stable 0.111.1 support.

### 兼容 / Compatibility

- 支持游戏正式版 0.111.1 和测试版 0.115.0，最低依赖 RitsuLib 0.6.24（Beta 0.115.0 沿用 RitsuLib 0.114.0 ABI 基线）。
- Supports game versions 0.111.1 stable and 0.115.0 beta. Requires RitsuLib 0.6.24 or newer (beta 0.115.0 uses the RitsuLib 0.114.0 ABI baseline).
- 可选的 Random Foreseer 适配在测试版切换为 0.20.x 系列（正式版保持 0.13.21 起的 0.13.x）；适配会检查接口，遇到不兼容版本时角色仍可游玩。
- Updates the optional Random Foreseer adapter on beta to the 0.20.x series (stable remains 0.13.x starting at 0.13.21). The character remains playable if the prediction adapter cannot bind.

## [0.4.1] - 2026-11-30

### 兼容 / Compatibility

- 支持游戏正式版 0.111.1 和测试版 0.114.0，依赖 RitsuLib 0.6.16 或更高版本。
- Supports game versions 0.111.1 stable and 0.114.0 beta. Requires RitsuLib 0.6.16 or newer.
- 可选的 Random Foreseer 适配已在正式版 0.13.21 和测试版 0.17.1 验证。适配会检查接口，遇到不兼容版本时角色仍可游玩。
- Optional Random Foreseer integration was verified with 0.13.21 on stable and 0.17.1 on beta. The character remains playable if the prediction adapter cannot bind.
- 更新了祭典面具的升级接入与换目标预测。
- Updates Festival Mask upgrade integration and prediction when switching drag targets.

## [0.4.0] - 2026-11-19

### Added

- 新增完整韩文游戏内文本，覆盖卡牌、能力、遗物、药水、事件、世界线、先古对话、关键词与选牌提示；新增 `kor` 本地化表及三语键集、占位符和标签校验。已根据中韩对译审阅表修订术语、角色介绍、事件标题与拼写，实际界面排版仍待后续验收。
- Add Korean in-game text for cards, powers, relics, potions, events, the worldline, Ancient dialogues, keywords, and selection prompts. Add `kor` localization tables and trilingual key, placeholder, and tag validation. Incorporate reviewed Korean corrections to terminology, the character description, an event title, and spelling; in-game layout verification remains pending.

### Compatibility

- 本版支持游戏 0.107.1／0.113.1，最低依赖 RitsuLib 0.6.12；不包含 0.113.0 变体。
- Targets game 0.107.1 / 0.113.1 and requires RitsuLib 0.6.12 or newer. No 0.113.0 variant is included.

## [0.3.1] - 2026-11-14

### Compatibility

- 将活跃游戏目标调整为 0.107.1／0.113.0，升级 RitsuLib 最低依赖至 0.6.12，并更新变体打包与构建配置。
- Target game versions 0.107.1 / 0.113.0, require RitsuLib 0.6.12 or newer, and update variant packaging and build configuration.
- 测试分支以 0.113.0 替代 0.111.0；保留 0.107.1 稳定分支支持。更新前请关闭游戏，并先更新 RitsuLib。
- The beta target moves from 0.111.0 to 0.113.0 while stable 0.107.1 remains supported. Close the game and update RitsuLib before installing.


## [0.3.0] - 2026-10-27

游戏目标为0.107.1／0.111.0，依赖RitsuLib >= 0.6.6；工坊安装包自动选择对应游戏变体。完整对照见[数值调整设计](docs/history/design/2026-10-27-balance-adjustments.md)和[现行卡表](docs/design/cards.md)。

### 变更

- 招架防御改为一次性格挡技能（11／16点），防御牌光环整体移交弱点防御；弱点防御降为普通1费能力，防御牌无条件额外获得4／6点格挡，解决[工坊反馈 #1](https://github.com/SlayTheCircle/STS2-Ayaka/issues/1)。
- 居合拔刀升为稀有并自带消耗，回收牌免费窗口缩回本回合内（防无限循环）；以静制动升为稀有0费并新增下回合抽1／2张，升级不再获得保留。
- 霜见雪关扉去掉虚无：回合末结算伤害后保留在手，不再自耗；成长复制品改由外部消耗效果触发。
- 霜风重临改为按弃牌堆门扉数结算并降为1费；落樱飞雪整句重写为将至多2张手牌变化为霜见雪关扉；斩破长空回合末返还的门扉改置入手牌。
- 白鹭垂怜每组奖励由抽1张牌改为恢复1点能量；冰华护体新增获得4／6点格挡；落雪如灰每张伤害降为1点、升级改为0费。
- 背水一战、霜雪誓约降回罕见；心沉如水0费（升级抽6）、凌冬不凋1费、以轻驭重1费（升级0费）、雪漫山门3费且消耗上限降为3张、霜风锐势1费（伤害+4／+6）。

### 修复

- 有得有失轻击段易伤改为自身获得（原实现误给目标），双语文本同步修正。
- 冰封千里回合开始的消耗、孤注一掷重击的丢弃均为必发，不再是可选。
- 弱点防御现正确携带防御标签，可触发冰华绚烂等防御系联动。
- 孤注一掷轻击的费用上升状态改用专属图标，不再显示原版预借时间图标；费用与回合末清理机制不变。
- 霜风重临在弃牌堆没有霜见雪关扉时，伤害预览不再错误叠加力量与易伤；实际伤害规则不变。
- 弱点防御的状态栏名称与图标现与卡牌一致；斩破长空双语卡面已同步为门扉置入手牌。

### 已知限制与后续

- 本版先以playtest测试包交设计者试玩；试玩反馈及霜风锐势基础+4的数值签核已收口，工坊／GitHub正式发布按最终验收流程进行。
- 场景断言与双目标编译已通过；本机实机冒烟未执行，真实联机与完整旧存档恢复维持既有边界，详见[STATUS](STATUS.md)。

### English summary

- Parry Defense becomes a one-shot Block skill (11/16); the Defend aura moves to Weak Point Defense, now a common 1-cost power granting 4/6 Block unconditionally, resolving [workshop feedback #1](https://github.com/SlayTheCircle/STS2-Ayaka/issues/1).
- Iai Draw is Rare with Exhaust and its recovery discount now expires at end of turn (anti-loop). Stillness Stance is Rare, 0-cost, draws 1/2 next turn and no longer upgrades into Retain.
- Frostveil Gate loses Ethereal: it stays in hand after its end-of-turn damage; growth copies now come only from external Exhaust effects.
- Frostwind Return counts discard-pile Gates at 1 cost; Falling Cherry Snow transforms up to 2 hand cards into Gates; Sky Cleaver's returned Gate goes to hand.
- Heron's Compassion recovers 1 energy per pair; Frostbloom Guard gains 4/6 Block; Ashfall Sweep deals 1 per card and upgrades to 0 cost. Several rarity/cost adjustments round out the list.
- Give and Take's Light Hit now applies Vulnerable to yourself (implementation matched the wrong target). Frozen Miles' exhaust and All-in Gamble's Heavy discard are now mandatory.
- Weak Point Defense now carries the Defend tag and triggers Defend synergies such as Frostbloom Brilliance. All-in Gamble's Light cost increase uses its own icon without changing the Borrowed Time mechanics.
- Frostwind Return no longer adds Strength or Vulnerable to its preview when there are no Frostveil Gates and therefore no hits; actual damage rules are unchanged.
- Weak Point Defense now shows its own Power name and icon. Sky Cleaver's bilingual text correctly places Frostveil Gate into hand.

## [0.2.0] - 2026-10-20

游戏目标为0.107.1／0.111.0，依赖RitsuLib >= 0.6.6；工坊安装包自动选择对应游戏变体。

### 新增

- 五张联机专属卡：白鹭邀舞、霜刃相迎、奉行礼数、扇底春风、华宴共赏，配套双语文本、卡图与状态图标。定向支援仅能选择另一名存活玩家。
- 霜刃相迎为每位其他玩家分别保留一次触发额度；华宴共赏的基础／升级版均无加伤上限，加伤覆盖下一张攻击牌的所有伤害段。

### 变更

- 按新稿调整20张卡的费用、数值、稀有度与效果，完整对照见[平衡与联机设计](docs/history/design/2026-10-20-balance-and-multiplayer.md)和[现行卡表](docs/design/cards.md)。
- 冰消雪融改为每消耗3张任意卡回能的能力；日日精进给予普通力量；屏息凝神每张防御均触发。
- 霜见雪关扉增加虚无，回合末先伤害，再消耗并生成成长复制品；霜雪誓约改为随机伤害，凛冬刺骨按已有易伤的3／4倍伤害或首次施加易伤。
- 居合拔刀两档均保留，可从抽牌堆和弃牌堆回收；回收牌仅免费到下次打出。流转不息在正常抽牌前从抽牌堆直接加入打击和防御。
- 神里剑道基础／升级阈值为3／2；冰华护体生成牌改入抽牌堆。出其不意基础伤害维持16。
- 冰华舞步／落雪成灰展示名改为冰封舞步／落雪如灰，既有存档身份不变；冰封舞步不再属于冰华系。
- 一试锋芒、白鹭之愿退出卡池、变牌和战斗生成；保留旧身份与资源供旧存档识别。现有91张卡及1张生成状态牌。

### 已知限制与后续

- 招架防御与弱点防御的收益及稀有度定位作为[后续平衡工作 #1](https://github.com/SlayTheCircle/STS2-Ayaka/issues/1)跟进，本版保持已确认效果。
- 新增联机机制通过离线三玩家实际命令验证；真实主机／客户端同步、新增美术画面及完整旧存档恢复仍待实机复验，详见[验收记录](docs/history/2026-10-20-release-candidate/README.md)。

### English summary

- Adds five multiplayer-only cards, bilingual text, card art and four Power icons. Support targets another living player. Frostblade Welcome tracks each other player separately; Shared Feast has no cap and boosts every hit of the next Attack card.
- Rebalances 20 cards, adds Ethereal to Frostveil Gate, changes Frostvow to random damage, and makes Daily Diligence grant ordinary Strength. Thawing Snow grants Energy for every three Exhausts.
- Iai Draw retains and retrieves from both draw/discard piles, with a one-play discount. Kamisato Sword Art uses thresholds of 3/2. Retires Test the Edge and Heron's Wish while preserving their old model identities.
- The balance comparison between Parry Defense and Weak Point Defense is deferred to [backlog #1](https://github.com/SlayTheCircle/STS2-Ayaka/issues/1). Multiplayer command checks used offline three-player fixtures; actual Host/Client synchronization, new in-game visuals and full legacy-save recovery remain unverified. See [STATUS](STATUS.md) for evidence and reload limits.

## [0.1.0] - 2026-10-11

神里绫华角色模组首次发行。支持的游戏目标为0.107.1／0.111.0，依赖RitsuLib >= 0.6.6；工坊安装包自动选择对应游戏变体。

### 新增

- 神里绫华可玩角色，围绕轻击／重击、打击／防御强化与霜见雪关扉展开战斗；初始遗物显示下一张牌的轻重判定。
- 88张设计卡牌与1张生成状态牌、5件遗物、3种药水。
- 3个专属事件、2个原版事件追加选项、世界线四章及9族先古的51行专属对话。
- 简体中文与英文本地化、术语悬浮、生成牌卡面提示与家族范围说明。
- 角色肖像、战斗姿态、地图标记、四种联机手势及独立能力图标；卡框采用方案B樱花浅粉，能量球与拖尾沿用浅紫粉主题。
- 可选Random Foreseer精确预测兼容：游戏0.111.0对应0.13.18，游戏0.107.1对应0.8.4。未安装预测器时可正常游玩。

### 变更与修复

- 全部手动选牌允许选0张跳过；修复轻重击触发、跨战斗状态、门扉保留与复制、定向抽牌及叠层收益等开发期问题。
- 日日精进升级为0费，每张打击仍提供2点临时力量；居合拔刀成功回收的牌0费直到下次打出；刀剑乱舞每次实际重击叠加打击加伤后消耗自身一次，轻击及抑制时不消耗。
- 清理重复关键词说明，补齐卡牌、遗物、药水和配套能力的双语术语提示。

### 支持范围与已知限制

- 目标平台为Windows／Steam；多人不在首发已确认支持范围内。
- 精确预测仅覆盖已适配版本与路径；未知版本、未决选择和未覆盖联动不提供该次精确预测。
- 部分战斗内计数在中途读档时会重置，可能影响当轮遗物或轻重击触发；具体证据边界见[STATUS](STATUS.md)。
- 居合拔刀升级维持当前不带保留的行为。最近三卡调整与视觉修复尚无新增发行游戏专项复验记录；已有验收范围见[STATUS](STATUS.md)。

### English summary

- Initial Ayaka character release: 88 designed cards plus 1 generated Status, 5 relics, 3 potions, 3 exclusive events, 2 additional vanilla event options, a four-chapter worldline and 51 dialogue lines across 9 Ancient families.
- Light/Heavy effects, Strike/Defend synergies, persistent frost Status cards, bilingual text and expanded tooltips. Sakura-pink card frames with a lavender-pink energy theme.
- Optional Random Foreseer integration for 0.13.18 on game 0.111.0 and 0.8.4 on game 0.107.1. Requires RitsuLib >= 0.6.6; Workshop packages select the matching game variant.
- Upgraded Daily Diligence costs 0; Iai Draw discounts successfully retrieved cards until their next play; Sword Flurry stacks its Strike bonus on each actual Heavy effect and exhausts itself once afterward.
- Windows/Steam is the target platform. Multiplayer is outside the confirmed initial support scope. Mid-combat reloads may reset some counters; exact prediction excludes unsupported paths and pending selections. Upgraded Iai Draw has no Retain. The latest three-card changes and visual fixes have not received a new dedicated in-game verification record.
