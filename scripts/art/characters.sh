# 角色姿态按交付母版直入；头像保留比例并留描边空间。
# 两目标原版顶部头像为88²，地图标记约64高；不拉伸600×617母版。
mkdir -p "$DST/characters"
convert "$SRC/立绘/站姿.png" "$DST/characters/ayaka_normal.png"
convert "$SRC/立绘/受击.png" "$DST/characters/ayaka_hit.png"
convert "$SRC/立绘/倒下.png" "$DST/characters/ayaka_down.png"
convert "$SRC/立绘/商店.png" "$DST/characters/ayaka_merchant.png"
convert "$SRC/立绘/技能.png" "$DST/characters/ayaka_skill.png"
convert "$SRC/立绘/攻击.png" "$DST/characters/ayaka_attack.png"
convert "$SRC/立绘/火堆.png" "$DST/characters/ayaka_rest_site.png"
convert "$SRC/图片/选人界面大图.png" "$DST/characters/ayaka_char_select_bg.png"
convert "$SRC/立绘/选人半身.png" -resize 248x374 -background none -gravity center -extent 264x390 \
    "$DST/characters/ayaka_char_select.png"
# 原版锁定槽是同一肖像的暗色剪影；保留母版 alpha，不引入其他角色轮廓。
convert "$DST/characters/ayaka_char_select.png" -fill '#171c29' -colorize 100 \
    "$DST/characters/ayaka_char_select_locked.png"
convert "$SRC/图片/地图标记兼用头像.png" -resize 80x80 -background none -gravity center -extent 88x88 "$DST/characters/ayaka_icon.png"
convert "$DST/characters/ayaka_icon.png" -alpha extract -morphology Dilate Disk:2 "$TMP/ayaka_icon_mask.png"
convert -size 88x88 xc:"$OUTLINE_COLOR" "$TMP/ayaka_icon_mask.png" -alpha off -compose CopyOpacity -composite "$DST/characters/ayaka_icon_outline.png"
convert "$SRC/图片/地图标记兼用头像.png" -resize 60x60 -background none -gravity center -extent 64x64 "$DST/characters/ayaka_map_marker.png"
echo '角色资产: 立绘×7、选人背景、选人半身/锁定剪影、头像/轮廓/地图标记就绪'
