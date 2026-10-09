# 工坊封面独立于游戏资源包；与本系列已发布封面使用相同的 1024² JPEG 规格。
workshop_dir="$MOD_ROOT/local_dev/workshop"
mkdir -p "$workshop_dir"
cover_tmp="$TMP/cover.jpg"
command convert "$SRC/图片/工坊封面.png" -resize 1024x1024 -strip -sampling-factor 4:4:4 -quality 92 "$cover_tmp"
if [[ ! -f "$workshop_dir/cover.jpg" ]] || ! cmp -s "$cover_tmp" "$workshop_dir/cover.jpg"; then
    cp "$cover_tmp" "$workshop_dir/cover.jpg"
fi
echo '工坊封面: 1024² JPEG 就绪（不入游戏 PCK）'
