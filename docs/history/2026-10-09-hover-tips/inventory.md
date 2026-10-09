# F02 全对象扫描清单

2026-10-09工作树快照。判定规则、原版先例与验证边界见[扫描报告](README.md)。已有提示来自实际隔离宿主的模型提示集合；表中卡牌显示基础版提示，升级变化另见报告。缺口分类可能重叠，不把多处出现当多件缺陷。全部对象中英文本均已核对。

此表为修复前清单；后续处置与当前验证见[实施记录](implementation.md)。

## 卡牌、遗物与药水

|对象|已有额外提示（基础版）|确定缺口|口径／改善建议|源码|
|---|---|---|---|---|
|孤注一掷 / AllInGamble|轻击、重击|缺引用关键词提示：消耗；已有轻重解释，正文未高亮：重击、轻击；引用关键词未高亮：消耗|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/AllInGamble.cs#L27)|
|落雪成灰 / AshfallSweep|无|未发现|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Rare/AshfallSweep.cs#L22)|
|强攻代守 / AssaultCover|格挡、轻击|轻重效果标题未高亮：轻击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Rare/AssaultCover.cs#L28)|
|防御 / AyakaDefend|格挡、重击|缺原版属性提示：力量；轻重效果标题未高亮：重击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Basic/AyakaDefend.cs#L25)|
|打击 / AyakaStrike|轻击|缺原版属性提示：易伤；轻重效果标题未高亮：轻击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Basic/AyakaStrike.cs#L26)|
|冰华烂漫 / BinghuaBloom|重击|缺原版属性提示：力量；轻重效果标题未高亮：重击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Basic/BinghuaBloom.cs#L26)|
|冰华绽 / BinghuaBlossom|重击|缺原版属性提示：力量；轻重效果标题未高亮：重击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Ancient/BinghuaBlossom.cs#L25)|
|冰华绚烂 / BinghuaBrilliance|虚无、消耗|未发现|标签家族范围说明建议：打击家族、防御家族|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Rare/BinghuaBrilliance.cs#L21)|
|冰华怒放 / BinghuaBurst|轻击、重击|缺原版属性提示：虚弱；缺原版属性提示：易伤；轻重效果标题未高亮：LightHit, HeavyHit|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Uncommon/BinghuaBurst.cs#L25)|
|冰华舞步 / BinghuaDance|无|未发现|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/BinghuaDance.cs#L19)|
|冰华霰步 / BinghuaFlurry|轻击|已有轻重解释，正文未高亮：轻击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/BinghuaFlurry.cs#L24)|
|冰华护体 / BinghuaGuard|BinghuaSuburi|缺原版术语提示：力量；缺自有家族解释：冰华家族；原版术语未统一高亮|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/BinghuaGuard.cs#L20)|
|冰华打击 / BinghuaStrike|无|缺原版属性提示：易伤|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Common/BinghuaStrike.cs#L24)|
|冰华素振 / BinghuaSuburi|重击|缺自有家族解释：霜风；缺原版说明及高亮：Block；轻重效果标题未高亮：重击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Common/BinghuaSuburi.cs#L25)|
|寒意蚀骨 / BitingChill|格挡、轻击|已有轻重解释，正文未高亮：轻击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Common/BitingChill.cs#L24)|
|刀光剑影 / BladeEcho|重击|已有轻重解释，正文未高亮：重击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Uncommon/BladeEcho.cs#L20)|
|剑走偏锋 / BladeFinesse|重击|缺原版术语提示：易伤；已有轻重解释，正文未高亮：重击；原版术语未统一高亮|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Rare/BladeFinesse.cs#L19)|
|剑意凛然 / BladeResolve|重击|已有轻重解释，正文未高亮：重击|标签家族范围说明建议：打击家族|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Rare/BladeResolve.cs#L19)|
|剑脊钝击 / BladeSpineBlow|无|缺原版属性提示：虚弱|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Common/BladeSpineBlow.cs#L22)|
|剑势如虹 / BladeSurge|无|未发现|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Common/BladeSurge.cs#L23)|
|风雪蔽目 / BlizzardBlind|轻击、重击|轻重效果标题未高亮：LightHit, HeavyHit|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Uncommon/BlizzardBlind.cs#L26)|
|平心静气 / CalmFocus|无|未发现|标签家族范围说明建议：打击家族|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Uncommon/CalmFocus.cs#L19)|
|谨慎决策 / CautiousDecision|轻击、重击|引用关键词缺提示及高亮：消耗；引用关键词缺提示及高亮：虚无；轻重效果标题未高亮：LightHit, HeavyHit|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Uncommon/CautiousDecision.cs#L26)|
|连击之势 / ComboMomentum|轻击|缺原版术语提示：力量；已有轻重解释，正文未高亮：轻击；原版术语未统一高亮|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Rare/ComboMomentum.cs#L20)|
|气定神闲 / ComposedBreathing|格挡、重击|已有轻重解释，正文未高亮：重击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/ComposedBreathing.cs#L24)|
|临危不乱 / CrisisResolve|轻击、重击|引用关键词缺提示及高亮：消耗；轻重效果标题未高亮：LightHit, HeavyHit|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Uncommon/CrisisResolve.cs#L27)|
|日日精进 / DailyDiligence|无|缺原版术语提示：力量；原版术语未统一高亮|标签家族范围说明建议：打击家族|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Common/DailyDiligence.cs#L18)|
|绵密舞步 / DenseFootwork|无|未发现|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Rare/DenseFootwork.cs#L19)|
|责任所在 / DutyBound|无|缺引用关键词提示：消耗；引用关键词未高亮：消耗|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Rare/DutyBound.cs#L18)|
|锋芒毕露 / EdgeUnsheathed|无|缺原版属性提示：易伤|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Common/EdgeUnsheathed.cs#L23)|
|流转不息 / EndlessFlow|无|未发现|标签家族范围说明建议：打击家族、防御家族|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Rare/EndlessFlow.cs#L19)|
|凌冬不凋 / EvergreenFrost|无|缺原版术语提示：格挡|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Uncommon/EvergreenFrost.cs#L18)|
|殚精竭虑 / ExhaustionGuard|格挡、轻击、重击|缺原版术语提示：易伤；已有轻重解释，正文未高亮：重击、轻击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/ExhaustionGuard.cs#L25)|
|落樱飞雪 / FallingCherrySnow|消耗|未发现|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/FallingCherrySnow.cs#L19)|
|破绽分析 / FlawAnalysis|格挡、消耗|缺原版术语提示：易伤、力量|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/FlawAnalysis.cs#L22)|
|体恤民生 / ForThePeople|无|缺整卡预览：生成的绫华打击；缺引用关键词提示：虚无、消耗；引用关键词未高亮：虚无、消耗|标签家族范围说明建议：打击家族|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Rare/ForThePeople.cs#L22)|
|寒芒出鞘 / FrostglintDraw|固有、保留、消耗、轻击、重击|已有轻重解释，正文未高亮：重击、轻击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/FrostglintDraw.cs#L21)|
|寒冰剑护 / FrostguardSlash|轻击|缺整卡预览：霜见雪关扉；轻重效果标题未高亮：轻击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Common/FrostguardSlash.cs#L25)|
|寒霜漫卷 / FroststormSweep|无|缺原版属性提示：易伤|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Common/FroststormSweep.cs#L22)|
|霜见雪关扉 / FrostveilGate|不能被打出、保留|缺引用关键词提示：消耗；引用关键词未高亮：消耗|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Tokens/FrostveilGate.cs#L35)|
|霜雪誓约 / Frostvow|无|缺原版术语提示：易伤；缺引用关键词提示：消耗；引用关键词未高亮：消耗|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Rare/Frostvow.cs#L18)|
|霜风雪舞 / FrostwindDance|FrostwindGrace|缺自有家族解释：霜风家族|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Uncommon/FrostwindDance.cs#L20)|
|霜风锐势 / FrostwindEdge|无|缺整卡预览：霜见雪关扉|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Rare/FrostwindEdge.cs#L18)|
|霜风灭 / FrostwindExtinction|消耗|缺原版说明及高亮：Stun|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Ancient/FrostwindExtinction.cs#L20)|
|霜风轻舞 / FrostwindGrace|格挡、轻击|已有轻重解释，正文未高亮：轻击；缺自有家族解释：冰华家族|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Common/FrostwindGrace.cs#L23)|
|霜风凌冽 / FrostwindGrit|格挡|缺自有家族解释：霜风；引用关键词缺提示及高亮：消耗|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Common/FrostwindGrit.cs#L22)|
|霜风呼啸 / FrostwindHowl|格挡|未发现|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Basic/FrostwindHowl.cs#L21)|
|霜风重临 / FrostwindReturn|无|缺整卡预览：霜见雪关扉|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Rare/FrostwindReturn.cs#L22)|
|霜风满川 / FrostwindTorrent|重击|缺整卡预览：霜见雪关扉；已有轻重解释，正文未高亮：重击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/FrostwindTorrent.cs#L21)|
|寒天雪地 / FrozenExpanse|重击|轻重效果标题未高亮：重击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Rare/FrozenExpanse.cs#L22)|
|冰封千里 / FrozenMiles|无|缺整卡预览：霜见雪关扉；缺引用关键词提示：消耗；引用关键词未高亮：消耗|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Uncommon/FrozenMiles.cs#L19)|
|有得有失 / GiveAndTake|格挡、轻击、重击|缺原版属性提示：易伤；缺原版属性提示：虚弱；轻重效果标题未高亮：LightHit, HeavyHit|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Common/GiveAndTake.cs#L26)|
|白鹭垂怜 / HeronCompassion|无|缺引用关键词提示：消耗；引用关键词未高亮：消耗|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/HeronCompassion.cs#L23)|
|白鹭之舞 / HeronDance|轻击、重击、保留|已有轻重解释，正文未高亮：重击、轻击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Rare/HeronDance.cs#L21)|
|白鹭之愿 / HeronWish|无|缺原版术语提示：力量、无实体|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Rare/HeronWish.cs#L20)|
|风雪归途 / HomewardBlizzard|无|缺整卡预览：霜见雪关扉|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/HomewardBlizzard.cs#L20)|
|居合拔刀 / IaiDraw|重击|轻重效果标题未高亮：重击|标签家族范围说明建议：打击；标签家族范围说明建议：防御|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Common/IaiDraw.cs#L30)|
|神里剑道 / KamisatoSwordArt|无|缺自有家族解释：冰华家族、霜风家族|标签家族范围说明建议：打击家族、防御家族|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Rare/KamisatoSwordArt.cs#L19)|
|背水一战 / LastStand|轻击、重击|引用关键词缺提示及高亮：消耗；轻重效果标题未高亮：LightHit, HeavyHit|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Uncommon/LastStand.cs#L26)|
|闲暇时光 / LeisureTime|消耗|未发现|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Common/LeisureTime.cs#L18)|
|以轻驭重 / LightRulesHeavy|轻击|已有轻重解释，正文未高亮：轻击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Rare/LightRulesHeavy.cs#L20)|
|屏息凝神 / MeasuredBreath|无|缺原版术语提示：敏捷|标签家族范围说明建议：防御家族|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/MeasuredBreath.cs#L19)|
|相得益彰 / MutualBenefit|轻击、重击|已有轻重解释，正文未高亮：重击、轻击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Rare/MutualBenefit.cs#L21)|
|灵巧回避 / NimbleEvade|格挡、轻击|已有轻重解释，正文未高亮：轻击；缺引用的轻重解释：重击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Common/NimbleEvade.cs#L24)|
|招架防御 / ParryDefense|格挡|未发现|标签家族范围说明建议：防御家族|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Common/ParryDefense.cs#L20)|
|淬炼刀锋 / QuenchTheEdge|轻击、重击|缺原版术语提示：力量、敏捷；已有轻重解释，正文未高亮：重击、轻击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/QuenchTheEdge.cs#L24)|
|冒险决策 / RecklessChoice|格挡、轻击、重击|缺原版术语提示：易伤；已有轻重解释，正文未高亮：重击、轻击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/RecklessChoice.cs#L25)|
|奉行手段 / RetainerMeans|轻击|缺原版术语提示：易伤、虚弱；已有轻重解释，正文未高亮：轻击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Common/RetainerMeans.cs#L26)|
|神樱骤雪 / SacredSakuraSnow|消耗|缺整卡预览：霜见雪关扉|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/SacredSakuraSnow.cs#L18)|
|心沉如水 / SettledMind|消耗|未发现|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Rare/SettledMind.cs#L17)|
|斩破枷锁 / ShatterShackles|无|缺原版属性提示：易伤|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Uncommon/ShatterShackles.cs#L22)|
|挺身而出 / ShieldForward|轻击|引用关键词缺提示及高亮：消耗；轻重效果标题未高亮：轻击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Common/ShieldForward.cs#L29)|
|斩破长空 / SkyCleaver|格挡、保留|缺整卡预览：霜见雪关扉|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Rare/SkyCleaver.cs#L26)|
|雪漫山门 / SnowboundGate|无|缺整卡预览：霜见雪关扉；缺引用关键词提示：消耗；引用关键词未高亮：消耗|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Rare/SnowboundGate.cs#L23)|
|覆雪成冰 / SnowcrestIce|无|缺整卡预览：霜见雪关扉|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Uncommon/SnowcrestIce.cs#L19)|
|雪影乱岚 / SnowshadeStorm|无|缺整卡预览：霜见雪关扉|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Rare/SnowshadeStorm.cs#L24)|
|以静制动 / StillnessStance|无|缺引用关键词提示：保留；引用关键词未高亮：保留|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/StillnessStance.cs#L20)|
|刀剑乱舞 / SwordFlurry|重击|轻重效果标题未高亮：重击|标签家族范围说明建议：打击|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Common/SwordFlurry.cs#L26)|
|剑影缭乱 / SwordShadowBlur|轻击、重击|轻重效果标题未高亮：LightHit, HeavyHit|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Uncommon/SwordShadowBlur.cs#L25)|
|绞剑迅击 / TangleSlash|无|缺原版属性提示：力量|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Uncommon/TangleSlash.cs#L23)|
|技巧打击 / TechniqueStrike|重击|引用关键词缺提示及高亮：消耗；轻重效果标题未高亮：重击|标签家族范围说明建议：打击|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Uncommon/TechniqueStrike.cs#L28)|
|一试锋芒 / TestTheEdge|无|缺原版属性提示：力量|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Uncommon/TestTheEdge.cs#L26)|
|冰消雪融 / ThawingSnow|格挡|缺整卡预览：霜见雪关扉；缺引用关键词提示：消耗；引用关键词未高亮：消耗|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Uncommon/ThawingSnow.cs#L21)|
|全面进攻 / TotalOffensive|轻击、重击|轻重效果标题未高亮：LightHit, HeavyHit|标签家族范围说明建议：防御；标签家族范围说明建议：打击|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Uncommon/TotalOffensive.cs#L29)|
|双旋飞刺 / TwinSpiralStab|无|未发现|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Common/TwinSpiralStab.cs#L21)|
|出其不意 / UnexpectedBlow|轻击、重击|轻重效果标题未高亮：LightHit, HeavyHit|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Attacks/Rare/UnexpectedBlow.cs#L26)|
|弱点防御 / WeakPointDefense|重击|缺原版术语提示：格挡；已有轻重解释，正文未高亮：重击；原版术语未统一高亮|标签家族范围说明建议：防御家族|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Uncommon/WeakPointDefense.cs#L19)|
|权衡利弊 / WeighProsCons|轻击、重击|已有轻重解释，正文未高亮：重击、轻击|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Skills/Rare/WeighProsCons.cs#L20)|
|凛冬刺骨 / WinterBite|无|缺原版术语提示：易伤|—|[模型](../../../src/STS2-Ayaka/Content/Cards/Powers/Rare/WinterBite.cs#L19)|
|清茶 / ClearTea|无|再生金字缺原版提示|—|[模型](../../../src/STS2-Ayaka/Content/Potions/ClearTea.cs)|
|来自枫丹的香薰 / FontaineIncense|无|脆弱、易伤、虚弱金字缺原版提示|—|[模型](../../../src/STS2-Ayaka/Content/Potions/FontaineIncense.cs)|
|刀剑保养油膏 / MaintenanceOil|无|轻击／重击缺解释及高亮|—|[模型](../../../src/STS2-Ayaka/Content/Potions/MaintenanceOil.cs)|
|那一日的祭典面具 / FestivalMask|无|未发现|—|[模型](../../../src/STS2-Ayaka/Content/Relics/FestivalMask.cs)|
|白鹭折扇 / HeronFan|轻击、重击|已有轻重解释，正文未高亮|建议补格挡、力量、敏捷原版提示及高亮|[模型](../../../src/STS2-Ayaka/Content/Relics/HeronFan.cs)|
|白鹭发簪 / HeronHairpin|轻击、重击|已有轻重解释，正文未高亮|建议补格挡、力量、敏捷原版提示及高亮|[模型](../../../src/STS2-Ayaka/Content/Relics/HeronHairpin.cs)|
|神里剑谱 / KamisatoSwordManual|无|未发现|初始牌固定四件套范围需澄清；非具体卡名|[模型](../../../src/STS2-Ayaka/Content/Relics/KamisatoSwordManual.cs)|
|古朴棋盘 / WeatheredGoban|无|未发现|—|[模型](../../../src/STS2-Ayaka/Content/Relics/WeatheredGoban.cs)|

## 延伸 Power 链

这45类为补充覆盖，不计入97件主体的81件统计。自有Power描述／smartDescription均核对；提示集合中的自身说明不代表其引用术语已解释。标准临时属性来源卡面／来源遗物解释有实际依据，不能因为未在卡牌正文写来源名就误判错挂。

|Power|实际提示标题／卡面|缺少的解释／卡面|说明|
|---|---|---|---|
|AyakaDefendStrengthPower|防御、AyakaDefend、力量|未发现提示缺口|继承原版临时属性＋来源提示，非错挂|
|BinghuaBrilliancePower|冰华绚烂|未发现提示缺口|—|
|BinghuaEmpowerPower|霜风轻舞|冰华家族|—|
|BinghuaGuardPower|冰华护体|冰华家族、力量|—|
|BladeEchoPower|刀光剑影、重击|未发现提示缺口|—|
|BladeFinessePower|剑走偏锋、重击|易伤|—|
|BladeResolvePower|剑意凛然|重击|—|
|CalmFocusPower|平心静气|未发现提示缺口|—|
|CautiousDecisionPower|谨慎决策|消耗、虚无|—|
|ComboMomentumPower|连击之势、轻击|力量|—|
|ComboMomentumStrengthPower|连击之势、ComboMomentum、力量|未发现提示缺口|继承原版临时属性＋来源提示，非错挂|
|DailyDiligencePower|日日精进|力量|—|
|DailyDiligenceStrengthPower|日日精进、DailyDiligence、力量|未发现提示缺口|继承原版临时属性＋来源提示，非错挂|
|DenseFootworkPower|绵密舞步|未发现提示缺口|—|
|DutyBoundPower|责任所在|消耗|—|
|EndlessFlowPower|流转不息|未发现提示缺口|—|
|EvergreenFrostPower|凌冬不凋|格挡|—|
|ForThePeoplePower|体恤民生|虚无|—|
|FrostvowPower|霜雪誓约|易伤、消耗|—|
|FrostwindDancePower|霜风雪舞|霜风家族|—|
|FrostwindEdgePower|霜风锐势|霜见雪关扉卡面|—|
|FrostwindGritPower|霜风凌冽|霜风家族、消耗|—|
|FrostwindWardPower|冰华素振|霜风家族、格挡|—|
|FrozenMilesPower|冰封千里|霜见雪关扉卡面、消耗|—|
|HeronDanceVeilPower|白鹭之舞、轻击、重击|未发现提示缺口|—|
|HeronFanDexterityPower|白鹭折扇、白鹭折扇、轻击、重击、敏捷|未发现提示缺口|继承原版临时属性＋来源提示，非错挂|
|HeronFanStrengthPower|白鹭折扇、白鹭折扇、轻击、重击、力量|未发现提示缺口|继承原版临时属性＋来源提示，非错挂|
|HeronHairpinDexterityPower|白鹭发簪、白鹭发簪、轻击、重击、敏捷|未发现提示缺口|继承原版临时属性＋来源提示，非错挂|
|HeronHairpinStrengthPower|白鹭发簪、白鹭发簪、轻击、重击、力量|未发现提示缺口|继承原版临时属性＋来源提示，非错挂|
|KamisatoSwordArtPower|神里剑道|冰华家族、霜风家族|—|
|LightRulesHeavyPower|以轻驭重、轻击|未发现提示缺口|—|
|MaintenanceOilPower|保养油膏|轻击、重击|—|
|MeasuredBreathPower|屏息凝神|敏捷|—|
|MutualBenefitPower|相得益彰、轻击、重击|未发现提示缺口|—|
|NextTurnNoBlockPower|殚精竭虑|格挡|—|
|NimbleRecoveryPower|灵巧回避|重击|—|
|NoBlockThisTurnPower|无|未发现提示缺口|隐藏内部标记，不作为缺本地化问题|
|ParryDefensePower|招架防御|格挡|—|
|SnowcrestIcePower|覆雪成冰|霜见雪关扉卡面|—|
|StillnessEnergyPower|以静制动|未发现提示缺口|—|
|SwordFlurryPower|刀剑乱舞|未发现提示缺口|—|
|TangleSlashStrengthPower|绞剑迅击、TangleSlash、力量|未发现提示缺口|继承原版临时属性＋来源提示，非错挂|
|TechniqueStrikePower|技巧打击|未发现提示缺口|—|
|WeakPointDefensePower|弱点防御|重击、格挡|—|
|WinterBitePower|凛冬刺骨|易伤|—|

Power中已有轻重解释的6类正文仍未高亮；另外4类引用轻重却缺解释，同样需同步高亮。属性、格挡与引用关键词的正文高亮应随缺口修复统一核对两种说明。标签家族打击／防御的口径建议也应同步到相关Power，而不把全部匹配对象缩窄为一张基础卡。
