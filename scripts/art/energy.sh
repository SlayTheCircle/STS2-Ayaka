# 火花/辉光是程序化白色柔光；目前没有自有能量计/拖尾消费，不能视作已接入。
# 无定色母版仅派生私有审查候选，等待卡框/能量/拖尾统一主题后再启用。
mkdir -p "$DST/energy"
convert -size 64x64 xc:white -alpha set \
    -channel A -fx 'max(0,1-hypot(i-31.5,j-31.5)/31.5)^2' +channel \
    "$DST/energy/ayaka_spark.png"
convert -size 128x128 xc:white -alpha set \
    -channel A -fx 'max(0,1-hypot(i-63.5,j-63.5)/63.5)^2' +channel \
    "$DST/energy/ayaka_glow.png"
energy_candidate_dir="$MOD_ROOT/local_dev/art-review/energy-candidate"
mkdir -p "$energy_candidate_dir"
convert "$SRC/图片/能量球-无定色.png" -resize 256x256 -background none -gravity center -extent 256x256 \
    "$energy_candidate_dir/ayaka_energy_big.png"
convert "$energy_candidate_dir/ayaka_energy_big.png" -resize 24x24 \
    "$energy_candidate_dir/ayaka_energy_text.png"
if [[ -f "$SRC/图片/能量球.png" ]]; then
    convert "$SRC/图片/能量球.png" -resize 256x256 "$DST/energy/ayaka_energy_big.png"
    convert "$DST/energy/ayaka_energy_big.png" -resize 24x24 "$DST/energy/ayaka_energy_text.png"
    echo '能量球: 正式母版派生 big/text 就绪；启用仍需能量计及卡池接线'
else
    echo '能量球: 无定色 big/text 候选就绪，未入包或启用；统一主题色等待设计'
fi
