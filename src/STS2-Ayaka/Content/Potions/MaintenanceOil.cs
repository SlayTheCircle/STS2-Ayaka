using AyakaMod.Content.Keywords;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Scaffolding.Content;
using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.PotionPools;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Potions;

/// <summary>
/// 刀剑保养油膏(稀有药水):使用时,下一次触发的轻击或重击的效果改为触发 3 次
/// (裁定 R4:只放大首个实际结算段;与相得益彰相遇时轻段吃掉油膏,重段单发)。
/// 挂 MaintenanceOilPower 待定标记,由 AyakaParity.EffectFires 消费。
/// </summary>
[RegisterPotion(typeof(AyakaPotionPool))]
public sealed class MaintenanceOil : AyakaPotionBase
{
    protected override IEnumerable<string> RegisteredKeywordIds
        => new[] { AyakaKeywords.LightHit, AyakaKeywords.HeavyHit };

    public override PotionRarity Rarity => PotionRarity.Rare;

    public override PotionUsage Usage => PotionUsage.CombatOnly;

    public override TargetType TargetType => TargetType.Self;

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        await PowerCmd.Apply<MaintenanceOilPower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, null);
    }
}
