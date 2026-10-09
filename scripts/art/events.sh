# 事件肖像:mappings.sh 的 EVENTS 映射 → images/events/<类名>.png(1672×941 cover)。
# 事件图窗与选人背景同规格(assets.md);母版已是 1672×941 时为等比直拷。
# 全局镜像:原版 Loadout「事件罗盘」预载按全局路径 res://images/events/<条目蛇形全小写>.png
# 找图(2026-10-07 验收日志实证;兄弟仓同缺,镜像后罗盘预览不再缺图),随 pck 全局路径分发。
mkdir -p "$DST/events" "$MOD_ROOT/assets/global/images/events"
for path in "${!EVENTS[@]}"; do
    cls="${EVENTS[$path]}"
    convert "$SRC/$path" -resize 1672x941^ -gravity center -extent 1672x941 "$DST/events/$cls.png"
done
# 类名 → 事件条目(罗盘镜像文件名 = 条目蛇形全小写)
for pair in DiligentSteps:STS2_AYAKA_EVENT_DILIGENT_STEPS \
            RushingRiver:STS2_AYAKA_EVENT_RUSHING_RIVER \
            BeggersAlms:STS2_AYAKA_EVENT_BEGGERS_ALMS; do
    cls="${pair%%:*}"
    entry="${pair#*:}"
    mirror="$MOD_ROOT/assets/global/images/events/$(tr 'A-Z' 'a-z' <<< "$entry").png"
    if [[ ! -f "$mirror" ]] || ! cmp -s "$DST/events/$cls.png" "$mirror"; then
        cp "$DST/events/$cls.png" "$mirror"
    fi
done
echo "事件肖像: ${#EVENTS[@]} 张 + 罗盘全局镜像 3 张"
