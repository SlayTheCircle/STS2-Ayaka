using AyakaMod.Content.Keywords;
using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 灵巧回避的延迟回复(一次性标记):你打出下一张牌后,恢复 3 点生命(升级后施加方传 4);
/// 如果那张牌触发了重击效果,再恢复 3 点。
/// 重击判定(Mirror 第二轮回执 #5:「白鹭之舞优先级较高」=严格按实际触发):打出前快照
/// 本回合重击触发计数,打出后计数增加才算——抑制期偶数位不回、相得益彰奇数位重击段照回。
/// 自豁免(2026-10-07 审查):Power 在灵巧回避 OnPlay 内同步入列,而引擎在 OnPlay 完成后
/// 才对同一次 cardPlay 派发 AfterCardPlayed(CardModel.OnPlayWrapper;监听方现场枚举
/// creature.Powers),不豁免施加来源则打出的当次就回复并自毁,「下一张牌」语义失效。
/// </summary>
[RegisterPower]
public sealed class NimbleRecoveryPower : AyakaPowerBase
{
    private const decimal HeavyBonusHeal = 3m;

    private CardModel? _sourceCard;

    /// <summary>「下一张牌」打出前的重击触发计数快照;-1=当前不是被跟踪的那张牌。</summary>
    private int _heavySnapshot = -1;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        AyakaKeywords.HoverTips(AyakaKeywords.HeavyHit);

    public override Task BeforeApplied(Creature target, decimal amount, Creature? applier, CardModel? cardSource)
    {
        _sourceCard = cardSource;
        return Task.CompletedTask;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.GetPlayer() == base.Owner.Player && !ReferenceEquals(cardPlay.Card, _sourceCard)
            && base.Owner.Player is { } snapshotOwner)
        {
            _heavySnapshot = AyakaParity.HeavyTriggersThisTurn(snapshotOwner);
        }
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Player? player = base.Owner.Player;
        if (player is null || cardPlay.GetPlayer() != player || ReferenceEquals(cardPlay.Card, _sourceCard))
        {
            return;
        }
        await CreatureCmd.Heal(base.Owner, base.Amount);
        if (_heavySnapshot >= 0 && AyakaParity.HeavyTriggersThisTurn(player) > _heavySnapshot)
        {
            await CreatureCmd.Heal(base.Owner, HeavyBonusHeal);
        }
        _heavySnapshot = -1;
        await PowerCmd.Remove(this);
    }
}
