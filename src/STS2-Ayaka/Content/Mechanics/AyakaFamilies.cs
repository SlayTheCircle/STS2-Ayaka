using System;
using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace AyakaMod.Content.Mechanics;

/// <summary>
/// 卡名系族(裁定 K4/K5,2026-10-07):[打击]/[防御]读原版标签,吃打击木偶等原版联动
/// (Navia 事故先例:原版只认 CardTag,不认标题);[冰华]/[霜风]是本 Mod 自定义字段,
/// 按「卡名含子串即属」以静态清单维护——中英文标题不参与判定,
/// 新增系族卡时在本清单登记,勿在卡类上各自为政。
/// </summary>
public static class AyakaFamilies
{
    public static bool IsStrike(CardModel card) => card.Tags.Contains(CardTag.Strike);

    public static bool IsDefend(CardModel card) => card.Tags.Contains(CardTag.Defend);

    private static readonly HashSet<Type> BinghuaMembers = new HashSet<Type>
    {
        typeof(Cards.BinghuaBloom),
        typeof(Cards.BinghuaStrike),
        typeof(Cards.BinghuaBrilliance),
        typeof(Cards.BinghuaBurst),
        typeof(Cards.BinghuaSuburi),
        typeof(Cards.BinghuaBlossom),
        typeof(Cards.BinghuaDance),
        typeof(Cards.BinghuaGuard),
        typeof(Cards.BinghuaFlurry),
    };

    private static readonly HashSet<Type> FrostwindMembers = new HashSet<Type>
    {
        typeof(Cards.FrostwindHowl),
        typeof(Cards.FrostwindTorrent),
        typeof(Cards.FrostwindReturn),
        typeof(Cards.FrostwindEdge),
        typeof(Cards.FrostwindGrit),
        typeof(Cards.FrostwindGrace),
        typeof(Cards.FrostwindExtinction),
        typeof(Cards.FrostwindDance),
    };

    public static bool IsBinghua(CardModel card) => BinghuaMembers.Contains(card.GetType());

    public static bool IsFrostwind(CardModel card) => FrostwindMembers.Contains(card.GetType());
}
