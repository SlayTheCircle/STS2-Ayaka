using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 体恤民生(稀有能力):你的[打击]获得[虚无],但会额外造成 1 次伤害。将 2 张[打击]置入你的弃牌堆。
/// 升级置入 3 张。额外一段=ModifyCardPlayCount +1(DuplicationPower 同款);虚无注入=施加时给战斗堆内
/// 全部[打击]挂 Ethereal,后续抽到由 Power 补挂(实现口径记裁定档)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class ForThePeople : AyakaCardBase
{
    private const int StrikesToDiscard = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new CardsVar(StrikesToDiscard),
        new PowerVar<ForThePeoplePower>(1m),
    };

    public ForThePeople()
        : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<ForThePeoplePower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, this);
        foreach (CardModel card in base.Owner.PlayerCombatState!.AllCards.Where((CardModel c) => AyakaFamilies.IsStrike(c)))
        {
            card.AddKeyword(CardKeyword.Ethereal);
        }
        await CardPileCmd.AddToCombatAndPreview<AyakaStrike>(base.Owner.Creature, PileType.Discard, base.DynamicVars.Cards.IntValue, base.Owner);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
