using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 剑意凛然(能力卡[剑意凛然]施加):你的[打击]获得效果:重击时:伤害 +N。
/// 重击判据走 AyakaParity.IsHeavyFor(实算按本次打出;预览按假想打出;
/// 顺带修复旧注释记录的 0.107.1 实算不加成降级——见 IsHeavyFor 说明)。
/// 触发登记(Mirror 第二轮回执 #2:「本身不算,打出触发这个效果那还是算 1 次重击」):
/// 加成在实算(非预览)中实际命中时,该次打出经 AfterCardPlayed 登记 1 次重击触发
/// (计入出其不意/剑走偏锋/刀光剑影等;多段命中按打出记 1 次,_pendingCardPlay 去重)。
/// </summary>
[RegisterPower]
public sealed class BladeResolvePower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    private CardPlay? _pendingCardPlay;

    protected override decimal ModifyDamageAdditiveCore(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? card, CardPlay? cardPlay)
    {
        if (dealer == base.Owner && card is not null && card.Owner.Creature == base.Owner
            && AyakaFamilies.IsStrike(card)
            && AyakaParity.IsHeavyFor(card, cardPlay))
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
