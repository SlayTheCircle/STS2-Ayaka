# 图标保持比例,居中补透明底到 256²;遗物/药水供齐独立描边槽。
make_icons() {
    local destination="$1" mapping_name="$2" outline="$3"
    local -n mapping="$mapping_name"
    local path cls
    mkdir -p "$DST/$destination"
    for path in "${!mapping[@]}"; do
        cls="${mapping[$path]}"
        convert "$SRC/$path" -resize 256x256 -background none -gravity center -extent 256x256 "$DST/$destination/$cls.png"
        if [[ "$outline" == 1 ]]; then
            convert "$DST/$destination/$cls.png" -bordercolor none -border 6 -alpha extract -morphology Dilate Disk:5 -gravity center -crop 256x256+0+0 +repage "$TMP/mask.png"
            convert -size 256x256 xc:"$OUTLINE_COLOR" "$TMP/mask.png" -alpha off -compose CopyOpacity -composite "$DST/$destination/${cls}_outline.png"
        fi
    done
}
make_icons relics RELICS 1
make_icons potions POTIONS 1
make_icons powers POWERS 0
make_icons enchantments ENCHANTMENTS 0
# Temporary 族子类及共享母版派生图标(POWERS 映射键与既有条目冲突者在此派生):
# 发簪/折扇授予的临时力量用遗物母版(表达来源),防御重击用防御卡图,连击/日日的临时力量用其能力图标。
# 以静制动·抽牌暂复用以静制动母版(2026-10-27 新增标记),正式独立母版待 0.3.0 正式发行美术轮补齐。
for pair in \
    HeronHairpinStrengthPower:遗物/白鹭发簪.png \
    HeronHairpinDexterityPower:遗物/白鹭发簪.png \
    HeronFanStrengthPower:遗物/白鹭折扇.png \
    HeronFanDexterityPower:遗物/白鹭折扇.png \
    AyakaDefendStrengthPower:卡图/防御.png \
    ComboMomentumStrengthPower:图标/连击之势-图标.png \
    DailyDiligenceStrengthPower:图标/日日精进-图标.png \
    WeakPointDefenseAuraPower:图标/弱点防御-图标.png \
    StillnessDrawPower:图标/以静制动-图标.png; do
    cls="${pair%%:*}"
    convert "$SRC/${pair#*:}" -resize 256x256 -background none -gravity center -extent 256x256 "$DST/powers/$cls.png"
done
if [[ -n "$SUPPORT_BADGE_SOURCE" ]]; then
    mkdir -p "$DST/enchantments"
    convert "$SRC/$SUPPORT_BADGE_SOURCE" -resize 256x256 -background none -gravity center -extent 256x256 "$DST/enchantments/${MOD_SHORT,,}_support.png"
fi
echo '图标与描边生成完成。'
