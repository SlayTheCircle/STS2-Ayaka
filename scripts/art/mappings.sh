# 母版映射表：ART_SOURCE_DIR 下完整相对路径（含扩展名）→ 实现类名。
# 不要求设计者改目录或文件名；格式由 ImageMagick 解码。右侧必须等于内容类名。
declare -A CARDS=([卡图/打击.png]=AyakaStrike [卡图/防御.png]=AyakaDefend [卡图/冰华烂漫.png]=BinghuaBloom [卡图/霜风呼啸.png]=FrostwindHowl)
declare -A RELICS=([遗物/示例坠饰.png]=AyakaLocket)
declare -A POTIONS=([药水/示例药剂.png]=AyakaTonic)
declare -A POWERS=()  # 防御重击的临时力量走原版词条,无独立图标;后续可见 Power 逐批登记。
declare -A ENCHANTMENTS=()
declare -A EVENTS=()  # 事件肖像 1672×941(art/events.sh 派生)。
ANCIENT_CARDS=""  # 空格分隔的先古卡类名,对应 606×852 图窗。
SUPPORT_BADGE_SOURCE="buff图标/支援徽记.png"  # 同样使用完整相对路径；空值表示不用共享徽记。
OUTLINE_COLOR="#f4cf70"
