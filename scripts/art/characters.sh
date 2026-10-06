# 角色本体资产:多形态立绘套 + 选人背景(移植自 Dehya 2026-10-06 轮,按绫华美术包适配)。
# 立绘母版 1024×1536(倒下为横构图 1774×887)原尺寸直入;倒下为姿势储备,暂无消费方
# (死亡另有表现,与 Charlotte/Dehya 的 down 同处理);选人背景大图 1672×941 直入 tscn 槽。
# 待补母版(设计包未交付,槽位消费方见 AyakaCharacterAssets):
#   头像兼用地图标记(128² 三用:icon/outline/map_marker)、选人半身(透明人物,264 宽;
#   设计者在美术包留言「选人界面小图具体的比例……拿大图裁剪一下也行」,裁切口径待裁定)、
#   联机手势 ×4(猜拳)、攻击姿态立绘(Dehya 式剑斩/挥拳多形态,绫华仅技能/站姿两态)。
mkdir -p "$DST/characters"
convert "$SRC/立绘/站姿.png" "$DST/characters/ayaka_normal.png"
convert "$SRC/立绘/受击.png" "$DST/characters/ayaka_hit.png"
convert "$SRC/立绘/倒下.png" "$DST/characters/ayaka_down.png"
convert "$SRC/立绘/商店.png" "$DST/characters/ayaka_merchant.png"
convert "$SRC/立绘/技能.png" "$DST/characters/ayaka_skill.png"
convert "$SRC/立绘/火堆.png" "$DST/characters/ayaka_rest_site.png"
convert "$SRC/图片/选人界面大图.png" "$DST/characters/ayaka_char_select_bg.png"
echo '角色资产: 立绘×6 + 选人背景就绪;头像/选人半身/手势/攻击态待母版或裁定'
