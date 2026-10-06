using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using STS2RitsuLib.Keywords;

namespace AyakaMod.Content.Keywords;

/// <summary>
/// 专有名词悬停解释的接线助手。机制名词先在 ModEntry 注册
/// (RegisterCardKeywordOwnedByLocNamespace),文本唯一权威来源为
/// localization/{lang}/card_keywords.json(键 = 常量 + ".title/.description")。
/// 修改机制实现时必须同步核对解释文本,文案不准就是事故。
/// </summary>
public static class AyakaKeywords
{
    /// <summary>轻击:本回合打出的第奇数张牌触发的额外效果(裁定 K1/K2,2026-10-07)。
    /// 注册时传本地短名 LightHitStem,注册表自行拼出限定 ID(= LightHit,即 loc 键前缀);
    /// 2026-10-07 验收事故:曾把全 ID 传给注册入口导致双重前缀,悬停文本找不到键。</summary>
    public const string LightHitStem = "LIGHT_HIT";
    public const string LightHit = "STS2_AYAKA_KEYWORD_LIGHT_HIT";

    /// <summary>重击:本回合打出的第偶数张牌触发的额外效果(裁定 K1/K2,2026-10-07)。</summary>
    public const string HeavyHitStem = "HEAVY_HIT";
    public const string HeavyHit = "STS2_AYAKA_KEYWORD_HEAVY_HIT";

    /// <summary>把已注册的关键词(若注册表可用)并入卡牌关键词集合。未注册时静默跳过,不抛错。</summary>
    public static void AddTo(HashSet<CardKeyword> set, params string[] ids)
    {
        foreach (string id in ids)
        {
            if (ModKeywordRegistry.TryGetCardKeyword(id, out CardKeyword keyword))
            {
                set.Add(keyword);
            }
        }
    }

    /// <summary>按关键词 id 构建卡牌 CanonicalKeywords 集合(缓存字段 ??= 赋值一次)。</summary>
    public static HashSet<CardKeyword> Build(params string[] ids)
    {
        HashSet<CardKeyword> set = new HashSet<CardKeyword>();
        AddTo(set, ids);
        return set;
    }

    /// <summary>
    /// 把已注册关键词转为悬停提示。遗物/能力/药水/附魔等非卡牌模型的 <c>AdditionalHoverTips</c> 用
    /// (卡牌本体走 CanonicalKeywords,由卡牌悬停管线自动展开;这些模型没有该管线,须显式挂)。
    /// </summary>
    public static IEnumerable<IHoverTip> HoverTips(params string[] ids) => ids.ToHoverTips();
}
