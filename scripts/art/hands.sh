# 与原版手势贴图保持同一画布，手朝上、前臂朝下；位置/旋转由 NHandImage 驱动。
mkdir -p "$DST/hands"
for pair in 指向:point 石头:rock 布:paper 剪刀:scissors; do
    convert "$SRC/手势/${pair%%:*}.png" -resize 422x1200 -background none -gravity north -extent 422x1200 \
        "$DST/hands/ayaka_${pair#*:}.png"
done
echo '联机手势: 指向/石头/布/剪刀四张自有贴图就绪'
