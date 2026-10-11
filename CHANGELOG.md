# 变更记录

本文件记录玩家可感知的发行变化。版本以[模组清单](STS2-Ayaka.json)为唯一来源；Release工作流提取对应版本段作为发行说明。开发过程与设计调整见[技术历史](docs/history/README.md)，当前发布状态见[STATUS](STATUS.md)。

## [Unreleased]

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
