using STS2RitsuLib.Content;
using STS2RitsuLib.Scaffolding.Characters;

namespace AyakaMod.Content.Characters;

/// <summary>
/// 角色资产档案(2026-10-07 战斗形象场景轮,Dehya 多形态立绘同路线):战斗形象/商店/休息点/
/// 选人背景改为自建场景(六立绘母版 1024×1536、倒下横构图 1774×887);姿态切换由 AyakaPosePatch
/// 接管（Attack使用攻击母版，Cast使用技能母版）。选人背景必须走 .tscn(Ui 槽消费场景路径,
/// 裸 PNG 无效——2026-10-07 验收教训)。
/// 半身肖像与四种联机手势使用自有贴图；锁定肖像由同一半身母版派生。
/// 仍借用槽(经 FillMissingFrom 回落铁甲):能量计场景/卡牌拖尾/全套音效。
/// 卡框、能量球与拖尾主题色等待设计原案；灰度能量球候选不在此启用。
/// </summary>
internal static class AyakaCharacterAssets
{
    public static void Register()
    {
        CharacterAssetProfile fallback = CharacterAssetProfiles.Ironclad();
        CharacterAssetProfile profile = new CharacterAssetProfile(
            new CharacterSceneAssetSet(
                "res://STS2-Ayaka/scenes/characters/ayaka_character.tscn",
                null,
                "res://STS2-Ayaka/scenes/characters/ayaka_merchant.tscn",
                "res://STS2-Ayaka/scenes/characters/ayaka_rest_site.tscn"),
            new CharacterUiAssetSet(
                "res://STS2-Ayaka/images/characters/ayaka_icon.png",
                "res://STS2-Ayaka/images/characters/ayaka_icon_outline.png",
                "res://STS2-Ayaka/scenes/characters/ayaka_icon.tscn",
                "res://STS2-Ayaka/scenes/characters/ayaka_char_select_bg.tscn",
                "res://STS2-Ayaka/images/characters/ayaka_char_select.png",
                "res://STS2-Ayaka/images/characters/ayaka_char_select_locked.png",
                // 开局转场材质:留空会按条目名推导 mod 下不存在的路径直接炸开局(模板实测教训),指通用淡入淡出。
                "res://materials/transitions/fade_transition_mat.tres", "res://STS2-Ayaka/images/characters/ayaka_map_marker.png"),
            null,
            null,
            null,
            new CharacterMultiplayerAssetSet(
                "res://STS2-Ayaka/images/hands/ayaka_point.png",
                "res://STS2-Ayaka/images/hands/ayaka_rock.png",
                "res://STS2-Ayaka/images/hands/ayaka_paper.png",
                "res://STS2-Ayaka/images/hands/ayaka_scissors.png"));
        profile = CharacterAssetProfiles.FillMissingFrom(profile, fallback);
        string entry = ModContentRegistry.GetCompoundId(ModEntry.ModId, "character", nameof(Ayaka)).ToLowerInvariant();
        ModContentRegistry.For(ModEntry.ModId).RegisterCharacterAssetReplacement(entry, profile);
    }
}
