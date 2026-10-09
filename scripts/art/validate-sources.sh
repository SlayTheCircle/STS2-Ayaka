# 全量再生成前检查母版；缺输入时失败，不能靠已有成品伪装交付完成。
# 映射为空时各项检查自然通过；衍生仓登记映射后此脚本自动开始强制对应母版。
# 立绘/头像/能量等非映射母版的需求，衍生仓在此按自身清单追加 require_art_source 行。
require_art_source() {
    [[ -f "$SRC/$1" ]] || { echo "错误: 美术母版缺失: $1" >&2; return 1; }
}

validate_mapping() {
    local -n mapping="$1"
    local path
    for path in "${!mapping[@]}"; do require_art_source "$path"; done
}
for family in CARDS RELICS POTIONS POWERS ENCHANTMENTS EVENTS; do validate_mapping "$family"; done
if [[ -n "$SUPPORT_BADGE_SOURCE" ]]; then require_art_source "$SUPPORT_BADGE_SOURCE"; fi

# 角色母版必须在写入任何派生成品前齐全。
for source in 立绘/站姿.png 立绘/受击.png 立绘/倒下.png 立绘/商店.png 立绘/技能.png 立绘/攻击.png 立绘/火堆.png 立绘/选人半身.png 图片/选人界面大图.png 图片/地图标记兼用头像.png 图片/工坊封面.png; do
    require_art_source "$source"
done
for source in 手势/指向.png 手势/石头.png 手势/布.png 手势/剪刀.png; do require_art_source "$source"; done
for chapter in 1 2 3 4; do require_art_source "图片/世界线$chapter.png"; done
require_art_source 图片/能量球-无定色.png
