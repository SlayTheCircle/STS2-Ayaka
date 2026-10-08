using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 弱点防御(能力卡[弱点防御]施加):你的[防御]获得效果:重击时:额外获得 N 点格挡。
/// 重击判据走 AyakaParity.IsHeavyFor(实算按本次打出;预览按假想打出,ModifyBlockAdditive
/// 两版本签名一致无需垫片)。
/// 触发登记(Mirror 第二轮回执 #2,同剑意凛然):加成在实算中实际生效时,
/// 该次打出经 AfterCardPlayed 登记 1 次重击触发(_pendingCardPlay 去重,按打出记 1 次)。
/// </summary>
[RegisterPower]
public sealed class WeakPointDefensePower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    private CardPlay? _pendingCardPlay;

    public override decimal ModifyBlockAdditive(Creature target, decimal block, ValueProp props, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (target == base.Owner && cardSource is not null && AyakaFamilies.IsDefend(cardSource)
            && AyakaParity.IsHeavyFor(cardSource, cardPlay))
        {
            if (cardPlay is not null)
            {
                _pendingCardPlay = cardPlay;
            }
            return base.Amount;
        }
        return 0m;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (ReferenceEquals(cardPlay, _pendingCardPlay))
        {
            _pendingCardPlay = null;
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, 1);
        }
    }
}
