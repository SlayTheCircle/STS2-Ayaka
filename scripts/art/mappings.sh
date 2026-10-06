# 母版映射表：ART_SOURCE_DIR 下完整相对路径（含扩展名）→ 实现类名。
# 不要求设计者改目录或文件名；格式由 ImageMagick 解码。右侧必须等于内容类名。
declare -A CARDS=([卡图/打击.png]=AyakaStrike [卡图/防御.png]=AyakaDefend [卡图/冰华烂漫.png]=BinghuaBloom [卡图/霜风呼啸.png]=FrostwindHowl [卡图/双旋飞刺.png]=TwinSpiralStab [卡图/剑势如虹.png]=BladeSurge [卡图/剑脊钝击.png]=BladeSpineBlow [卡图/寒霜漫卷.png]=FroststormSweep [卡图/锋芒毕露.png]=EdgeUnsheathed [卡图/有得有失.png]=GiveAndTake [卡图/冰华打击.png]=BinghuaStrike [卡图/寒意蚀骨.png]=BitingChill [卡图/奉行手段.png]=RetainerMeans [卡图/权衡利弊.png]=WeighProsCons [卡图/淬炼刀锋.png]=QuenchTheEdge [卡图/心沉如水.png]=SettledMind [卡图/以轻御重.png]=LightRulesHeavy [卡图/连击之势.png]=ComboMomentum [卡图/刀光剑影.png]=BladeEcho [卡图/剑走偏锋.png]=BladeFinesse [卡图/白鹭之舞.png]=HeronDance [卡图/相得益彰.png]=MutualBenefit [卡图/出其不意.png]=UnexpectedBlow [卡图/霜见雪关扉.png]=FrostveilGate [卡图/神樱骤雪.png]=SacredSakuraSnow [卡图/寒冰剑护.png]=FrostguardSlash [卡图/霜风满川.png]=FrostwindTorrent [卡图/雪影乱岚.png]=SnowshadeStorm [卡图/霜风锐势.png]=FrostwindEdge [卡图/覆雪成冰.png]=SnowcrestIce [卡图/冰封千里.png]=FrozenMiles [卡图/冰消雪融.png]=ThawingSnow [卡图/雪漫山门.png]=SnowboundGate [卡图/风雪归途.png]=HomewardBlizzard [卡图/落樱飞雪.png]=FallingCherrySnow [卡图/霜风重临.png]=FrostwindReturn [卡图/霜雪誓约.png]=Frostvow [卡图/斩破长空.png]=SkyCleaver)
declare -A RELICS=([遗物/白鹭发簪.png]=HeronHairpin)  # 其余遗物随批次登记。
declare -A POTIONS=()  # 同上,药水批次落地时登记。
# 御/驭:美术原件保留设计者写法「御」(裁定 A1 只改卡名);相得益彰与保养油膏的标记 Power 无独立图标,复用卡图/药水母版。
declare -A POWERS=([图标/以轻驭重-图标.png]=LightRulesHeavyPower [图标/连击之势-图标.png]=ComboMomentumPower [图标/刀光剑影-图标.png]=BladeEchoPower [图标/剑走偏锋-图标.png]=BladeFinessePower [图标/白鹭之舞-图标.png]=HeronDanceVeilPower [卡图/相得益彰.png]=MutualBenefitPower [药水/刀剑保养油膏.png]=MaintenanceOilPower [图标/霜风锐势-图标.png]=FrostwindEdgePower [图标/覆雪成冰-图标.png]=SnowcrestIcePower [图标/冰封千里-图标.png]=FrozenMilesPower [图标/霜雪誓约-图标.png]=FrostvowPower)
declare -A ENCHANTMENTS=()
declare -A EVENTS=()  # 事件肖像 1672×941(art/events.sh 派生)。
ANCIENT_CARDS=""  # 空格分隔的先古卡类名,对应 606×852 图窗。
SUPPORT_BADGE_SOURCE=""  # 共享徽记母版未交付;空值=不用。
OUTLINE_COLOR="#f4cf70"
