using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.RelicPools;

namespace AyakaMod.Content.Relics;

/// <summary>
/// 那一日的祭典面具(稀有遗物,世界线三章解锁):拾起时,获得 1 次稀有卡牌奖励,
/// 1 瓶随机药水,选择你卡组中的 1 张牌升级。
/// 奖励走原版 LostCoffer 同款 RewardsCmd.OfferCustom;稀有池过滤参考 ColorfulPhilosophers。
/// </summary>
[RegisterRelic(typeof(AyakaRelicPool))]
public sealed class FestivalMask : AyakaRelicBase
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override bool HasUponPickupEffect => true;

    public override async Task AfterObtained()
    {
        List<Reward> rewards = new List<Reward>();
        CardCreationOptions rareOptions = new CardCreationOptions(
            new[] { base.Owner.Character.CardPool },
            CardCreationSource.Other,
            CardRarityOddsType.Uniform,
            (CardModel c) => c.Rarity == CardRarity.Rare)
            .WithFlags(CardCreationFlags.NoRarityModification | CardCreationFlags.NoCardPoolModifications);
        rewards.Add(new CardReward(rareOptions, 3, base.Owner));
        rewards.Add(new PotionReward(base.Owner));
        await RewardsCmd.OfferCustom(base.Owner, rewards);
        IEnumerable<CardModel> chosen = await CardSelectCmd.FromDeckForUpgrade(base.Owner,
            new CardSelectorPrefs(CardSelectorPrefs.UpgradeSelectionPrompt, 1));
        foreach (CardModel card in chosen)
        {
            CardCmd.Upgrade(card, CardPreviewStyle.None);
        }
    }
}
