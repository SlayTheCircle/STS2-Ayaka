using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace AyakaMod.Content.Mechanics;

/// <summary>
/// 轻重击奇偶内核(裁定 K1/K2,2026-10-07):本回合你打出的第奇数张牌触发其轻击效果,
/// 第偶数张触发重击;任何方式的打出都计数(0费/X费/免费/被效果自动打出)。
/// 判定直接查询战斗史 CardPlaysStarted——引擎在卡牌 OnPlay 之前入史(见 CardModel.Play 管线),
/// 查询天然包含正在结算的这张牌;无自维护计数状态,读档回放与战斗克隆与引擎天然一致。
/// 后续白鹭之舞(抑制)/相得益彰(双结算)/刀光剑影(重击重复)/保养油膏(三连触发)在本层扩展;
/// 卡牌一律经本类判定,不要自行数牌。
/// </summary>
public static class AyakaParity
{
    public enum HitKind
    {
        Light,
        Heavy,
    }

    /// <summary>本次打出的奇偶(含自身):本回合第奇数张=轻击,第偶数张=重击。</summary>
    public static HitKind KindOf(CardPlay cardPlay)
    {
        int playsThisTurn = CombatManager.Instance.History.CardPlaysStarted.Count((CardPlayStartedEntry e) =>
            e.CardPlay.GetPlayer() == cardPlay.GetPlayer()
            && e.HappenedThisTurn(cardPlay.Card.CombatState));
        return (playsThisTurn & 1) == 1 ? HitKind.Light : HitKind.Heavy;
    }

    public static bool IsLightHit(CardPlay cardPlay) => KindOf(cardPlay) == HitKind.Light;

    public static bool IsHeavyHit(CardPlay cardPlay) => KindOf(cardPlay) == HitKind.Heavy;
}
