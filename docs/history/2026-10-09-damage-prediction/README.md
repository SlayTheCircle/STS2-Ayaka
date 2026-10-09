# F03：攻击伤害预测测试与设计评估

日期：2026-10-09。维护者要求在修复F01后，对F03开展自主测试和设计评估。本专题研究正式验收环境中黄色攻击预估与实际伤害不一致的问题；调查阶段不实施生产兼容层，也不部署。

| 文档 | 职责 |
|---|---|
| [设计评估](design.md) | 方案取舍、预测状态归属、版本边界和实施验收条件 |
| [验证记录](validation.md) | 实际预测器与原版出牌对照、状态纯度、证据及未验证部分 |

原始反馈和F01处理见[验收后专题](../2026-10-08-object-review/acceptance-followups.md)。当前状态由[STATUS](../../../STATUS.md)维护。

## 依据版本

| 项目 | 已核对版本 |
|---|---|
| 本轮实测游戏管线 | 0.111.0重建Godot隔离宿主，使用同版本配对引用 |
| 运行依赖 | RitsuLib 0.6.7；测试工具以0.6.6接口配对编译 |
| 本轮实测预测器 | 正式安装的RandomForeseer 0.13.18原始DLL及工坊Loader副本 |
| 上游源码 | 提交`d17ff4e7de6036dee9db89d47d10c5f2d2334fd9`，与安装包build-info一致 |
| 旧目标边界 | 游戏0.107.1配对宿主，工坊Loader选择RandomForeseer 0.8.4 |

上游说明预测通过独立镜像执行卡牌效果，不执行真实OnPlay，通用推断有明确覆盖边界：[卡牌镜像说明](https://github.com/hotwords123/StS2.RandomForeseer/blob/d17ff4e7de6036dee9db89d47d10c5f2d2334fd9/docs/mirrors/card-on-play.md)。模型状态与历史的处理原则见[钩子镜像说明](https://github.com/hotwords123/StS2.RandomForeseer/blob/d17ff4e7de6036dee9db89d47d10c5f2d2334fd9/docs/hooks/overview.md)。本专题的绫华偏差结论来自实际DLL调用及真实CardPlay，不能仅凭上游文档推断本仓已兼容。

## 实施与后续

维护者随后授权独立模块实施，并要求同时适配0.107.1／0.8.4与0.111.0／0.13.18，预测器缺席时保持角色加载和玩法。现行接入契约见[可选伤害预测](../../dev/damage-prediction.md)，本次实施证据见[实施验证](implementation.md)。

已发布兄弟角色的同类缺口分别登记为[迪希雅#1](https://github.com/SlayTheCircle/STS2-Dehya/issues/1)、[娜维娅#2](https://github.com/SlayTheCircle/STS2-Navia/issues/2)、[夏洛蒂#1](https://github.com/SlayTheCircle/STS2-Charlotte/issues/1)。Issue结论基于源码和已发布DLL，未声称完成三个角色的实机复现；此次只实施绫华兼容模块。
